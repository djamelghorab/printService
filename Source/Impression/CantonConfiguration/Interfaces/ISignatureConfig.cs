namespace Impression.CantonConfiguration.Interfaces;

public interface ISignatureConfig
{
    string SignatureKeyStore { get; }
    string SignatureKeyStorePassword { get; }
    string SignatureVerifyXmlSignatureTool { get; }
    string SignatureSignKeyName { get; }
    string SignatureLogFile { get; }
}
