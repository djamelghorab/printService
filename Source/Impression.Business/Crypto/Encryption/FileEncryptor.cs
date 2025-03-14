// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Business.Utils.Process;
using Impression.CantonConfiguration;
using Impression.CantonConfiguration.Interfaces;
using Impression.Contract;
using Impression.Enums;
using System;
using System.IO;
using System.Threading;

namespace Impression.Business.Crypto.Encryption;

public class FileEncryptor
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(FileEncryptor));

    private static readonly string FileEncryptionMode = "ENCRYPT";

    private readonly IEncryptionConfig _encryptionConfig;
    private readonly IDirectoryConfig _directoryConfig;
    private readonly ProcessManager _processManager;
    private readonly SemaphoreSlim _processSemaphore;

    public FileEncryptor(ProcessManager processManager, IConfiguration config)
    {
        _encryptionConfig = config;
        _directoryConfig = config;
        _processManager = processManager;
        _processSemaphore = new SemaphoreSlim(_encryptionConfig.NumberOfConcurrentProcesses);

        Logger.Debug("Crypt - FileCryptorPath [{0}]", _encryptionConfig.FileCryptorPath);
        Logger.Debug("Crypt - JrePath [{0}]", _directoryConfig.JrePath);
    }

    public ProcessRunResult Encrypt(string fileOrDir)
    {
        // To avoid RAM memory overload, we limit the number of concurrent Java encryption processes.
        _processSemaphore.Wait();

        try
        {
            Logger.Debug("Crypt - fileOrDir [{0}]", fileOrDir);
            string commandExe = $"{_directoryConfig.JrePath}\\bin\\java.exe";

            CheckAllFilesExist(
                _encryptionConfig.EncryptionPassword,
                _encryptionConfig.FileCryptorPath,
                commandExe,
                fileOrDir
            );

            string password = File.ReadAllText(_encryptionConfig.EncryptionPassword);

            string newFileOrDir = fileOrDir + ".aes";

            if (File.Exists(newFileOrDir))
            {
                File.Delete(newFileOrDir);
            }

            string argumentTemplate = "-Xmx{0} -XX:-UseGCOverheadLimit -Dmode={1} -Dpassword={2} -Dsource.file-path={3} -Dtarget.file-path={4} -jar {5}";

            string[] argumentValues = [
                _encryptionConfig.FileCryptorJavaOpts,
                FileEncryptionMode,
                password,
                fileOrDir,
                newFileOrDir,
                _encryptionConfig.FileCryptorPath
            ];


            var result = _processManager.Run(
                (_, dataReceived) =>
                {
                    if (string.IsNullOrEmpty(dataReceived.Data))
                    {
                        return;
                    }
                    Logger.Debug("File Cryptor result [{0}]", dataReceived.Data);
                },
                (_, dataReceived) =>
                {
                    if (string.IsNullOrEmpty(dataReceived.Data))
                    {
                        return;
                    }
                    Logger.Error(Error.FileEncryptorEncryptRunStdError, "File Cryptor error [{0}]", dataReceived.Data);
                },
                commandExe,
                argumentTemplate,
                argumentValues
            );

            return result;
        }
        catch (Exception exception)
        {
            Logger.Error(Error.FileEncryptorException, exception);
            return ProcessRunResult.Exception(exception);
        }
        finally
        {
            _processSemaphore.Release();
        }
    }

    private void CheckAllFilesExist(params string[] paths)
    {
        bool allFilesExist = true;

        foreach (string path in paths)
        {
            if (!File.Exists(path))
            {
                allFilesExist = false;

                Logger.Error(
                    Error.FileEncryptorFileNotExists,
                    "Path : [{0}]",
                    path
                );
            }
        }

        Ensure.IsTrue(allFilesExist, Error.FileEncryptorFileNotExists);
    }
}
