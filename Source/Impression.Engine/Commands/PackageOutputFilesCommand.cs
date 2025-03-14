// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Business.Crypto.Encryption;
using Impression.Business.Crypto.Signature;
using Impression.Business.Supervisor;
using Impression.Business.Utils;
using Impression.Business.Utils.Process;
using Impression.Engine.Data;
using Impression.Enums;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace Impression.Engine.Commands;

public class PackageOutputFilesCommand : ICommand
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(PackageOutputFilesCommand));

    private readonly bool _signatureEnabled;
    private readonly Signer _signer;
    private readonly IStateSupervisor _stateSupervisor;
    private readonly FileZipper _fileZipper;
    private readonly string _zipDir;
    private readonly VcpsContext _vcpsContext;
    private readonly bool _encryptionPsExecution;
    private readonly bool _encryptionPdfExecution;
    private readonly FileEncryptor _fileEncryptor;
    private readonly string _encryptedDir;

    private readonly object _syncRoot = new();
    private int _counter;

    public PackageOutputFilesCommand(
        bool signatureEnabled,
        Signer signer,
        IStateSupervisor stateSupervisor,
        FileZipper fileZipper,
        string zipDir,
        VcpsContext vcpsContext,
        bool encryptionPsExecution,
        bool encryptionPdfExecution,
        FileEncryptor fileEncryptor,
        string encryptedDir)
    {
        _signatureEnabled = signatureEnabled;
        _signer = signer;
        _stateSupervisor = stateSupervisor;
        _fileZipper = fileZipper;
        _zipDir = zipDir;
        _vcpsContext = vcpsContext;
        _encryptionPsExecution = encryptionPsExecution;
        _encryptionPdfExecution = encryptionPdfExecution;
        _fileEncryptor = fileEncryptor;
        _encryptedDir = encryptedDir;
    }

    public void Consume(ProducedData inputData, IProducer producer, CancellationToken cancellationToken)
    {
        var outputFilePathHolder = (OutputFilePathHolder)inputData.Data;

        if (_signatureEnabled)
        {
            SignPs(outputFilePathHolder, cancellationToken);
            _stateSupervisor.SignPs(inputData.SourceId, cancellationToken);
        }

        ZipPs(outputFilePathHolder, cancellationToken);
        _stateSupervisor.ZipPs(inputData.SourceId, cancellationToken);

        if (_signatureEnabled)
        {
            SignPdf(outputFilePathHolder, cancellationToken);
            _stateSupervisor.SignPdf(inputData.SourceId, cancellationToken);
        }

        ZipPdf(outputFilePathHolder, cancellationToken);
        _stateSupervisor.ZipPdf(inputData.SourceId, cancellationToken);

        Encrypt(inputData.SourceId, outputFilePathHolder, FileFormat.Ps, _encryptionPsExecution, cancellationToken);
        if (_encryptionPsExecution)
        {
            _stateSupervisor.EncryptPs(inputData.SourceId, cancellationToken);
        }

        Encrypt(inputData.SourceId, outputFilePathHolder, FileFormat.Pdf, _encryptionPdfExecution, cancellationToken);
        if (_encryptionPdfExecution)
        {
            _stateSupervisor.EncryptPdf(inputData.SourceId, cancellationToken);
        }

        _stateSupervisor.Finish(inputData.SourceId, cancellationToken);

        // This command is the last of the pipeline so there's nothing to produce
    }

    private void SignPs(OutputFilePathHolder outputFilePathHolder, CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return;
        }

        string psFileToSign = outputFilePathHolder.PsPath;
        string signedPsFilePath = string.Format("{0}.p7", psFileToSign);

        _signer.Sign(psFileToSign, signedPsFilePath);

        outputFilePathHolder.PsSignedPath = signedPsFilePath;
    }

    private void SignPdf(OutputFilePathHolder outputFilePathHolder, CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return;
        }

        string pdfFileToSign = outputFilePathHolder.PdfPath;
        string signedPdfFilePath = string.Format("{0}.p7", pdfFileToSign);

        _signer.Sign(pdfFileToSign, signedPdfFilePath);

        outputFilePathHolder.PdfSignedPath = signedPdfFilePath;
    }

    private void ZipPs(OutputFilePathHolder outputFilePathHolder, CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return;
        }

        if (_vcpsContext.EvotingConfigFileCounter <= 0)
        {
            Logger.Error(Error.GenerateReportEvotingConfigFileCounterNotSet,
                "Zip EvotingConfigFileCounterNotSet");
            return;
        }

        var filesToAdd = new List<string>
        {
            outputFilePathHolder.PsPath
        };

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

        lock (_syncRoot)
        {
            Interlocked.Increment(ref _counter);

            var fileInfo = new FileInfo(zipFullPath);
            Directory.CreateDirectory(fileInfo.Directory.FullName);
            //20160208
            //Les dossiers zippés sont enregistrés dans le dossier Impression.Zip.Dir
            //de l'App.config.
            //On ne supprime pas l'ensemble du contenu du dossier Zip mais
            //Uniquement les zip qui ont le même nom que ceux qui vont être créés.
            File.Delete(fileInfo.FullName);

            _fileZipper.Add(zipFullPath, filesToAdd);
            Logger.Debug("Zip [Count: {0}/{1}]", _counter,
                _vcpsContext.EvotingConfigFileCounter);
        }
    }

    private void ZipPdf(OutputFilePathHolder outputFilePathHolder, CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return;
        }

        if (_vcpsContext.EvotingConfigFileCounter <= 0)
        {
            Logger.Error(Error.GenerateReportEvotingConfigFileCounterNotSet,
                "Zip EvotingConfigFileCounterNotSet");
            return;
        }

        var filesToAdd = new List<string>
        {
            outputFilePathHolder.PdfPath
        };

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

        lock (_syncRoot)
        {
            Interlocked.Increment(ref _counter);

            var fileInfo = new FileInfo(zipFullPath);
            Directory.CreateDirectory(fileInfo.Directory.FullName);
            //20160208
            //Les dossiers zippés sont enregistrés dans le dossier Impression.Zip.Dir
            //de l'App.config.
            //On ne supprime pas l'ensemble du contenu du dossier Zip mais
            //Uniquement les zip qui ont le même nom que ceux qui vont être créés.
            File.Delete(fileInfo.FullName);

            _fileZipper.Add(zipFullPath, filesToAdd);
            Logger.Debug("Zip [Count: {0}/{1}]", _counter,
                _vcpsContext.EvotingConfigFileCounter);
        }
    }

    private void Encrypt(
        string file,
        OutputFilePathHolder outputFilePathHolder,
        FileFormat fileFormat,
        bool execution,
        CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return;
        }

        string zipFullPath = string.Empty;
        if (fileFormat == FileFormat.Ps)
        {
            zipFullPath = outputFilePathHolder.PsZippedPath;
        }
        else if (fileFormat == FileFormat.Pdf)
        {
            zipFullPath = outputFilePathHolder.PdfZippedPath;
        }

        if (!execution)
        {
            Logger.Info("Not Crypt [{0}Zip : {1}]",
                fileFormat.ToString(), file);
            return;
        }

        var result = _fileEncryptor.Encrypt(zipFullPath);

        // Lorsque l'on crypte un fichier avec File Cryptor, celui-ci laisse libre choix au nommage du fichier de sortie.
        // Par convention, nous avons rajouté .aes au fichier
        // p. ex. C:\test.txt -> C:\test.txt.aes

        string zipCryptedFullPath = Path.Combine(
            Path.GetDirectoryName(zipFullPath),
            Path.GetFileName(zipFullPath) + ".aes");

        if (fileFormat == FileFormat.Ps)
        {
            outputFilePathHolder.PsCryptedPath = zipCryptedFullPath;
        }
        else if (fileFormat == FileFormat.Pdf)
        {
            outputFilePathHolder.PdfCryptedPath = zipCryptedFullPath;
        }

        if (result.ProcessRunResultState == ProcessRunResultState.Exception)
        {
            Logger.Error(Error.VotingCardEncryptionException, result.Error);
        }
        else if (result.ProcessRunResultState == ProcessRunResultState.Finished
            && result.ExitCode != null
            && result.ExitCode != 0)
        {
            Logger.Error(Error.VotingCardEncryptionError, "Error during encryption with [ExitCode: {0}]. Check logs for detailed error.", result.ExitCode);
        }
        else
        {
            string sourceFile = zipCryptedFullPath;
            string sourceFileNameWithExtension = Path.GetFileName(sourceFile);
            string destinationFile = Path.Combine(_encryptedDir, sourceFileNameWithExtension);

            CreateDirectoryEncrypted();
            MoveFile(sourceFile, destinationFile, cancellationToken);
        }
    }

    private void CreateDirectoryEncrypted()
    {
        if (!Directory.Exists(_encryptedDir))
        {
            Logger.Debug("Create [Dir : {0}]", _encryptedDir);
            Directory.CreateDirectory(_encryptedDir);
        }
    }

    private void MoveFile(string sourceFile, string destinationFile, CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return;
        }

        Logger.Debug("Move [From : {0} ; To : {1}]", sourceFile, destinationFile);
        if (File.Exists(destinationFile))
        {
            Logger.Debug("Delete [File : {0}]", destinationFile);
            File.Delete(destinationFile);
        }

        File.Move(sourceFile, destinationFile);
    }
}