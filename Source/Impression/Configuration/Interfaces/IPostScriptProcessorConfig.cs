// (c) Copyright 2025 Swiss Post Ltd.

namespace Impression.Configuration.Interfaces;

public interface IPostScriptProcessorConfig
{
    string PrimaryNumberingRegex { get; }
    int NumberingReset { get; }
    string SecondaryNumberingRegex { get; }
    string ContinuedBackPageRegex { get; }
    string ContinuedBackPageRemoveRegex { get; }
    int ContinuedBackPageRemoveNegativeOffset { get; }
    int ContinuedBackPageRemovePositiveOffset { get; }
}
