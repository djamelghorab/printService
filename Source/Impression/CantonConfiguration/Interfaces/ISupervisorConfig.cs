namespace Impression.CantonConfiguration.Interfaces;

public interface ISupervisorConfig
{
    bool SignatureEnabled { get; }
    bool EncryptionPsExecution { get; }
    bool EncryptionPdfExecution { get; }
}