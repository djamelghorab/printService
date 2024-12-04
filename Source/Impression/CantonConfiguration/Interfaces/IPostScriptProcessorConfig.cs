namespace Impression.CantonConfiguration.Interfaces;

public interface IPostScriptProcessorConfig
{
    string PrimaryNumberingRegex { get; }
    string SecondaryNumberingRegex { get; }
    int NumberingReset { get; }
}
