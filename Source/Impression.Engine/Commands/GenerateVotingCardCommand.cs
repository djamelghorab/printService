// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Business.Render;
using Impression.Business.Supervisor;
using Impression.Business.Utils.Process;
using Impression.Engine.Commands.Utils;
using Impression.Engine.Data;
using Impression.Enums;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;

namespace Impression.Engine.Commands;

/// <summary>
/// Command that generates voting card documents by transforming XML files into PostScript and PDF formats.
/// </summary>
public class GenerateVotingCardCommand : ICommand
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(GenerateVotingCardCommand));

    private readonly XslTransformer _xslTransformer;
    private readonly string _destDir;
    private readonly string _xsl;
    private readonly string _destFoDir;
    private readonly string _xslFo;
    private readonly Encoding _encoding;
    private readonly bool _ghostScriptGeneratePdf;
    private readonly bool _debug;
    private readonly string _pdfReader;
    private readonly FopRenderer _fopRenderer;
    private readonly string _destPrePsDir;
    private readonly PostScriptProcessor _psPostProcessor;
    private readonly string _destPsDir;
    private readonly IStateSupervisor _stateSupervisor;
    private readonly GhostScriptConverter _ghostScriptConverter;
    private readonly string _destPdfDir;


    /// <summary>
    /// Initializes a new instance of the GenerateVotingCardCommand class.
    /// </summary>
    public GenerateVotingCardCommand(
        XslTransformer xslTransformer,
        string destDir,
        string xsl,
        string destFoDir,
        string xslFo,
        Encoding encoding,
        bool ghostScriptGeneratePdf,
        bool debug,
        string pdfReader,
        FopRenderer fopRenderer,
        string destPrePsDir,
        PostScriptProcessor psPostProcessor,
        string destPsDir,
        IStateSupervisor stateSupervisor,
        GhostScriptConverter ghostScriptConverter,
        string destPdfDir)
    {
        _xslTransformer = xslTransformer;
        _destDir = destDir;
        _xsl = xsl;
        _destFoDir = destFoDir;
        _xslFo = xslFo;
        _encoding = encoding;
        _ghostScriptGeneratePdf = ghostScriptGeneratePdf;
        _debug = debug;
        _pdfReader = pdfReader;
        _fopRenderer = fopRenderer;
        _destPrePsDir = destPrePsDir;
        _psPostProcessor = psPostProcessor;
        _destPsDir = destPsDir;
        _stateSupervisor = stateSupervisor;
        _ghostScriptConverter = ghostScriptConverter;
        _destPdfDir = destPdfDir;
    }

    /// <summary>
    /// Transforms a voting card XML into a PostScript file, converts it to PDF, 
    /// and produces a PackageOutputFilesCommand with the generated files.
    /// </summary>
    public void Consume(ProducedData inputData, IProducer producer, CancellationToken cancellationToken)
    {
        string votingCardXml = (string)inputData.Data;

        Logger.Info("Transform XSL [XmlCard: {0}]", votingCardXml);
        string votingCardFoXml = TransformXsl(_destDir, votingCardXml, _xsl, ".foxml", _encoding);

        if (cancellationToken.IsCancellationRequested)
        {
            return;
        }

        Logger.Info("Transform XSL-FO [XmlCard: {0}]", votingCardFoXml);
        string votingCardFo = TransformXsl(_destFoDir, votingCardFoXml, _xslFo, ".fo", _encoding);

        if (cancellationToken.IsCancellationRequested)
        {
            return;
        }

        string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(votingCardFo);
        Directory.CreateDirectory(_destPrePsDir);
        string filePrePs = Path.Combine(_destPrePsDir, fileNameWithoutExtension + ".pre.ps");

        var processRunResult = FopPsRenderer(votingCardFo, filePrePs);

        Logger.Debug("Render processRunResult.ExitCode: [{0}]", processRunResult.ExitCode);
        Logger.Debug("Render processRunResult.ProcessRunResultState: [{0}]", processRunResult.ProcessRunResultState);

        if (processRunResult.ProcessRunResultState == ProcessRunResultState.Exception)
        {
            Logger.Error(Error.FopPsRendererCommandConsumeExecutionErrorException, processRunResult.Error);
            return;
        }
        else if (processRunResult.ProcessRunResultState == ProcessRunResultState.Finished
              && processRunResult.ExitCode != null
              && processRunResult.ExitCode != 0)
        {
            Logger.Error(Error.FopPsRendererCommandConsumeExecutionErrorFinished, "FOP ExitCode [{0}]", processRunResult.ExitCode);
            return;
        }

        if (cancellationToken.IsCancellationRequested)
        {
            return;
        }

        string filePs = filePrePs.Replace(".pre.ps", ".ps");
        Directory.CreateDirectory(_destPsDir);
        filePs = Path.GetFileName(filePs);
        filePs = Path.Combine(_destPsDir, filePs);
        bool success = PsPostProcess(filePrePs, filePs);

        if (!success)
        {
            Logger.Error(Error.PsPostProcessorCommandEnvelopeStuffingNotRendered, "Success [{0}]", success);
            var produceDataStop = new ProducedData(inputData.SourceId, null);
            producer.Produce<StopProcessingCommand>(produceDataStop);
            return;
        }

        if (cancellationToken.IsCancellationRequested)
        {
            return;
        }

        _stateSupervisor.Render(inputData.SourceId, cancellationToken);
        AutoClosePdfReaderInDebug();

        var psFileInfo = new FileInfo(filePs);
        Directory.CreateDirectory(_destPdfDir);
        string pdfFileName = string.Format("{0}.pdf", psFileInfo.Name)
            .Replace(".ps.pdf", ".pdf");
        string pdfFile = Path.Combine(_destPdfDir, pdfFileName);

        var ghostScriptsConverterResult = GhostScriptConverter(filePs, pdfFile);

        if (ghostScriptsConverterResult.ProcessRunResultState == ProcessRunResultState.Exception)
        {
            Logger.Error(Error.GhostScriptConverterCommandConsumeExecutionErrorException, processRunResult.Error);
        }
        else if (ghostScriptsConverterResult.ProcessRunResultState == ProcessRunResultState.Finished
              && ghostScriptsConverterResult.ExitCode != null
              && ghostScriptsConverterResult.ExitCode != 0)
        {
            Logger.Error(Error.GhostScriptConverterCommandConsumeExecutionErrorFinished, "GhostScript ExitCode [{0}]", processRunResult.ExitCode);
            return;
        }

        if (cancellationToken.IsCancellationRequested)
        {
            return;
        }

        AutoOpenPdfReaderInDebug(pdfFile);

        _stateSupervisor.RenderPdf(inputData.SourceId, cancellationToken);

        var outputFilePathHolder = new OutputFilePathHolder()
        {
            PsPath = filePs,
            PdfPath = pdfFile,
        };

        var outputData = new ProducedData(inputData.SourceId, outputFilePathHolder);
        producer.Produce<PackageOutputFilesCommand>(outputData);
    }

    /// <summary>
    /// Automatically closes the PDF reader application during debug mode if needed.
    /// </summary>
    private void AutoClosePdfReaderInDebug()
    {
        if (_ghostScriptGeneratePdf && _debug)
        {
            var processes = Process.GetProcessesByName(_pdfReader);
            foreach (var process in processes)
            {
                process.CloseMainWindow();
                process.Dispose();
                Thread.Sleep(1000);
            }
        }
    }

    /// <summary>
    /// Automatically opens the generated PDF file during debug mode if needed.
    /// </summary>
    private void AutoOpenPdfReaderInDebug(string pdfFile)
    {
        if (_ghostScriptGeneratePdf && _debug)
        {
            Thread.Sleep(1000);
            Process.Start(new ProcessStartInfo
            {
                FileName = pdfFile,
                UseShellExecute = true,
            });
        }
    }

    /// <summary>
    /// Applies an XSL transformation to an XML file and generates a new output file.
    /// </summary>
    private string TransformXsl(
        string destDir,
        string xmlPathFile,
        string xslPathFile,
        string fileExtension,
        Encoding encoding
        )
    {
        Directory.CreateDirectory(destDir);
        string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(xmlPathFile);
        string destFileName = Path.Combine(destDir, fileNameWithoutExtension + fileExtension);
        _xslTransformer.Transform(xmlPathFile, xslPathFile, destFileName, encoding);
        return destFileName;
    }

    /// <summary>
    /// Renders a FO (Formatting Objects) file into a PostScript file using FOP.
    /// </summary>
    private ProcessRunResult FopPsRenderer(string FoCard, string filePrePs)
    {
        Logger.Info("Render [FoCard : {0}]", FoCard);
        Logger.Debug("Render [FoCard : {0}]", FoCard);

        var processRunResult = _fopRenderer.Render(FoCard, filePrePs,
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

                // Handling of special characters not available in Helvetica
                if (_fopRenderer.GlyphNotAvailable.IsMatch(stderr))
                {
                    Logger.Warning(Warning.FopPsRendererCommandCharacterNotAvailable, "Warning [{0}]", stderr);
                }

                if (HasUnavailableFontError(stderr))
                {
                    return;
                }

                bool isSevereError = IsSevereError(stderr);

                if (isSevereError)
                {
                    Logger.Error(Error.FopPsRendererCommandConsumeRenderError, stderr);
                }
                else
                {
                    Logger.Debug("Render [{0}]", stderr);
                }

                LogPageMatch(stderr);
            }
        );

        return processRunResult;
    }

    /// <summary>
    /// Checks whether the given error message indicates a missing important font during document generation.
    /// 
    /// Some warnings about missing fonts (e.g., "Code 128") are considered critical and trigger an error,
    /// while others (e.g., "Symbol" or "ZapfDingbats") are ignored.
    /// 
    /// The method also accounts for cases where the missing font warning is related to boldness variations
    /// rather than the font itself missing entirely.
    /// </summary>
    private bool HasUnavailableFontError(string stderr)
    {
        if (stderr.Contains("Failed to read font file"))
        {
            Logger.Error(Error.FopPsRendererCommandConsumeFontNotFound, stderr);
            return true;
        }

        if (stderr.Contains("Font"))
        {
            bool importantFont = false;
            bool substitutionSameFontDifferentBoldness = false;

            if (stderr.Contains("Code 128,"))
            {
                importantFont = true;
            }

            if (stderr.Contains("Code 128,") && stderr.Contains("Substituting with \"Code 128"))
            {
                substitutionSameFontDifferentBoldness = true;
            }

            if (importantFont && !substitutionSameFontDifferentBoldness)
            {
                Logger.Error(Error.FopPsRendererCommandConsumeFontNotInstalled, stderr);
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Determines whether the error message indicates a severe problem during rendering.
    /// </summary>
    private static bool IsSevereError(string stderr)
    {
        bool isSevereError = false;

        if (stderr.Contains("SEVERE"))
        {
            isSevereError = true;
        }

        if (stderr.Contains("Error: "))
        {
            isSevereError = true;
        }

        return isSevereError;
    }

    /// <summary>
    /// Logs the number of the rendered page based on the stderr output.
    /// </summary>
    private void LogPageMatch(string stderr)
    {
        var page = _fopRenderer.PageRendered.Match(stderr);
        if (page.Success)
        {
            Logger.Info("Render [Page    : {0}]", page.Groups[1].Value);
            Logger.Debug("Render [Page    : {0}]", page.Groups[1].Value);
        }
    }

    /// <summary>
    /// Post-processes a generated PostScript file to finalize it for further use.
    /// </summary>
    private bool PsPostProcess(string filePrePs, string filePs)
    {
        Logger.Debug("PsPostProcess [Pre.Ps: {0}]", filePrePs);
        Logger.Debug("PsPostProcess [Processed: {0}]", filePs);

        if (!File.Exists(filePrePs))
        {
            Logger.Error(Error.PsPostProcessorCommandPsFileNotFound, "File not found [{0}]", filePrePs);
        }

        File.Delete(filePs);

        bool success;

        using (var inStream = new FileStream(filePrePs, FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            using var outStream = new FileStream(filePs, FileMode.CreateNew, FileAccess.Write, FileShare.Read);

            success = _psPostProcessor.PostProcess(inStream, outStream);
            Logger.Info("PostProcess Success [{0}]", success);
        }

        return success;
    }

    /// <summary>
    /// Converts a PostScript file into a PDF file using GhostScript.
    /// </summary>
    private ProcessRunResult GhostScriptConverter(string filePs, string filePdf)
    {
        Logger.Debug("Convert [Ps : {0}]", filePs);
        Logger.Debug("Convert [Pdf : {0}]", filePdf);

        bool isSevereError = false;
        var result = _ghostScriptConverter.Ps2Pdf(filePs, filePdf,
            stdOut =>
            {
                Logger.Debug("Convert [{0}]", stdOut);
            },
            stdErr =>
            {
                if (stdErr == null)
                {
                    return;
                }
                if (stdErr.Contains("Error:"))
                {
                    isSevereError = true;
                }
                if (isSevereError)
                {
                    Logger.Error(Error.GhostScriptConverterCommandConsumeRenderError, stdErr);
                }
                else
                {
                    Logger.Debug("Convert [{0}]", stdErr);
                }
            }
        );

        return result;
    }
}