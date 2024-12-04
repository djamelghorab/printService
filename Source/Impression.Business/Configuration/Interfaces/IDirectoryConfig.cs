namespace Impression.Business.Configuration.Interfaces;

public interface IDirectoryConfig
{
    string BaseDir { get; }
    string ThirdPartyDir { get; }
    string XslDir { get; }
    string ScrutinDir { get; }
    string OutputDir { get; }
    string AxxOutputDir { get; }
    string PdfOutputDir { get; }
    string PsOutputDir { get; }
    string TempDir { get; }
    string XslFoTempDir { get; }
    string CarteXmlTempDir { get; }
    string XslXmlTempDir { get; }
    string PrePsTempDir { get; }
    string ZipTempDir { get; }
}