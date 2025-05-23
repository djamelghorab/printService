// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.EvotingConfig.Register;
using Impression.Bo.Report;
using Impression.Business.Crypto.Encryption;
using Impression.Business.Crypto.Signature;
using Impression.Business.Render;
using Impression.Business.Report;
using Impression.Business.Supervisor;
using Impression.Business.Utils;
using Impression.Business.Utils.Process;
using Impression.Configuration.Interfaces;
using Impression.Engine.Commands.Utils;
using Impression.Engine.Data;
using Impression.Enums;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;

namespace Impression.Engine.Commands;

/// <summary>
/// Command that generates the final report files by merging data, applying 
/// XSL transformations, rendering documents, signing, zipping, encrypting, and producing the final output.
/// </summary>
public class GenerateReportCommand : ICommand
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(GenerateReportCommand));
    private const string SevereFopLog = "SEVERE";
    private const string GhostScriptErrorLog = "Error:";
    private readonly Regex PageRendered = new(@"^INFO: Rendered page #([0-9]+)\.$", RegexOptions.Compiled, TimeSpan.FromSeconds(1));


    private readonly ReportMerger _reportMerger;
    private readonly VcpsContext _vcpsContext;
    private readonly ReportWriter _reportWriter;
    private readonly IReportConfig _reportConfig;
    private readonly XslTransformer _xslTransformer;
    private readonly FopRenderer _fopRenderer;
    private readonly string _mainOutputDir;
    private readonly GhostScriptConverter _ghostScriptConverter;
    private readonly bool _signatureEnabled;
    private readonly Signer _signer;
    private readonly FileZipper _fileZipper;
    private readonly string _zipDir;
    private readonly bool _encryptionPsExecution;
    private readonly bool _encryptionPdfExecution;
    private readonly FileEncryptor _fileEncryptor;
    private readonly string _encryptedDir;
    private readonly IStateSupervisor _stateSupervisor;


    private readonly object _syncRoot = new();

    private int _counter;

    /// <summary>
    /// Initializes a new instance of the GenerateReportCommand class.
    /// </summary>
    public GenerateReportCommand(
        ReportMerger reportMerger,
        VcpsContext vcpsContext,
        ReportWriter reportWriter,
        IReportConfig reportConfig,
        XslTransformer xslTransformer,
        FopRenderer fopRenderer,
        string mainOutputDir,
        GhostScriptConverter ghostScriptConverter,
        bool signatureEnabled,
        Signer signer,
        FileZipper fileZipper,
        string zipDir,
        bool encryptionPsExecution,
        bool encryptionPdfExecution,
        FileEncryptor fileEncryptor,
        string encryptedDir,
        IStateSupervisor stateSupervisor)
    {
        _reportMerger = reportMerger;
        _vcpsContext = vcpsContext;
        _reportWriter = reportWriter;
        _reportConfig = reportConfig;
        _xslTransformer = xslTransformer;
        _fopRenderer = fopRenderer;
        _mainOutputDir = mainOutputDir;
        _ghostScriptConverter = ghostScriptConverter;
        _signatureEnabled = signatureEnabled;
        _signer = signer;
        _fileZipper = fileZipper;
        _zipDir = zipDir;
        _encryptionPsExecution = encryptionPsExecution;
        _encryptionPdfExecution = encryptionPdfExecution;
        _fileEncryptor = fileEncryptor;
        _encryptedDir = encryptedDir;
        _stateSupervisor = stateSupervisor;
    }

    /// <summary>
    /// Executes the full report generation pipeline: 
    /// merging, transforming, rendering, signing, encrypting, and producing the final output.
    /// </summary>
    public void Consume(ProducedData inputData, IProducer producer, CancellationToken cancellationToken)
    {
        var reportLayout = ReportMerge(cancellationToken);

        var reportFilePathHolder = WriteDeliveryNote(reportLayout, cancellationToken);

        reportFilePathHolder = XslTransform(reportFilePathHolder, cancellationToken);
        _stateSupervisor.Read(_stateSupervisor.ReportIdentifier, cancellationToken);

        reportFilePathHolder = XslFoTransform(reportFilePathHolder, cancellationToken);
        _stateSupervisor.Transform(_stateSupervisor.ReportIdentifier, cancellationToken);

        var outputFilePathHolder = FopRender(reportFilePathHolder, cancellationToken);
        _stateSupervisor.Render(_stateSupervisor.ReportIdentifier, cancellationToken);

        outputFilePathHolder = GhostScriptConverter(outputFilePathHolder, cancellationToken);
        _stateSupervisor.RenderPdf(_stateSupervisor.ReportIdentifier, cancellationToken);

        Sign(ReportProcessStep.DeliveryNotePsSigned, outputFilePathHolder, cancellationToken);
        Zip(outputFilePathHolder, ReportProcessStep.DeliveryNotePsZipped, cancellationToken);

        Sign(ReportProcessStep.DeliveryNotePdfSigned, outputFilePathHolder, cancellationToken);
        Zip(outputFilePathHolder, ReportProcessStep.DeliveryNotePdfZipped, cancellationToken);

        Sign(ReportProcessStep.PrintedCardListPsSigned, outputFilePathHolder, cancellationToken);
        if (_signatureEnabled)
        {
            _stateSupervisor.SignPs(_stateSupervisor.ReportIdentifier, cancellationToken);
        }

        Zip(outputFilePathHolder, ReportProcessStep.PrintedCardListPsZipped, cancellationToken);
        _stateSupervisor.ZipPs(_stateSupervisor.ReportIdentifier, cancellationToken);

        Sign(ReportProcessStep.PrintedCardListPdfSigned, outputFilePathHolder, cancellationToken);
        if (_signatureEnabled)
        {
            _stateSupervisor.SignPdf(_stateSupervisor.ReportIdentifier, cancellationToken);
        }

        Zip(outputFilePathHolder, ReportProcessStep.PrintedCardListPdfZipped, cancellationToken);
        _stateSupervisor.ZipPdf(_stateSupervisor.ReportIdentifier, cancellationToken);

        Encrypt(_encryptionPsExecution, outputFilePathHolder, ReportProcessStep.DeliveryNotePsCrypted, cancellationToken);
        Encrypt(_encryptionPsExecution, outputFilePathHolder, ReportProcessStep.PrintedCardListPsCrypted, cancellationToken);
        if (_encryptionPsExecution)
        {
            _stateSupervisor.EncryptPs(_stateSupervisor.ReportIdentifier, cancellationToken);
        }

        Encrypt(_encryptionPdfExecution, outputFilePathHolder, ReportProcessStep.DeliveryNotePdfCrypted, cancellationToken);
        Encrypt(_encryptionPdfExecution, outputFilePathHolder, ReportProcessStep.PrintedCardListPdfCrypted, cancellationToken);
        if (_encryptionPdfExecution)
        {
            _stateSupervisor.EncryptPdf(_stateSupervisor.ReportIdentifier, cancellationToken);
        }

        _stateSupervisor.Finish(_stateSupervisor.ReportIdentifier, cancellationToken);

        var outputData = new ProducedData(inputData.SourceId, outputFilePathHolder);
        producer.Produce<OpenDirectoryCommand>(outputData);
    }

    /// <summary>
    /// Merges contest and voter data into a single report layout structure.
    /// </summary>
    private ReportLayout ReportMerge(CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return null;
        }

        var reportLayout = new ReportLayout();

        _reportMerger.Merge(reportLayout);
        Logger.Info("Merge [Report: {0}]", reportLayout.DeliveryNote.Header);

        var contest = _vcpsContext.Contest;
        _reportMerger.Merge(reportLayout, contest);

        IEnumerable<VoterBo> voters = _vcpsContext.Voters;

        if (voters == null)
        {
            Logger.Error(Error.ReportElectorsMergerCommandElectorsNull, "ElectorsNull");
            return reportLayout;
        }

        _reportMerger.Merge(reportLayout, voters);

        return reportLayout;
    }

    /// <summary>
    /// Writes the initial delivery note and printed card list XML files.
    /// </summary>
    private ReportFilePathHolder WriteDeliveryNote(
        ReportLayout report,
        CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return null;
        }

        Directory.CreateDirectory(_reportConfig.ReportOutputDir);

        string deliveryNoteXml = Path.Combine(_reportConfig.ReportOutputDir, "DeliveryNote.xml");
        Logger.Info("Write [DeliveryNote : {0}] on [Path : {1}]", report.DeliveryNote.Header, deliveryNoteXml);

        using (var file = new FileStream(deliveryNoteXml, FileMode.Create, FileAccess.Write, FileShare.Read))
        {
            _reportWriter.WriteDeliveryNote(file, report);
        }

        if (cancellationToken.IsCancellationRequested)
        {
            return null;
        }

        string printedCardListXml = Path.Combine(_reportConfig.ReportOutputDir, "PrintedCardList.xml");
        Logger.Info("Write [PrintedCardList : {0}] on [Path : {1}]", report.DeliveryNote.Header, printedCardListXml);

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

    /// <summary>
    /// Applies the first XSL transformation to generate intermediate FOXML files.
    /// </summary>
    private ReportFilePathHolder XslTransform(
        ReportFilePathHolder reportFilePathHolder,
        CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return null;
        }

        Directory.CreateDirectory(_reportConfig.ReportOutputDir);

        Logger.Info("XSL transform [DeliveryNoteXml: {0}]", reportFilePathHolder.DeliveryNotePath);
        string deliveryNote = Path.GetFileNameWithoutExtension(reportFilePathHolder.DeliveryNotePath);
        string deliveryNoteFo = Path.Combine(_reportConfig.ReportOutputDir, deliveryNote + ".foxml");

        _xslTransformer.Transform(
            reportFilePathHolder.DeliveryNotePath,
            _reportConfig.ReportDeliveryNoteXsl,
            deliveryNoteFo,
            _reportConfig.ReportEncoding);

        Logger.Info("XSL transform [PrintedCardListXml: {0}]", reportFilePathHolder.PrintedCardListPath);
        string printedCardList = Path.GetFileNameWithoutExtension(reportFilePathHolder.PrintedCardListPath);
        string printedCardListFo = Path.Combine(_reportConfig.ReportOutputDir, printedCardList + ".foxml");

        _xslTransformer.Transform(
            reportFilePathHolder.PrintedCardListPath,
            _reportConfig.ReportPrintedCardListXsl,
            printedCardListFo,
            _reportConfig.ReportEncoding);

        var result = new ReportFilePathHolder
        {
            DeliveryNotePath = deliveryNoteFo,
            PrintedCardListPath = printedCardListFo,
        };

        return result;
    }

    /// <summary>
    /// Applies the second XSL-FO transformation to generate FO files for rendering.
    /// </summary>
    private ReportFilePathHolder XslFoTransform(
        ReportFilePathHolder reportFilePathHolder,
        CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return null;
        }

        Directory.CreateDirectory(_reportConfig.ReportOutputDir);

        Logger.Info("XSL transform [DeliveryNoteXmlFo: {0}]", reportFilePathHolder.DeliveryNotePath);
        string deliveryNote = Path.GetFileNameWithoutExtension(reportFilePathHolder.DeliveryNotePath);
        string deliveryNoteFo = Path.Combine(_reportConfig.ReportOutputDir, deliveryNote + ".fo");

        _xslTransformer.Transform(
            reportFilePathHolder.DeliveryNotePath,
            _reportConfig.ReportDeliveryNoteXslFo,
            deliveryNoteFo,
            _reportConfig.ReportEncoding);

        Logger.Info("XSL transform [PrintedCardListXmlFo: {0}]", reportFilePathHolder.PrintedCardListPath);
        string printedCardList = Path.GetFileNameWithoutExtension(reportFilePathHolder.PrintedCardListPath);
        string printedCardListFo = Path.Combine(_reportConfig.ReportOutputDir, printedCardList + ".fo");

        _xslTransformer.Transform(
            reportFilePathHolder.PrintedCardListPath,
            _reportConfig.ReportPrintedCardListXslFo,
            printedCardListFo,
            _reportConfig.ReportEncoding);

        var result = new ReportFilePathHolder
        {
            DeliveryNotePath = deliveryNoteFo,
            PrintedCardListPath = printedCardListFo
        };

        return result;
    }

    /// <summary>
    /// Renders FO files into PostScript (PS) files using FOP.
    /// </summary>
    private OutputFilePathHolder FopRender(
        ReportFilePathHolder reportFilePathHolder,
        CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return null;
        }

        var outputFilePathHolder = new OutputFilePathHolder();

        Directory.CreateDirectory(_reportConfig.ReportOutputDir);

        Logger.Info("FOP render [DeliveryNoteFo : {0}]", reportFilePathHolder.DeliveryNotePath);
        string deliveryNote = Path.GetFileNameWithoutExtension(reportFilePathHolder.DeliveryNotePath);
        string deliveryNotePs = Path.Combine(_reportConfig.ReportOutputDir, deliveryNote + ".ps");

        if (!ConvertFoToPs(reportFilePathHolder.DeliveryNotePath, deliveryNotePs, cancellationToken))
        {
            return outputFilePathHolder;
        }

        Logger.Info("FOP render [PrintedCardListFo : {0}]", reportFilePathHolder.PrintedCardListPath);
        string printedCardList = Path.GetFileNameWithoutExtension(reportFilePathHolder.PrintedCardListPath);
        string printedCardListPs = Path.Combine(_reportConfig.ReportOutputDir, printedCardList + ".ps");

        if (!ConvertFoToPs(reportFilePathHolder.PrintedCardListPath, printedCardListPs, cancellationToken))
        {
            return outputFilePathHolder;
        }


        outputFilePathHolder = new OutputFilePathHolder
        {
            OutputDirPath = _mainOutputDir, // Used to open directory at the end
            DeliveryNotePsPath = deliveryNotePs,
            PrintedCardListPsPath = printedCardListPs
        };

        return outputFilePathHolder;
    }

    /// <summary>
    /// Converts a FO file into a PS file using FOP.
    /// </summary>
    private bool ConvertFoToPs(
        string fo,
        string ps,
        CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return false;
        }

        var resultDeliveryNote = _fopRenderer.Render(
            fo,
            ps,
            stdOut =>
            {
                Logger.Info("Render [{0}]", stdOut);
            },
            stdErr =>
            {
                if (stdErr == null)
                {
                    return;
                }

                if (stdErr.Contains(SevereFopLog))
                {
                    Logger.Error(Error.ReportRenderCommandConsumeRenderError, stdErr);
                }
                else
                {
                    Logger.Debug("Render [{0}]", stdErr);
                }
            }
        );

        if (resultDeliveryNote.ProcessRunResultState == ProcessRunResultState.Exception)
        {
            Logger.Error(Error.ReportRenderCommandConsumeExecutionErrorException, resultDeliveryNote.Error);
            return false;
        }

        if (resultDeliveryNote.ProcessRunResultState == ProcessRunResultState.Finished
              && resultDeliveryNote.ExitCode != null
              && resultDeliveryNote.ExitCode != 0)
        {
            Logger.Error(Error.ReportRenderCommandConsumeExecutionErrorFinished, "ExitCode [{0}]", resultDeliveryNote.ExitCode);
            return false;
        }

        return true;
    }

    /// <summary>
    /// Converts PostScript (PS) files into PDF files using GhostScript.
    /// </summary>
    private OutputFilePathHolder GhostScriptConverter(
        OutputFilePathHolder outputFilePathHolder,
        CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return null;
        }

        Directory.CreateDirectory(_reportConfig.ReportOutputDir);

        string deliveryNote = Path.GetFileNameWithoutExtension(outputFilePathHolder.DeliveryNotePsPath);
        string deliveryNotePdf = Path.Combine(_reportConfig.ReportOutputDir, deliveryNote + ".pdf");
        Logger.Info("GhostScript convert [DeliveryNotePs : {0}]", outputFilePathHolder.DeliveryNotePsPath);
        Logger.Info("GhostScript convert [DeliveryNotePdf : {0}]", deliveryNotePdf);

        if (!ConvertPsToPdf(outputFilePathHolder.DeliveryNotePsPath, deliveryNotePdf, cancellationToken))
        {
            return outputFilePathHolder;
        }

        string printedCardList = Path.GetFileNameWithoutExtension(outputFilePathHolder.PrintedCardListPsPath);
        string printedCardListPdf = Path.Combine(_reportConfig.ReportOutputDir, printedCardList + ".pdf");
        Logger.Info("GhostScript convert [PrintedCardListPs : {0}]", outputFilePathHolder.PrintedCardListPsPath);
        Logger.Info("GhostScript convert [PrintedCardListPdf : {0}]", printedCardListPdf);

        if (!ConvertPsToPdf(outputFilePathHolder.PrintedCardListPsPath, printedCardListPdf, cancellationToken))
        {
            return outputFilePathHolder;
        }

        outputFilePathHolder.DeliveryNotePdfPath = deliveryNotePdf;
        outputFilePathHolder.PrintedCardListPdfPath = printedCardListPdf;

        return outputFilePathHolder;
    }

    /// <summary>
    /// Converts a single PS file to a PDF file.
    /// </summary>
    private bool ConvertPsToPdf(
        string ps,
        string pdf,
        CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return false;
        }

        var result = _ghostScriptConverter.Ps2Pdf(
            ps,
            pdf,
            stdOut =>
            {
                Logger.Info("Convert [{0}]", stdOut);
            },
            stdErr =>
            {
                if (stdErr == null)
                {
                    return;
                }

                if (stdErr.Contains(GhostScriptErrorLog))
                {
                    Logger.Error(Error.ReportGhostScriptConverterCommandConsumeRenderError, stdErr);
                }
                else
                {
                    Logger.Debug("Convert [{0}]", stdErr);
                }

                var page = PageRendered.Match(stdErr);

                if (page.Success)
                {
                    Logger.Info("Render [Page    : {0}]", page.Groups[1].Value);
                }
            }
        );

        if (result.ProcessRunResultState == ProcessRunResultState.Exception)
        {
            Logger.Error(Error.ReportGhostScriptConverterCommandConsumeExecutionErrorException, result.Error);
            return false;
        }

        if (result.ProcessRunResultState == ProcessRunResultState.Finished
            && result.ExitCode != null
            && result.ExitCode != 0)
        {
            Logger.Error(Error.ReportGhostScriptConverterCommandConsumeExecutionErrorFinished, "ExitCode [{0}]", result.ExitCode);
            return false;
        }

        return true;
    }

    /// <summary>
    /// Signs a specified file based on the report processing step.
    /// </summary>
    private void Sign(
        ReportProcessStep reportProcessStep,
        OutputFilePathHolder outputFilePathHolder,
        CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return;
        }

        Logger.Info("Signature enabled : [{0}]",
            _signatureEnabled);

        if (!_signatureEnabled)
        {
            return;
        }

        string fileToSign = GetFileToSign(reportProcessStep, outputFilePathHolder);

        string signedFilePath = string.Format("{0}.p7", fileToSign);

        _signer.Sign(fileToSign, signedFilePath);

        Update(outputFilePathHolder, signedFilePath, reportProcessStep);
    }

    /// <summary>
    /// Determines which file needs to be signed based on the report processing step.
    /// </summary>
    private string GetFileToSign(
        ReportProcessStep reportProcessStep,
        OutputFilePathHolder outputFilePathHolder)
    {
        string result = string.Empty;

        switch (reportProcessStep)
        {
            case ReportProcessStep.DeliveryNotePsSigned:
                result = outputFilePathHolder.DeliveryNotePsPath;
                break;
            case ReportProcessStep.DeliveryNotePdfSigned:
                result = outputFilePathHolder.DeliveryNotePdfPath;
                break;
            case ReportProcessStep.PrintedCardListPsSigned:
                result = outputFilePathHolder.PrintedCardListPsPath;
                break;
            case ReportProcessStep.PrintedCardListPdfSigned:
                result = outputFilePathHolder.PrintedCardListPdfPath;
                break;
        }

        return result;
    }

    /// <summary>
    /// Compresses files into a ZIP archive based on the report processing step.
    /// </summary>
    private void Zip(
        OutputFilePathHolder outputFilePathHolder,
        ReportProcessStep reportProcessStep,
        CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return;
        }

        if (_vcpsContext.EvotingConfigFileCounter <= 0)
        {
            Logger.Error(Error.GenerateReportEvotingConfigFileCounterNotSet,
                "EvotingConfigFileCounter is not set");
            return;
        }

        var filesToAdd = FilesToAdd(outputFilePathHolder, reportProcessStep, cancellationToken);

        // If the signature is enabled, the received file has the .ps.p7s extension
        // Otherwise, the received file has the .ps extension
        // Regardless of the case, we want to remove everything.
        string fileWithoutExtension = Path.GetFileName(filesToAdd[0]);

        string zipFullPath = Path.Combine(_zipDir, fileWithoutExtension + ".zip");

        Update(outputFilePathHolder, zipFullPath, reportProcessStep);

        Logger.Info("Zip [File: {0}]", zipFullPath);

        foreach (string fileToAdd in filesToAdd)
        {
            Logger.Info("Zip [Add: {0}]", fileToAdd);
        }

        lock (_syncRoot)
        {
            Interlocked.Increment(ref _counter);

            var fileInfo = new FileInfo(zipFullPath);
            Directory.CreateDirectory(fileInfo.Directory.FullName);
            File.Delete(fileInfo.FullName);
            _fileZipper.Add(zipFullPath, filesToAdd);

            Logger.Debug("Zip [Count: {0}/{1}]", _counter,
                _vcpsContext.EvotingConfigFileCounter);
        }
    }

    /// <summary>
    /// Encrypts a ZIP file if encryption is enabled.
    /// </summary>
    private void Encrypt(
        bool encryptionEnabled,
        OutputFilePathHolder outputFilePathHolder,
        ReportProcessStep reportProcessStep,
        CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return;
        }

        Logger.Info("Encryption enabled : [{0}]", encryptionEnabled);

        if (!encryptionEnabled)
        {
            return;
        }

        string fileToEncrypt = GetFileToEncrypt(reportProcessStep, outputFilePathHolder);

        Logger.Info("Encrypt [fileToEncrypt : {0}, nextItemType : {1}]", fileToEncrypt, reportProcessStep);

        var processRunResult = _fileEncryptor.Encrypt(fileToEncrypt);

        if (processRunResult.ProcessRunResultState == ProcessRunResultState.Exception)
        {
            Logger.Error(Error.ReportEncryptionException, processRunResult.Error);
            return;
        }
        else if (processRunResult.ProcessRunResultState == ProcessRunResultState.Finished
            && processRunResult.ExitCode != null
            && processRunResult.ExitCode != 0)
        {
            Logger.Error(Error.ReportEncryptionError, "Error during encryption with [ExitCode: {0}]. Check logs for detailed error.", processRunResult.ExitCode);
            return;
        }

        // When encrypting a file with file-cryptor, it allows freedom in naming the output file.
        // By convention, we have added .aes to the file
        // e.g., C:\test.txt -> C:\test.txt.aes

        string encryptedFileFullPath = Path.Combine(
            Path.GetDirectoryName(fileToEncrypt),
            Path.GetFileName(fileToEncrypt) + ".aes");

        string sourceFile = encryptedFileFullPath;
        string sourceFileNameWithExtension = Path.GetFileName(sourceFile);
        string destinationFile = Path.Combine(_encryptedDir, sourceFileNameWithExtension);

        // Move encrypted file to Encrypted folder
        Directory.CreateDirectory(_encryptedDir);
        File.Move(sourceFile, destinationFile, true);

        Update(outputFilePathHolder, destinationFile, reportProcessStep);
    }

    /// <summary>
    /// Determines which files should be added into a ZIP archive based on the report processing step.
    /// </summary>
    private List<string> FilesToAdd(
        OutputFilePathHolder outputFilePathHolder,
        ReportProcessStep reportProcessStep,
        CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return [];
        }

        var filesToAdd = new List<string>();

        if (reportProcessStep == ReportProcessStep.DeliveryNotePsZipped)
        {
            filesToAdd.Add(outputFilePathHolder.DeliveryNotePsPath);

            if (!string.IsNullOrEmpty(outputFilePathHolder.DeliveryNotePsSignedPath))
            {
                filesToAdd.Add(outputFilePathHolder.DeliveryNotePsSignedPath);
            }
        }

        if (reportProcessStep == ReportProcessStep.DeliveryNotePdfZipped)
        {
            filesToAdd.Add(outputFilePathHolder.DeliveryNotePdfPath);

            if (!string.IsNullOrEmpty(outputFilePathHolder.DeliveryNotePdfSignedPath))
            {
                filesToAdd.Add(outputFilePathHolder.DeliveryNotePdfSignedPath);
            }
        }

        if (reportProcessStep == ReportProcessStep.PrintedCardListPsZipped)
        {
            filesToAdd.Add(outputFilePathHolder.PrintedCardListPsPath);

            if (!string.IsNullOrEmpty(outputFilePathHolder.PrintedCardListPsSignedPath))
            {
                filesToAdd.Add(outputFilePathHolder.PrintedCardListPsSignedPath);
            }
        }

        if (reportProcessStep == ReportProcessStep.PrintedCardListPdfZipped)
        {
            filesToAdd.Add(outputFilePathHolder.PrintedCardListPdfPath);

            if (!string.IsNullOrEmpty(outputFilePathHolder.PrintedCardListPdfSignedPath))
            {
                filesToAdd.Add(outputFilePathHolder.PrintedCardListPdfSignedPath);
            }
        }

        if (filesToAdd.Count == 0)
        {
            Logger.ErrorAndException(Error.ZipperCommandFailed,
                "Process Item Type : [{0}]", reportProcessStep.ToString());
        }

        return filesToAdd;
    }

    /// <summary>
    /// Determines which file should be encrypted based on the report processing step.
    /// </summary>
    private string GetFileToEncrypt(
        ReportProcessStep reportProcessStep,
        OutputFilePathHolder outputFilePathHolder)
    {
        string result = string.Empty;

        switch (reportProcessStep)
        {
            case ReportProcessStep.DeliveryNotePsCrypted:
                result = outputFilePathHolder.DeliveryNotePsZippedPath;
                break;
            case ReportProcessStep.DeliveryNotePdfCrypted:
                result = outputFilePathHolder.DeliveryNotePdfZippedPath;
                break;
            case ReportProcessStep.PrintedCardListPsCrypted:
                result = outputFilePathHolder.PrintedCardListPsZippedPath;
                break;
            case ReportProcessStep.PrintedCardListPdfCrypted:
                result = outputFilePathHolder.PrintedCardListPdfZippedPath;
                break;
        }

        return result;
    }

    /// <summary>
    /// Updates the OutputFilePathHolder with the path for the signed, zipped, or encrypted files.
    /// </summary>
    private void Update(
        OutputFilePathHolder outputFilePathHolder,
        string path,
        ReportProcessStep reportProcessStep)
    {
        switch (reportProcessStep)
        {
            case ReportProcessStep.DeliveryNotePsSigned:
                outputFilePathHolder.DeliveryNotePsSignedPath = path;
                return;
            case ReportProcessStep.DeliveryNotePsZipped:
                outputFilePathHolder.DeliveryNotePsZippedPath = path;
                return;
            case ReportProcessStep.DeliveryNotePdfSigned:
                outputFilePathHolder.DeliveryNotePdfSignedPath = path;
                return;
            case ReportProcessStep.DeliveryNotePdfZipped:
                outputFilePathHolder.DeliveryNotePdfZippedPath = path;
                return;
            case ReportProcessStep.PrintedCardListPsSigned:
                outputFilePathHolder.PrintedCardListPsSignedPath = path;
                return;
            case ReportProcessStep.PrintedCardListPsZipped:
                outputFilePathHolder.PrintedCardListPsZippedPath = path;
                return;
            case ReportProcessStep.PrintedCardListPdfZipped:
                outputFilePathHolder.PrintedCardListPdfZippedPath = path;
                return;
            case ReportProcessStep.PrintedCardListPdfSigned:
                outputFilePathHolder.PrintedCardListPdfSignedPath = path;
                return;
            case ReportProcessStep.DeliveryNotePsCrypted:
                outputFilePathHolder.DeliveryNotePsCryptedPath = path;
                return;
            case ReportProcessStep.DeliveryNotePdfCrypted:
                outputFilePathHolder.DeliveryNotePdfCryptedPath = path;
                return;
            case ReportProcessStep.PrintedCardListPsCrypted:
                outputFilePathHolder.PrintedCardListPsCryptedPath = path;
                return;
            case ReportProcessStep.PrintedCardListPdfCrypted:
                outputFilePathHolder.PrintedCardListPdfCryptedPath = path;
                return;
        }

        Logger.ErrorAndException(Error.ZipperCommandFailed,
            "ReportProcessStep Item Type : [{0}]", reportProcessStep.ToString());
    }
}
