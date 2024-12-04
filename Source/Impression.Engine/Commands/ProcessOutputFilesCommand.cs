using Impression.Business.Crypto.Encryption;
using Impression.Business.Crypto.Signature;
using Impression.Business.Supervisor;
using Impression.Business.Utils;
using Impression.Business.Utils.Process;
using Impression.Engine.Data;
using Impression.Enums;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace Impression.Engine.Commands;

public class ProcessOutputFilesCommand : ICommand
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(ProcessOutputFilesCommand));

    private readonly bool _signatureEnabled;
    private readonly Signer _signer;
    private readonly ISupervisor _supervisor;
    private readonly FileZipper _zipper;
    private readonly string _zipDir;
    private readonly ImpressionContext _ctx;
    private readonly bool _encryptionPsExecution;
    private readonly bool _encryptionPdfExecution;
    private readonly AxCrypt _axCrypt;
    private readonly string _axDir;

    private readonly object _syncroot = new();
    private int _counter;

    public ProcessOutputFilesCommand(
        bool signatureEnabled,
        Signer signer,
        ISupervisor supervisor,
        FileZipper zipper,
        string zipDir,
        ImpressionContext ctx,
        bool encryptionPsExecution,
        bool encryptionPdfExecution,
        AxCrypt axCrypt,
        string axDir)
    {
        _signatureEnabled = signatureEnabled;
        _signer = signer;
        _supervisor = supervisor;
        _zipper = zipper;
        _zipDir = zipDir;
        _ctx = ctx;
        _encryptionPsExecution = encryptionPsExecution;
        _encryptionPdfExecution = encryptionPdfExecution;
        _axCrypt = axCrypt;
        _axDir = axDir;
    }

    public void Consume(ProduceData data, Action<ItemTypeEnum, ProduceData> produce, CancellationToken cancellationToken)
    {
        Logger.Info("Signature enabled : [{0}]", _signatureEnabled);

        var outputFilePathHolder = (OutputFilePathHolder)data.Data;

        if (_signatureEnabled)
        {
            SignPs(outputFilePathHolder);
            _supervisor.SignPs(data.SourceId, cancellationToken);
        }

        ZipPs(outputFilePathHolder);
        _supervisor.ZipPs(data.SourceId, cancellationToken);

        if (_signatureEnabled)
        {
            SignPdf(outputFilePathHolder);
            _supervisor.SignPdf(data.SourceId, cancellationToken);
        }

        ZipPdf(outputFilePathHolder);
        _supervisor.ZipPdf(data.SourceId, cancellationToken);

        AxCrypt(data.SourceId, outputFilePathHolder, FormatFichierEnum.Ps, _encryptionPsExecution);
        if (_encryptionPsExecution)
        {
            _supervisor.CryptPs(data.SourceId, cancellationToken);
        }

        AxCrypt(data.SourceId, outputFilePathHolder, FormatFichierEnum.Pdf, _encryptionPdfExecution);
        if (_encryptionPdfExecution)
        {
            _supervisor.CryptPdf(data.SourceId, cancellationToken);
        }

        _supervisor.Finish(data.SourceId, cancellationToken);

        var producedata = new ProduceData(data.SourceId, outputFilePathHolder);
        produce(ItemTypeEnum.OutputFilesProcessed, producedata);
    }

    private void SignPs(OutputFilePathHolder outputFilePathHolder)
    {
        string psFileToSign = outputFilePathHolder.PsPath;
        string signedPsFilePath = string.Format("{0}.p7", psFileToSign);

        _signer.Sign(psFileToSign, signedPsFilePath);

        outputFilePathHolder.PsSignedPath = signedPsFilePath;
    }

    private void SignPdf(OutputFilePathHolder outputFilePathHolder)
    {
        string pdfFileToSign = outputFilePathHolder.PdfPath;
        string signedPdfFilePath = string.Format("{0}.p7", pdfFileToSign);

        _signer.Sign(pdfFileToSign, signedPdfFilePath);

        outputFilePathHolder.PdfSignedPath = signedPdfFilePath;
    }

    private void ZipPs(OutputFilePathHolder outputFilePathHolder)
    {
        if (_ctx.EvotingConfigFileCounter <= 0)
        {
            Logger.Error(ErrorEnum.ZipperCommandConsumeElecteurDatFileCounterNotSet,
                "Zip ElecteurDatFileCounterNotSet");
            return;
        }

        var filesToAdd = new List<string>();

        filesToAdd.Add(outputFilePathHolder.PsPath);

        if (!string.IsNullOrEmpty(outputFilePathHolder.PsSignedPath))
        {
            filesToAdd.Add(outputFilePathHolder.PsSignedPath);
        }

        //Si la signature est activée, le fichier reçu porte l'extension .ps.p7s
        //Sinon, le fichier reçu porte l'extension .ps
        //Peu importe le cas, on souhaite tout enlever
        string fileWithoutExtension = Path.GetFileName(filesToAdd[0]);

        string zipFullPath = Path.Combine(_zipDir, fileWithoutExtension + ".zip");

        outputFilePathHolder.PsZippedPath = zipFullPath;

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

            _zipper.Add(zipFullPath, filesToAdd);
            Logger.Debug("Zip [Count: {0}/{1}]", _counter,
                _ctx.EvotingConfigFileCounter);
        }
    }

    private void ZipPdf(OutputFilePathHolder outputFilePathHolder)
    {
        if (_ctx.EvotingConfigFileCounter <= 0)
        {
            Logger.Error(ErrorEnum.ZipperCommandConsumeElecteurDatFileCounterNotSet,
                "Zip ElecteurDatFileCounterNotSet");
            return;
        }

        var filesToAdd = new List<string>();

        filesToAdd.Add(outputFilePathHolder.PdfPath);

        if (!string.IsNullOrEmpty(outputFilePathHolder.PdfSignedPath))
        {
            filesToAdd.Add(outputFilePathHolder.PdfSignedPath);
        }

        //Si la signature est activée, le fichier reçu porte l'extension .ps.p7s
        //Sinon, le fichier reçu porte l'extension .ps
        //Peu importe le cas, on souhaite tout enlever
        string fileWithoutExtension = Path.GetFileName(filesToAdd[0]);

        string zipFullPath = Path.Combine(_zipDir, fileWithoutExtension + ".zip");

        outputFilePathHolder.PdfZippedPath = zipFullPath;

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

            _zipper.Add(zipFullPath, filesToAdd);
            Logger.Debug("Zip [Count: {0}/{1}]", _counter,
                _ctx.EvotingConfigFileCounter);
        }
    }

    private void AxCrypt(
        string file,
        OutputFilePathHolder outputFilePathHolder,
        FormatFichierEnum formatFichierEnum,
        bool execution)
    {
        string zipFullPath = string.Empty;
        if (formatFichierEnum == FormatFichierEnum.Ps)
        {
            zipFullPath = outputFilePathHolder.PsZippedPath;
        }
        else if (formatFichierEnum == FormatFichierEnum.Pdf)
        {
            zipFullPath = outputFilePathHolder.PdfZippedPath;
        }

        if (!execution)
        {
            Logger.Info("Not Crypt [{0}Zip : {1}]",
                formatFichierEnum.ToString(), file);
            return;
        }

        var result = _axCrypt.Crypt(zipFullPath);

        //Lorsque l'on crypte un fichier avec AxCrypt, celui-ci supprime l'extension et l'ajoute
        //avec un tiret dans le nom suivi de l'extension .axx
        //p. ex. C:\test.txt -> C:\test-txt.axx

        string zipCryptedFullPath = Path.Combine(
            Path.GetDirectoryName(zipFullPath),
            Path.GetFileNameWithoutExtension(zipFullPath) + "-zip.axx");

        if (formatFichierEnum == FormatFichierEnum.Ps)
        {
            outputFilePathHolder.PsCryptedPath = zipCryptedFullPath;
        }
        else if (formatFichierEnum == FormatFichierEnum.Pdf)
        {
            outputFilePathHolder.PdfCryptedPath = zipCryptedFullPath;
        }

        if (result.ProcessRunResultEnum == ProcessRunResultEnum.Exception)
        {
            Logger.Error(ErrorEnum.AxCryptCommandConsumeExecutionException, result.Error);
        }
        else if (result.ProcessRunResultEnum == ProcessRunResultEnum.Finished
            && result.ExitCode != null
            && result.ExitCode != 0)
        {
            Logger.Error(ErrorEnum.AxCryptCommandConsumeExecutionError, "Error [{0}]", result.ExitCode);
        }
        else
        {
            string sourceFile = zipCryptedFullPath;
            string sourceFileNameWithExtension = Path.GetFileName(sourceFile);
            string destinationFile = Path.Combine(_axDir, sourceFileNameWithExtension);

            CreateDirectoryAxx();
            MoveFile(sourceFile, destinationFile);
        }
    }

    private void CreateDirectoryAxx()
    {
        if (!Directory.Exists(_axDir))
        {
            Logger.Debug("Create [Dir : {0}]", _axDir);
            Directory.CreateDirectory(_axDir);
        }
    }

    private void MoveFile(string sourceFile, string destinationFile)
    {
        Logger.Debug("Move [From : {0} ; To : {1}]", sourceFile, destinationFile);
        if (File.Exists(destinationFile))
        {
            Logger.Debug("Delete [File : {0}]", destinationFile);
            File.Delete(destinationFile);
        }

        File.Move(sourceFile, destinationFile);
    }
}