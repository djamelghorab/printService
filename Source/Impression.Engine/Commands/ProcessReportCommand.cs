using Impression.Bo.EvotingConfig.Register;
using Impression.Business.Configuration.Interfaces;
using Impression.Business.Crypto.Encryption;
using Impression.Business.Crypto.Signature;
using Impression.Business.Render;
using Impression.Business.Report;
using Impression.Business.Supervisor;
using Impression.Business.Utils;
using Impression.Business.Utils.Process;
using Impression.Engine.Data;
using Impression.Enums;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;

namespace Impression.Engine.Commands;

public class ProcessReportCommand : ICommand
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(ProcessReportCommand));
    private const string SevereFopLog = "SEVERE";
    private const string GhostScriptErrorLog = "Error:";
    private readonly Regex PageRendered = new(@"^INFO: Rendered page #([0-9]+)\.$", RegexOptions.Compiled);


    private readonly ReportMerger _reportMerger;
    private readonly ImpressionContext _impressionContext;
    private readonly ReportWriter _reportWriter;
    private readonly IReportConfig _reportConfig;
    private readonly XslTransformer _xslt;
    private readonly string _cantonPassword;
    private readonly FopRenderer _fopRenderer;
    private readonly string _mainOutputDir;
    private readonly GsConverter _gsConverter;
    private readonly bool _signatureEnabled;
    private readonly Signer _signer;
    private readonly FileZipper _fileZipper;
    private readonly string _zipDir;
    private readonly bool _encryptionPsExecution;
    private readonly bool _encryptionPdfExecution;
    private readonly AxCrypt _axCrypt;
    private readonly string _axDir;
    private readonly ISupervisor _supervisor;


    private readonly object _syncroot = new();

    private int _counter;

    public ProcessReportCommand(
        ReportMerger reportMerger,
        ImpressionContext impressionContext,
        ReportWriter reportWriter,
        IReportConfig reportConfig,
        XslTransformer xslt,
        string cantonPassword,
        FopRenderer fopRenderer,
        string mainOutputDir,
        GsConverter gsConverter,
        bool signatureEnabled,
        Signer signer,
        FileZipper fileZipper,
        string zipDir,
        bool encryptionPsExecution,
        bool encryptionPdfExecution,
        AxCrypt axCrypt,
        string axDir,
        ISupervisor supervisor)
    {
        _reportMerger = reportMerger;
        _impressionContext = impressionContext;
        _reportWriter = reportWriter;
        _reportConfig = reportConfig;
        _xslt = xslt;
        _cantonPassword = cantonPassword;
        _fopRenderer = fopRenderer;
        _mainOutputDir = mainOutputDir;
        _gsConverter = gsConverter;
        _signatureEnabled = signatureEnabled;
        _signer = signer;
        _fileZipper = fileZipper;
        _zipDir = zipDir;
        _encryptionPsExecution = encryptionPsExecution;
        _encryptionPdfExecution = encryptionPdfExecution;
        _axCrypt = axCrypt;
        _axDir = axDir;
        _supervisor = supervisor;
    }

    public void Consume(ProduceData data, Action<ItemTypeEnum, ProduceData> produce, CancellationToken cancellationToken)
    {
        var report = ReportMerge();

        var reportFilePathHolder = WriteDeliveryNote(report);

        reportFilePathHolder = XslTransform(reportFilePathHolder);
        _supervisor.Read(_supervisor.ReportIdentifier, cancellationToken);

        reportFilePathHolder = XslFoTransform(reportFilePathHolder);
        _supervisor.Transform(_supervisor.ReportIdentifier, cancellationToken);

        var outputFilePathHolder = FopRender(reportFilePathHolder);
        _supervisor.Render(_supervisor.ReportIdentifier, cancellationToken);

        outputFilePathHolder = GsConverter(outputFilePathHolder);
        _supervisor.PdfRender(_supervisor.ReportIdentifier, cancellationToken);

        Signer(ProcessItemZipEnum.ReportDeliveryNotePsSigned, outputFilePathHolder);
        Zipper(outputFilePathHolder, ProcessItemZipEnum.ReportDeliveryNotePsZipped);

        Signer(ProcessItemZipEnum.ReportDeliveryNotePdfSigned, outputFilePathHolder);
        Zipper(outputFilePathHolder, ProcessItemZipEnum.ReportDeliveryNotePdfZipped);

        Signer(ProcessItemZipEnum.ReportPrintedCardListPsSigned, outputFilePathHolder);
        if (_signatureEnabled)
        {
            _supervisor.SignPs(_supervisor.ReportIdentifier, cancellationToken);
        }

        Zipper(outputFilePathHolder, ProcessItemZipEnum.ReportPrintedCardListPsZipped);
        _supervisor.ZipPs(_supervisor.ReportIdentifier, cancellationToken);

        Signer(ProcessItemZipEnum.ReportPrintedCardListPdfSigned, outputFilePathHolder);
        if (_signatureEnabled)
        {
            _supervisor.SignPdf(_supervisor.ReportIdentifier, cancellationToken);
        }

        Zipper(outputFilePathHolder, ProcessItemZipEnum.ReportPrintedCardListPdfZipped);
        _supervisor.ZipPdf(_supervisor.ReportIdentifier, cancellationToken);

        Crypt(_encryptionPsExecution, outputFilePathHolder, ProcessItemZipEnum.ReportDeliveryNotePsCrypted);
        Crypt(_encryptionPsExecution, outputFilePathHolder, ProcessItemZipEnum.ReportPrintedCardListPsCrypted);
        if (_encryptionPsExecution)
        {
            _supervisor.CryptPs(_supervisor.ReportIdentifier, cancellationToken);
        }

        Crypt(_encryptionPdfExecution, outputFilePathHolder, ProcessItemZipEnum.ReportDeliveryNotePdfCrypted);
        Crypt(_encryptionPdfExecution, outputFilePathHolder, ProcessItemZipEnum.ReportPrintedCardListPdfCrypted);
        if (_encryptionPdfExecution)
        {
            _supervisor.CryptPdf(_supervisor.ReportIdentifier, cancellationToken);
        }

        _supervisor.Finish(_supervisor.ReportIdentifier, cancellationToken);

        var producedata = new ProduceData(data.SourceId, outputFilePathHolder);
        produce(ItemTypeEnum.ReportFinished, producedata);
    }

    private Bo.Report.Report ReportMerge()
    {
        Logger.Info("Merge [Report]");

        var report = new Bo.Report.Report();

        _reportMerger.Merge(report);
        Logger.Info("Merge [Report: {0}]", report.DeliveryNote.Titre);

        var scrutinXml = _impressionContext.Contest;
        _reportMerger.Merge(report, scrutinXml);

        IEnumerable<VoterBo> electeurs = _impressionContext.Voters;

        if (electeurs == null)
        {
            Logger.Error(ErrorEnum.ReportElecteursMergerCommandElecteursNull, "ElecteursNull");
            return report;
        }

        _reportMerger.Merge(report, electeurs);

        return report;
    }

    private ReportFilePathHolder WriteDeliveryNote(Bo.Report.Report report)
    {
        Directory.CreateDirectory(_reportConfig.ReportOutputDir);

        string deliveryNoteXml = Path.Combine(_reportConfig.ReportOutputDir, "DeliveryNote.xml");
        Logger.Info("Write [DeliveryNote : {0}] on [Path : {1}]", report.DeliveryNote.Titre, deliveryNoteXml);

        using (var file = new FileStream(deliveryNoteXml, FileMode.Create, FileAccess.Write, FileShare.Read))
        {
            _reportWriter.WriteDeliveryNote(file, report);
        }

        string printedCardListXml = Path.Combine(_reportConfig.ReportOutputDir, "PrintedCardList.xml");
        Logger.Info("Write [PrintedCardList : {0}] on [Path : {1}]", report.DeliveryNote.Titre, printedCardListXml);

        using (var file = new FileStream(printedCardListXml, FileMode.Create, FileAccess.Write, FileShare.Read))
        {
            _reportWriter.WritePrintedCardList(file, report);
        }

        var result = new ReportFilePathHolder()
        {
            DeliveryNotePath = deliveryNoteXml,
            PrintedCardListPath = printedCardListXml,
        };

        return result;
    }

    private ReportFilePathHolder XslTransform(ReportFilePathHolder reportFilePathHolder)
    {
        Directory.CreateDirectory(_reportConfig.ReportOutputDir);

        Logger.Info("XSL transform [DeliveryNoteXml: {0}]", reportFilePathHolder.DeliveryNotePath);
        string deliveryNote = Path.GetFileNameWithoutExtension(reportFilePathHolder.DeliveryNotePath);
        string deliveryNoteFo = Path.Combine(_reportConfig.ReportOutputDir, deliveryNote + ".foxml");

        _xslt.Transform(
            reportFilePathHolder.DeliveryNotePath,
            _reportConfig.ReportDeliveryNoteXsl,
            _cantonPassword,
            deliveryNoteFo,
            _reportConfig.ReportEncoding);

        Logger.Info("XSL transform [PrintedCardListXml: {0}]", reportFilePathHolder.PrintedCardListPath);
        string printedCardList = Path.GetFileNameWithoutExtension(reportFilePathHolder.PrintedCardListPath);
        string printedCardListFo = Path.Combine(_reportConfig.ReportOutputDir, printedCardList + ".foxml");

        _xslt.Transform(
            reportFilePathHolder.PrintedCardListPath,
            _reportConfig.ReportPrintedCardListXsl,
            _cantonPassword,
            printedCardListFo,
            _reportConfig.ReportEncoding);

        var result = new ReportFilePathHolder
        {
            DeliveryNotePath = deliveryNoteFo,
            PrintedCardListPath = printedCardListFo,
        };

        return result;
    }

    private ReportFilePathHolder XslFoTransform(ReportFilePathHolder reportFilePathHolder)
    {
        Directory.CreateDirectory(_reportConfig.ReportOutputDir);

        Logger.Info("XSL transform [DeliveryNoteXmlFo: {0}]", reportFilePathHolder.DeliveryNotePath);
        string deliveryNote = Path.GetFileNameWithoutExtension(reportFilePathHolder.DeliveryNotePath);
        string deliveryNoteFo = Path.Combine(_reportConfig.ReportOutputDir, deliveryNote + ".fo");

        _xslt.Transform(
            reportFilePathHolder.DeliveryNotePath,
            _reportConfig.ReportDeliveryNoteXslFo,
            _cantonPassword,
            deliveryNoteFo,
            _reportConfig.ReportEncoding);

        Logger.Info("XSL transform [PrintedCardListXmlFo: {0}]", reportFilePathHolder.PrintedCardListPath);
        string printedCardList = Path.GetFileNameWithoutExtension(reportFilePathHolder.PrintedCardListPath);
        string printedCardListFo = Path.Combine(_reportConfig.ReportOutputDir, printedCardList + ".fo");

        _xslt.Transform(
            reportFilePathHolder.PrintedCardListPath,
            _reportConfig.ReportPrintedCardListXslFo,
            _cantonPassword,
            printedCardListFo,
            _reportConfig.ReportEncoding);

        var result = new ReportFilePathHolder
        {
            DeliveryNotePath = deliveryNoteFo,
            PrintedCardListPath = printedCardListFo
        };

        return result;
    }

    private OutputFilePathHolder FopRender(ReportFilePathHolder reportFilePathHolder)
    {
        var result = new OutputFilePathHolder();

        Directory.CreateDirectory(_reportConfig.ReportOutputDir);

        Logger.Info("FOP render [DeliveryNoteFo : {0}]", reportFilePathHolder.DeliveryNotePath);
        string deliveryNote = Path.GetFileNameWithoutExtension(reportFilePathHolder.DeliveryNotePath);
        string deliveryNotePs = Path.Combine(_reportConfig.ReportOutputDir, deliveryNote + ".ps");

        if (!ConvertFoToPs(reportFilePathHolder.DeliveryNotePath, deliveryNotePs))
        {
            return result;
        }

        Logger.Info("FOP render [PrintedCardListFo : {0}]", reportFilePathHolder.PrintedCardListPath);
        string printedCardList = Path.GetFileNameWithoutExtension(reportFilePathHolder.PrintedCardListPath);
        string printedCardListPs = Path.Combine(_reportConfig.ReportOutputDir, printedCardList + ".ps");

        if (!ConvertFoToPs(reportFilePathHolder.PrintedCardListPath, printedCardListPs))
        {
            return result;
        }


        result = new OutputFilePathHolder
        {
            OutputDirPath = _mainOutputDir, // Used to open directory at the end
            DeliveryNotePsPath = deliveryNotePs,
            PrintedCardListPsPath = printedCardListPs
        };

        return result;
    }

    private bool ConvertFoToPs(string fo, string ps)
    {
        var resultDeliveryNote = _fopRenderer.Render(
            fo,
            ps,
            stdout =>
            {
                Logger.Info("Render [{0}]", stdout);
            },
            stderr =>
            {
                if (stderr == null)
                {
                    return;
                }

                if (stderr.Contains(SevereFopLog))
                {
                    Logger.Error(ErrorEnum.ReportRenderCommandConsumeRenderError, "Error [{0}]", stderr);
                }
                else
                {
                    Logger.Debug("Render [{0}]", stderr);
                }
            }
        );

        if (resultDeliveryNote.ProcessRunResultEnum == ProcessRunResultEnum.Exception)
        {
            Logger.Error(ErrorEnum.ReportRenderCommandConsumeExecutionErrorException, resultDeliveryNote.Error);
            return false;
        }

        if (resultDeliveryNote.ProcessRunResultEnum == ProcessRunResultEnum.Finished
              && resultDeliveryNote.ExitCode != null
              && resultDeliveryNote.ExitCode != 0)
        {
            Logger.Error(ErrorEnum.ReportRenderCommandConsumeExecutionErrorFinished, "Error [{0}]", resultDeliveryNote.ExitCode);
            return false;
        }

        return true;
    }

    private OutputFilePathHolder GsConverter(OutputFilePathHolder outputFilePathHolder)
    {
        Directory.CreateDirectory(_reportConfig.ReportOutputDir);

        string deliveryNote = Path.GetFileNameWithoutExtension(outputFilePathHolder.DeliveryNotePsPath);
        string deliveryNotePdf = Path.Combine(_reportConfig.ReportOutputDir, deliveryNote + ".pdf");
        Logger.Info("GhostScript convert [DeliveryNotePs : {0}]", outputFilePathHolder.DeliveryNotePsPath);
        Logger.Info("GhostScript convert [DeliveryNotePdf : {0}]", deliveryNotePdf);

        if (!ConvertPsToPdf(outputFilePathHolder.DeliveryNotePsPath, deliveryNotePdf))
        {
            return outputFilePathHolder;
        }

        string printedCardList = Path.GetFileNameWithoutExtension(outputFilePathHolder.PrintedCardListPsPath);
        string printedCardListPdf = Path.Combine(_reportConfig.ReportOutputDir, printedCardList + ".pdf");
        Logger.Info("GhostScript convert [PrintedCardListPs : {0}]", outputFilePathHolder.PrintedCardListPsPath);
        Logger.Info("GhostScript convert [PrintedCardListPdf : {0}]", printedCardListPdf);

        if (!ConvertPsToPdf(outputFilePathHolder.PrintedCardListPsPath, printedCardListPdf))
        {
            return outputFilePathHolder;
        }

        outputFilePathHolder.DeliveryNotePdfPath = deliveryNotePdf;
        outputFilePathHolder.PrintedCardListPdfPath = printedCardListPdf;

        return outputFilePathHolder;
    }

    private bool ConvertPsToPdf(string ps, string pdf)
    {
        var result = _gsConverter.Ps2Pdf(
            ps,
            pdf,
            stdout =>
            {
                Logger.Info("Convert [{0}]", stdout);
            },
            stderr =>
            {
                if (stderr == null)
                {
                    return;
                }

                if (stderr.Contains(GhostScriptErrorLog))
                {
                    Logger.Error(ErrorEnum.ReportGsConverterCommandConsumeRenderError, "Error [{0}]", stderr);
                }
                else
                {
                    Logger.Debug("Convert [{0}]", stderr);
                }

                var page = PageRendered.Match(stderr);

                if (page.Success)
                {
                    Logger.Info("Render [Page    : {0}]", page.Groups[1].Value);
                }
            }
        );

        if (result.ProcessRunResultEnum == ProcessRunResultEnum.Exception)
        {
            Logger.Error(ErrorEnum.ReportGsConverterCommandConsumeExecutionErrorException, result.Error);
            return false;
        }

        if (result.ProcessRunResultEnum == ProcessRunResultEnum.Finished
            && result.ExitCode != null
            && result.ExitCode != 0)
        {
            Logger.Error(ErrorEnum.ReportGsConverterCommandConsumeExecutionErrorFinished, "Error [{0}]", result.ExitCode);
            return false;
        }

        return true;
    }

    private void Signer(
        ProcessItemZipEnum processItemZip,
        OutputFilePathHolder outputFilePathHolder)
    {
        Logger.Info("Signature enabled : [{0}]",
            _signatureEnabled);

        if (!_signatureEnabled)
        {
            return;
        }

        string fileToSign = GetFileToSign(processItemZip, outputFilePathHolder);

        string signedFilePath = string.Format("{0}.p7", fileToSign);

        _signer.Sign(fileToSign, signedFilePath);

        Update(outputFilePathHolder, signedFilePath, processItemZip);
    }

    private string GetFileToSign(ProcessItemZipEnum processItemZipEnum,
    OutputFilePathHolder outputFilePathHolder)
    {
        string result = string.Empty;

        switch (processItemZipEnum)
        {
            case ProcessItemZipEnum.ReportDeliveryNotePsSigned:
                result = outputFilePathHolder.DeliveryNotePsPath;
                break;
            case ProcessItemZipEnum.ReportDeliveryNotePdfSigned:
                result = outputFilePathHolder.DeliveryNotePdfPath;
                break;
            case ProcessItemZipEnum.ReportPrintedCardListPsSigned:
                result = outputFilePathHolder.PrintedCardListPsPath;
                break;
            case ProcessItemZipEnum.ReportPrintedCardListPdfSigned:
                result = outputFilePathHolder.PrintedCardListPdfPath;
                break;
        }

        return result;
    }

    private void Zipper(
        OutputFilePathHolder outputFilePathHolder,
        ProcessItemZipEnum processItemZip)
    {
        if (_impressionContext.EvotingConfigFileCounter <= 0)
        {
            Logger.Error(ErrorEnum.ZipperCommandConsumeElecteurDatFileCounterNotSet,
                "Zip ElecteurDatFileCounterNotSet");
            return;
        }

        var filesToAdd = FilesToAdd(outputFilePathHolder, processItemZip);

        //Si la signature est activée, le fichier reçu porte l'extension .ps.p7s
        //Sinon, le fichier reçu porte l'extension .ps
        //Peu importe le cas, on souhaite tout enlever
        string fileWithoutExtension = Path.GetFileName(filesToAdd[0]);

        string zipFullPath = Path.Combine(_zipDir, fileWithoutExtension + ".zip");

        Update(outputFilePathHolder, zipFullPath, processItemZip);

        Logger.Info("Zip [File: {0}]", zipFullPath);

        foreach (string fileToAdd in filesToAdd)
        {
            Logger.Info("Zip [Add: {0}]", fileToAdd);
        }

        lock (_syncroot)
        {
            Interlocked.Increment(ref _counter);

            var fi = new FileInfo(zipFullPath);
            Directory.CreateDirectory(fi.Directory.FullName);
            //20160208
            //Les dossiers zippés sont enregistrés dans le dossier Impression.Zip.Dir
            //de l'App.config.
            //On ne supprime pas l'ensemble du contenu du dossier Zip mais
            //Uniquement les zip qui ont le même nom que ceux qui vont être créés.
            File.Delete(fi.FullName);
            _fileZipper.Add(zipFullPath, filesToAdd);

            Logger.Debug("Zip [Count: {0}/{1}]", _counter,
                _impressionContext.EvotingConfigFileCounter);
        }
    }

    private void Crypt(
        bool encryptionEnabled,
        OutputFilePathHolder outputFilePathHolder,
        ProcessItemZipEnum processItemZip
        )
    {
        Logger.Info("Encryption enabled : [{0}]", encryptionEnabled);

        if (!encryptionEnabled)
        {
            return;
        }

        string fileToEncrypt = GetFileToEncrypt(processItemZip, outputFilePathHolder);

        Logger.Info("Encrypt [fileToEncrypt : {0}, nextItemType : {1}]", fileToEncrypt, processItemZip);

        var result = _axCrypt.Crypt(fileToEncrypt);

        if (result.ProcessRunResultEnum == ProcessRunResultEnum.Exception)
        {
            Logger.Error(ErrorEnum.ReportEncryptionCommandConsumeExecutionErrorException, result.Error);
            return;
        }
        else if (result.ProcessRunResultEnum == ProcessRunResultEnum.Finished
            && result.ExitCode != null
            && result.ExitCode != 0)
        {
            Logger.Error(ErrorEnum.ReportEncryptionCommandConsumeExecutionErrorFinished, "Error [{0}]", result.ExitCode);
            return;
        }

        //Lorsque l'on crypte un fichier avec AxCrypt, celui-ci supprime l'extension et l'ajoute
        //avec un tiret dans le nom suivi de l'extension .axx
        //p. ex. C:\test.txt -> C:\test-txt.axx

        string encryptedFileFullPath = Path.Combine(
            Path.GetDirectoryName(fileToEncrypt),
            Path.GetFileNameWithoutExtension(fileToEncrypt) + "-zip.axx");

        string sourceFile = encryptedFileFullPath;
        string sourceFileNameWithExtension = Path.GetFileName(sourceFile);
        string destinationFile = Path.Combine(_axDir, sourceFileNameWithExtension);

        // Move encrypted file to Axx folder
        Directory.CreateDirectory(_axDir);
        File.Move(sourceFile, destinationFile, true);

        Update(outputFilePathHolder, destinationFile, processItemZip);
    }

    private List<string> FilesToAdd(OutputFilePathHolder outputFilePathHolder,
        ProcessItemZipEnum processItemZip
        )
    {
        var filesToAdd = new List<string>();

        if (processItemZip == ProcessItemZipEnum.ReportDeliveryNotePsZipped)
        {
            filesToAdd.Add(outputFilePathHolder.DeliveryNotePsPath);

            if (!string.IsNullOrEmpty(outputFilePathHolder.DeliveryNotePsSignedPath))
            {
                filesToAdd.Add(outputFilePathHolder.DeliveryNotePsSignedPath);
            }
        }

        if (processItemZip == ProcessItemZipEnum.ReportDeliveryNotePdfZipped)
        {
            filesToAdd.Add(outputFilePathHolder.DeliveryNotePdfPath);

            if (!string.IsNullOrEmpty(outputFilePathHolder.DeliveryNotePdfSignedPath))
            {
                filesToAdd.Add(outputFilePathHolder.DeliveryNotePdfSignedPath);
            }
        }

        if (processItemZip == ProcessItemZipEnum.ReportPrintedCardListPsZipped)
        {
            filesToAdd.Add(outputFilePathHolder.PrintedCardListPsPath);

            if (!string.IsNullOrEmpty(outputFilePathHolder.PrintedCardListPsSignedPath))
            {
                filesToAdd.Add(outputFilePathHolder.PrintedCardListPsSignedPath);
            }
        }

        if (processItemZip == ProcessItemZipEnum.ReportPrintedCardListPdfZipped)
        {
            filesToAdd.Add(outputFilePathHolder.PrintedCardListPdfPath);

            if (!string.IsNullOrEmpty(outputFilePathHolder.PrintedCardListPdfSignedPath))
            {
                filesToAdd.Add(outputFilePathHolder.PrintedCardListPdfSignedPath);
            }
        }

        if (filesToAdd.Count == 0)
        {
            Logger.ErrorAndException(ErrorEnum.ZipperCommandFailed,
                "Process Item Type : [{0}]", processItemZip.ToString());
        }

        return filesToAdd;
    }

    private string GetFileToEncrypt(ProcessItemZipEnum processItemZipEnum,
    OutputFilePathHolder outputFilePathHolder)
    {
        string result = string.Empty;

        switch (processItemZipEnum)
        {
            case ProcessItemZipEnum.ReportDeliveryNotePsCrypted:
                result = outputFilePathHolder.DeliveryNotePsZippedPath;
                break;
            case ProcessItemZipEnum.ReportDeliveryNotePdfCrypted:
                result = outputFilePathHolder.DeliveryNotePdfZippedPath;
                break;
            case ProcessItemZipEnum.ReportPrintedCardListPsCrypted:
                result = outputFilePathHolder.PrintedCardListPsZippedPath;
                break;
            case ProcessItemZipEnum.ReportPrintedCardListPdfCrypted:
                result = outputFilePathHolder.PrintedCardListPdfZippedPath;
                break;
        }

        return result;
    }

    private void Update(OutputFilePathHolder outputFilePathHolder,
        string path,
        ProcessItemZipEnum processItemZip)
    {
        switch (processItemZip)
        {
            case ProcessItemZipEnum.ReportDeliveryNotePsSigned:
                outputFilePathHolder.DeliveryNotePsSignedPath = path;
                return;
            case ProcessItemZipEnum.ReportDeliveryNotePsZipped:
                outputFilePathHolder.DeliveryNotePsZippedPath = path;
                return;
            case ProcessItemZipEnum.ReportDeliveryNotePdfSigned:
                outputFilePathHolder.DeliveryNotePdfSignedPath = path;
                return;
            case ProcessItemZipEnum.ReportDeliveryNotePdfZipped:
                outputFilePathHolder.DeliveryNotePdfZippedPath = path;
                return;
            case ProcessItemZipEnum.ReportPrintedCardListPsSigned:
                outputFilePathHolder.PrintedCardListPsSignedPath = path;
                return;
            case ProcessItemZipEnum.ReportPrintedCardListPsZipped:
                outputFilePathHolder.PrintedCardListPsZippedPath = path;
                return;
            case ProcessItemZipEnum.ReportPrintedCardListPdfZipped:
                outputFilePathHolder.PrintedCardListPdfZippedPath = path;
                return;
            case ProcessItemZipEnum.ReportPrintedCardListPdfSigned:
                outputFilePathHolder.PrintedCardListPdfSignedPath = path;
                return;
            case ProcessItemZipEnum.ReportDeliveryNotePsCrypted:
                outputFilePathHolder.DeliveryNotePsCryptedPath = path;
                return;
            case ProcessItemZipEnum.ReportDeliveryNotePdfCrypted:
                outputFilePathHolder.DeliveryNotePdfCryptedPath = path;
                return;
            case ProcessItemZipEnum.ReportPrintedCardListPsCrypted:
                outputFilePathHolder.PrintedCardListPsCryptedPath = path;
                return;
            case ProcessItemZipEnum.ReportPrintedCardListPdfCrypted:
                outputFilePathHolder.PrintedCardListPdfCryptedPath = path;
                return;
        }

        Logger.ErrorAndException(ErrorEnum.ZipperCommandFailed,
            "Process Item Type : [{0}]", processItemZip.ToString());
    }
}
