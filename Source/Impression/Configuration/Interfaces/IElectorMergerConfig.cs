// (c) Copyright 2025 Swiss Post Ltd.

namespace Impression.Configuration.Interfaces;

public interface IElectorMergerConfig
{
    string TextReturnAddress { get; }
    string TextFooterDe { get; }
    string TextFooterFr { get; }
    string TextFooterIt { get; }
    string TextFooterRm { get; }
}
