namespace Impression.Business.Configuration.Interfaces;

public interface ISignatureConfig
{
    string JrePath { get; }
    string SignatureKeyStore { get; }
    string SignatureKeyStorePassword { get; }
    string SignatureVerifyXmlSignatureTool { get; }
    string SignatureSignKeyName { get; }
}
