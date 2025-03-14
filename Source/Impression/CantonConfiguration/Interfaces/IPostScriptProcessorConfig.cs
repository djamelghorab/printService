namespace Impression.CantonConfiguration.Interfaces;

public interface IPostScriptProcessorConfig
{
    string PrimaryNumberingRegex { get; }
    string SecondaryNumberingRegex { get; }
    int NumberingReset { get; }
    string ContinuedBackPageRegex { get; }
    string ContinuedBackPageRemoveRegex { get; }
    int ContinuedBackPageRemoveNegativeOffset { get; }
    int ContinuedBackPageRemovePositiveOffset { get; }
}
