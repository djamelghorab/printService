namespace Impression.CantonConfiguration.Interfaces;

public interface IGsConfig
{
    bool GsGeneratePdf { get; }
    string GsPath { get; }
    string GsArgs { get; }
}
