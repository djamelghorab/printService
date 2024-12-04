namespace Impression.Business.Configuration.Interfaces;

public interface IFopRendererConfig
{
    string FopPath { get; }
    string FopXconf { get; }
    string FopOpts { get; }
    string FopPdfReader { get; }
}
