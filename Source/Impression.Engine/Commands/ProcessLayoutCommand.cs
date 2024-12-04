using Impression.Business.Render;
using Impression.Business.Supervisor;
using Impression.Business.Utils.Process;
using Impression.Engine.Data;
using Impression.Enums;
using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;

namespace Impression.Engine.Commands;

public class ProcessLayoutCommand : ICommand
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(ProcessLayoutCommand));

    private readonly XslTransformer _xslt;
    private readonly string _destDir;
    private readonly string _xsl;
    private readonly string _destFoDir;
    private readonly string _xslFo;
    private readonly string _xslPassword;
    private readonly Encoding _encoding;
    private readonly bool _gsGeneratePdf;
    private readonly bool _debug;
    private readonly string _pdfreader;
    private readonly FopRenderer _fop;
    private readonly string _destPrePsDir;
    private readonly PsPostProcessor _psPostProcessor;
    private readonly string _destPsDir;
    private readonly ISupervisor _supervisor;
    private readonly GsConverter _gsConverter;
    private readonly string _destPdfDir;

    public ProcessLayoutCommand(
        XslTransformer xslt,
        string destDir,
        string xsl,
        string destFoDir,
        string xslFo,
        string xslPassword,
        Encoding encoding,
        bool gsGeneratePdf,
        bool debug,
        string pdfreader,
        FopRenderer fop,
        string destPrePsDir,
        PsPostProcessor psPostProcessor,
        string destPsDir,
        ISupervisor supervisor,
        GsConverter gsConverter,
        string destPdfDir)
    {
        _xslt = xslt;
        _destDir = destDir;
        _xsl = xsl;
        _destFoDir = destFoDir;
        _xslFo = xslFo;
        _xslPassword = xslPassword;
        _encoding = encoding;
        _gsGeneratePdf = gsGeneratePdf;
        _debug = debug;
        _pdfreader = pdfreader;
        _fop = fop;
        _destPrePsDir = destPrePsDir;
        _psPostProcessor = psPostProcessor;
        _destPsDir = destPsDir;
        _supervisor = supervisor;
        _gsConverter = gsConverter;
        _destPdfDir = destPdfDir;
    }

    public void Consume(ProduceData data, Action<ItemTypeEnum, ProduceData> produce, CancellationToken cancellationToken)
    {
        string carteXml = (string)data.Data;

        Logger.Info("Transform XSL [CarteXml: {0}]", carteXml);
        string foXml = TransformXsl(_destDir, carteXml, _xsl, _xslPassword, ".foxml", _encoding);

        Logger.Info("Transform XSL-FO [CarteXml: {0}]", foXml);
        string fo = TransformXsl(_destFoDir, foXml, _xslFo, _xslPassword, ".fo", _encoding);

        if (_gsGeneratePdf && _debug)
        {
            var list = Process.GetProcessesByName(_pdfreader);
            foreach (var process in list)
            {
                process.CloseMainWindow();
                Thread.Sleep(1000);
            }
        }

        string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fo);
        Directory.CreateDirectory(_destPrePsDir);
        string filePrePs = Path.Combine(_destPrePsDir, fileNameWithoutExtension + ".pre.ps");

        var result = FopPsRenderer(fo, filePrePs);

        Logger.Debug("Render result.ExitCode: [{0}]", result.ExitCode);
        Logger.Debug("Render result.ProcessRunResultEnum: [{0}]", result.ProcessRunResultEnum);

        if (result.ProcessRunResultEnum == ProcessRunResultEnum.Exception)
        {
            Logger.Error(ErrorEnum.FopPsRendererCommandConsumeExecutionErrorException, result.Error);
            return;
        }
        else if (result.ProcessRunResultEnum == ProcessRunResultEnum.Finished
              && result.ExitCode != null
              && result.ExitCode != 0)
        {
            Logger.Error(ErrorEnum.FopPsRendererCommandConsumeExecutionErrorFinished, "Error [{0}]", result.ExitCode);
            return;
        }

        string filePs = filePrePs.Replace(".pre.ps", ".ps");
        Directory.CreateDirectory(_destPsDir);
        filePs = Path.GetFileName(filePs);
        filePs = Path.Combine(_destPsDir, filePs);
        bool success = PsPostProcess(filePrePs, filePs);

        if (!success)
        {
            Logger.Error(ErrorEnum.PsPostProcessorCommandMiseSousPliNotRendered, "Success [{0}]", success);

            var produceDataStop = new ProduceData(data.SourceId, null);
            produce(ItemTypeEnum.StopProcessing, produceDataStop);
            return;
        }

        _supervisor.Render(data.SourceId, cancellationToken);

        var fi = new FileInfo(filePs);
        Directory.CreateDirectory(_destPdfDir);
        string filePdfName = string.Format("{0}.pdf", fi.Name)
            .Replace(".ps.pdf", ".pdf");
        string filePdf = Path.Combine(_destPdfDir, filePdfName);

        var resultGsConverter = GsConverter(filePs, filePdf);

        if (resultGsConverter.ProcessRunResultEnum == ProcessRunResultEnum.Exception)
        {
            Logger.Error(ErrorEnum.GsConverterCommandConsumeExecutionErrorException, result.Error);
        }
        else if (resultGsConverter.ProcessRunResultEnum == ProcessRunResultEnum.Finished
              && resultGsConverter.ExitCode != null
              && resultGsConverter.ExitCode != 0)
        {
            Logger.Error(ErrorEnum.GsConverterCommandConsumeExecutionErrorFinished, "Error [{0}]", result.ExitCode);
            return;
        }

        if (_gsGeneratePdf && _debug)
        {
            Thread.Sleep(1000);
            Process.Start(new ProcessStartInfo
            {
                FileName = filePdf,
                UseShellExecute = true,
            });
        }

        _supervisor.PdfRender(data.SourceId, cancellationToken);

        var outputFilePathHolder = new OutputFilePathHolder()
        {
            PsPath = filePs,
            PdfPath = filePdf,
        };

        var producedata = new ProduceData(data.SourceId, outputFilePathHolder);
        produce(ItemTypeEnum.LayoutProcessed, producedata);
    }

    private string TransformXsl(
        string destDir,
        string xmlPathFile,
        string xslPathFile,
        string xslPassword,
        string fileExtension,
        Encoding encoding
        )
    {
        Directory.CreateDirectory(destDir);
        string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(xmlPathFile);
        string destFileName = Path.Combine(destDir, fileNameWithoutExtension + fileExtension);
        _xslt.Transform(xmlPathFile, xslPathFile, xslPassword, destFileName, encoding);

        return destFileName;
    }

    private ProcessRunResult FopPsRenderer(string carteFo, string filePrePs)
    {
        Logger.Info("Render [CarteFo : {0}]", carteFo);
        Logger.Debug("Render [CarteFo : {0}]", carteFo);

        bool severe;
        var result = _fop.Render(carteFo, filePrePs,
            stdout =>
            {
                if (string.IsNullOrEmpty(stdout))
                {
                    return;
                }

                Logger.Info("Render [{0}]", stdout);
                Logger.Debug("Render [{0}]", stdout);
            },
            stderr =>
            {
                if (string.IsNullOrEmpty(stderr))
                {
                    return;
                }

                severe = false;

                if (stderr.Contains("Failed to read font file"))
                {
                    Logger.Error(ErrorEnum.FopPsRendererCommandConsumeFontNotFound, "Error [{0}]", stderr);
                    return;
                }

                //20181017
                //Gestion des caractères spéciaux non disponnible dans Helvetica
                if (_fop.GlyphNotAvailable.IsMatch(stderr))
                {
                    Logger.Warning(WarningEnum.FopPsRendererCommandCharacterNotAvailable, "Warning [{0}]", stderr);
                }

                //20180205
                //Nous souhaitons générer une erreur si on obtient un tel message:
                ////WARNING: Font "Code 128,normal,400" not found. Substituting with "any,normal,400".
                //Cela indique qu'une police n'est pas installée et par conséquent les certificats générés
                //ne seront pas valides.
                //Selon la langue de l'ordinateur exécutant le programme, le WARNING peut être différent: WARNUNG en allemand par exemple.
                //Nous avons eu ce problème avec Thurgovie.
                //Cependant certaines polices sans grande importance peuvent être inexistante mais on ne 
                //souhaite pas pour autant générer d'erreur:
                ////WARNING: Font "Symbol,normal,700" not found. Substituting with "Symbol,normal,400".
                ////WARNING: Font "ZapfDingbats,normal,700" not found. Substituting with "ZapfDingbats,normal,400".
                //La stratégie consiste donc à spécifier les différentes polices pour lesquels on souhaite
                //faire apparaître un message d'erreur.
                if (stderr.Contains("Font"))
                {
                    bool policeImportante = false;
                    bool subsitutionMemePoliceGraisseDifferente = false;
                    //Par ailleurs s'il y a une substistution avec la même police mais une graisse différente, on ne veut pas
                    //générer d'erreur :
                    ////WARNING: Font "Code 128,normal,700" not found. Substituting with "Code 128,normal,400".

                    if (stderr.Contains("Code 128,"))
                    {
                        policeImportante = true;
                    }

                    if (stderr.Contains("Code 128,") && stderr.Contains("Substituting with \"Code 128"))
                    {
                        subsitutionMemePoliceGraisseDifferente = true;
                    }

                    if (policeImportante && !subsitutionMemePoliceGraisseDifferente)
                    {
                        Logger.Error(ErrorEnum.FopPsRendererCommandConsumeFontNotInstalled, "Error [{0}]", stderr);
                        return;
                    }
                }

                if (stderr.Contains("SEVERE"))
                {
                    severe = true;
                }

                if (stderr.Contains("Error: "))
                {
                    severe = true;
                }

                if (severe)
                {
                    Logger.Error(ErrorEnum.FopPsRendererCommandConsumeRenderError, "Error [{0}]", stderr);
                }
                else
                {
                    Logger.Debug("Render [{0}]", stderr);
                }

                var page = _fop.PageRendered.Match(stderr);
                if (page.Success)
                {
                    Logger.Info("Render [Page    : {0}]", page.Groups[1].Value);
                    Logger.Debug("Render [Page    : {0}]", page.Groups[1].Value);
                }
            }
        );

        return result;
    }

    private bool PsPostProcess(string filePrePs, string filePs)
    {
        Logger.Debug("PsPostProcess [Pre.Ps: {0}]", filePrePs);
        Logger.Debug("PsPostProcess [Processed: {0}]", filePs);

        if (!File.Exists(filePrePs))
        {
            Logger.Error(ErrorEnum.PsPostProcessorCommandPsFileNotFound, "File not found [{0}]", filePrePs);
        }

        File.Delete(filePs);

        bool success;

        using (var instream = new FileStream(filePrePs, FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            using var outstream = new FileStream(filePs, FileMode.CreateNew, FileAccess.Write, FileShare.Read);

            success = _psPostProcessor.PostProcess(instream, outstream);
            Logger.Info("PostProcess Success [{0}]", success);
        }

        return success;
    }

    private ProcessRunResult GsConverter(string filePs, string filePdf)
    {
        Logger.Debug("Convert [Ps : {0}]", filePs);
        Logger.Debug("Convert [Pdf : {0}]", filePdf);

        bool severe = false;
        var result = _gsConverter.Ps2Pdf(filePs, filePdf,
            stdout =>
            {
                Logger.Debug("Convert [{0}]", stdout);
            },
            stderr =>
            {
                if (stderr == null)
                {
                    return;
                }
                if (stderr.Contains("Error:"))
                {
                    severe = true;
                }
                if (severe)
                {
                    Logger.Error(ErrorEnum.GsConverterCommandConsumeRenderError, "Error [{0}]", stderr);
                }
                else
                {
                    Logger.Debug("Convert [{0}]", stderr);
                }
            }
        );

        return result;
    }
}