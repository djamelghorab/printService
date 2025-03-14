// (c) Copyright 2025 Swiss Post Ltd.

namespace Impression.CantonConfiguration.Interfaces;

public interface ISupervisorConfig
{
    bool SignatureEnabled { get; }
    bool EncryptionPsExecution { get; }
    bool EncryptionPdfExecution { get; }
}