namespace Impression.Business.Configuration.Interfaces;

public interface IGsConfig
{
    bool GsGeneratePdf { get; }
    string GsPath { get; }
    string GsArgs { get; }
}
