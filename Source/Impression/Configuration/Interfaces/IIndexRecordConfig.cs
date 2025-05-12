// (c) Copyright 2025 Swiss Post Ltd.

namespace Impression.Configuration.Interfaces;

public interface IIndexRecordConfig
{
    bool IndexRecordUsed { get; }
    string IndexRecordXml { get; }
}