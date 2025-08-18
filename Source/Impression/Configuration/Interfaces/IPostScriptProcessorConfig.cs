// (c) Copyright 2025 Swiss Post Ltd.

namespace Impression.Configuration.Interfaces;

public interface IPostScriptProcessorConfig
{
    bool PageNumberingEnabled { get; }
    string PageNumberingRegex { get; }
    bool ContinuedBackPageEnabled { get; }
    string ContinuedOnBackPageRegex { get; }
    string ContinuedOnNextPageRegex { get; }
    string FirstPageRegex { get; }
    string BlankPageRegex { get; }
    int ContinuedBackPageRemoveNegativeOffset { get; }
    int ContinuedBackPageRemovePositiveOffset { get; }
}
