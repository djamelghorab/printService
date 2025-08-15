// (c) Copyright 2025 Swiss Post Ltd.

namespace Impression.Configuration.Interfaces;

public interface ISupervisorConfig
{
    bool SignatureEnabled { get; }
    bool EncryptionPdfExecution { get; }
}