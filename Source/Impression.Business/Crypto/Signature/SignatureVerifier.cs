// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Business.Utils.Process;
using Impression.Configuration.Interfaces;
using Impression.Contract;
using Impression.Enums;
using System;
using System.IO;
using System.Text.Json;

namespace Impression.Business.Crypto.Signature;

/// <summary>
/// Class based on Java xml-signature tool for signature verification.
/// It performs XSD validation according to the latest DIS standards.
/// It verifies the XML file's signature (present in the signature tag).
/// </summary>
public class SignatureVerifier
{
    private static readonly string EvotingConfig = "CONFIG";
    private static readonly string EvotingPrint = "PRINT";

    private readonly ISignatureConfig _signatureConfig;
    private readonly IDirectoryConfig _directoryConfig;
    private readonly ProcessManager _processManager;

    public SignatureVerifier(
        ISignatureConfig signatureConfig,
        IDirectoryConfig directoryConfig,
        ProcessManager processManager
        )
    {
        _signatureConfig = signatureConfig;
        _directoryConfig = directoryConfig;
        _processManager = processManager;
    }

    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(SignatureVerifier));

    public bool ValidateConfiguration(string xmlFilePath)
    {
        return VerifySignature(xmlFilePath, EvotingConfig);
    }

    public bool ValidateEvotingPrint(string xmlFilePath)
    {
        return VerifySignature(xmlFilePath, EvotingPrint);
    }

    private bool VerifySignature(string xmlFilePath, string disFileType)
    {
        Logger.Debug("VerifySignature - xmlFilePath [{0}]", xmlFilePath);
        Logger.Debug("VerifySignature - disFileType [{0}]", disFileType);

        Logger.Debug("VerifySignature - SignatureKeyStore [{0}]", _signatureConfig.SignatureKeyStore);
        Logger.Debug("VerifySignature - SignatureKeyStorePassword [{0}]", _signatureConfig.SignatureKeyStorePassword);
        Logger.Debug("VerifySignature - SignatureVerifyXmlSignatureTool [{0}]", _signatureConfig.SignatureVerifyXmlSignatureTool);
        Logger.Debug("VerifySignature - SignatureSignKeyName [{0}]", _signatureConfig.SignatureSignKeyName);
        Logger.Debug("VerifySignature - SignatureLogFile [{0}]", _signatureConfig.SignatureLogFile);
        Logger.Debug("VerifySignature - JrePath [{0}]", _directoryConfig.JrePath);

        string commandExe = $"{_directoryConfig.JrePath}\\bin\\java.exe";

        CheckAllFilesExist(
            xmlFilePath,
            _signatureConfig.SignatureKeyStore,
            _signatureConfig.SignatureKeyStorePassword,
            _signatureConfig.SignatureVerifyXmlSignatureTool,
            commandExe
        );

        string argumentTemplate = "-Ddirect-trust.signingAlias={0} -Ddirect-trust.keystore.location={1} -Ddirect-trust.password.location={2} -Dlogging.file.name={3} -jar {4} {5} VERIFY {6}";

        string[] argumentValues =
        [
            _signatureConfig.SignatureSignKeyName,
            _signatureConfig.SignatureKeyStore,
            _signatureConfig.SignatureKeyStorePassword,
            _signatureConfig.SignatureLogFile,
            _signatureConfig.SignatureVerifyXmlSignatureTool,
            disFileType,
            xmlFilePath
        ];

        var toolOutput = new SwissPostJavaSignatureToolResult()
        {
            SignatureVerified = false,
        };

        var result = _processManager.Run(
            (_, dataReceived) =>
            {
                if (string.IsNullOrEmpty(dataReceived.Data))
                {
                    return;
                }

                Logger.Debug("VerifySignature - o.Data [{0}]", dataReceived.Data);

                try
                {
                    var jsonSerializerOptions = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    toolOutput = JsonSerializer.Deserialize<SwissPostJavaSignatureToolResult>(dataReceived.Data, jsonSerializerOptions);
                    Logger.Debug("VerifySignature - toolOutput [{0}]", toolOutput);
                }
                catch (Exception exception)
                {
                    Logger.Debug("VerifySignature DeserializeException [{0}]", exception.ToString());
                }
            },
            (_, dataReceived) =>
            {
                if (string.IsNullOrEmpty(dataReceived.Data))
                {
                    return;
                }

                Logger.Error(
                    Error.SignatureVerifierCommandVerifySignature,
                    "Error [{0}]",
                    dataReceived.Data
                );
            },
            commandExe,
            argumentTemplate,
            argumentValues
        );

        return result.ProcessRunResultState == ProcessRunResultState.Finished
            && result.ExitCode == 0
            && toolOutput.SignatureVerified;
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
                    Error.SignatureVerifierFileNotExists,
                    "Path : [{0}]",
                    path
                );
            }
        }

        Ensure.IsTrue(allFilesExist, Error.SignatureVerifierFileNotExists);
    }
}
