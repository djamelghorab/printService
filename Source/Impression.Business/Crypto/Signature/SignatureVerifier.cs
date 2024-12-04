using Impression.Business.Utils.Process;
using Impression.CantonConfiguration;
using Impression.CantonConfiguration.Interfaces;
using Impression.Contract;
using Impression.Enums;
using System;
using System.IO;
using System.Text.Json;

namespace Impression.Business.Crypto.Signature;

/// <summary>
/// Classe basé sur l'outil de La Poste JAVA de vérification des signatures.
/// Validation de la XSD selon les derniers standards DIS.
/// Vérification de la signature du fichier XML (tag signature).
/// </summary>
public class SignatureVerifier
{
    private static readonly string EvotingConfig = "CONFIG";
    private static readonly string EvotingPrint = "PRINT";

    private readonly ISignatureConfig _signatureConfig;
    private readonly IDirectoryConfig _directoryConfig;
    private readonly ProcessManager _processManager;

    public SignatureVerifier(
        IConfiguration config,
        ProcessManager processManager
        )
    {
        _signatureConfig = config;
        _directoryConfig = config;
        _processManager = processManager;
    }

    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(SignatureVerifier));

    public bool ValidateConfiguration(
        string xmlFilePath
        )
    {
        return VerifySignature(
            xmlFilePath,
            EvotingConfig,
            _signatureConfig.SignatureKeyStore,
            _signatureConfig.SignatureKeyStorePassword,
            _signatureConfig.SignatureVerifyXmlSignatureTool,
            _signatureConfig.SignatureSignKeyName,
            _directoryConfig.JrePath
        );
    }

    public bool ValidateEvotingPrint(
        string xmlFilePath
        )
    {
        return VerifySignature(
            xmlFilePath,
            EvotingPrint,
            _signatureConfig.SignatureKeyStore,
            _signatureConfig.SignatureKeyStorePassword,
            _signatureConfig.SignatureVerifyXmlSignatureTool,
            _signatureConfig.SignatureSignKeyName,
            _directoryConfig.JrePath
        );
    }

    private bool VerifySignature(
        string xmlFilePath,
        string disFileType,
        string keyStorePath,
        string keyStorePasswordPath,
        string xmlSignatureTool,
        string keyName,
        string jrePath
        )
    {
        Logger.Debug("VerifySignature - xmlFilePath [{0}]", xmlFilePath);
        Logger.Debug("VerifySignature - disFileType [{0}]", disFileType);
        Logger.Debug("VerifySignature - keyStorePath [{0}]", keyStorePath);
        Logger.Debug("VerifySignature - keyStorePasswordPath [{0}]", keyStorePasswordPath);
        Logger.Debug("VerifySignature - xmlSignatureTool [{0}]", xmlSignatureTool);
        Logger.Debug("VerifySignature - keyName [{0}]", keyName);
        Logger.Debug("VerifySignature - jrePath [{0}]", jrePath);

        string commandExe = $"{jrePath}\\bin\\java.exe";

        CheckAllFilesExist(
            xmlFilePath,
            _signatureConfig.SignatureKeyStore,
            _signatureConfig.SignatureKeyStorePassword,
            _signatureConfig.SignatureVerifyXmlSignatureTool,
            commandExe
        );

        string argumentTemplate = "-Ddirect.trust.signingAlias={0} -Ddirect.trust.keystore.location={1} -Ddirect.trust.keystore.password.location={2} -jar {3} {4} VERIFY {5}";

        string[] argumentValues =
        [
            keyName.ToUpperInvariant(),
            keyStorePath,
            keyStorePasswordPath,
            xmlSignatureTool,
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
