namespace Impression.Business.Configuration.Interfaces;

public interface ISupervisorConfig
{
    bool SignatureEnabled { get; }
    bool EncryptionPsExecution { get; }
    bool EncryptionPdfExecution { get; }
}