namespace Impression.CantonConfiguration.Interfaces;

public interface IDirectoryConfig
{
    string BaseDir { get; }
    string ThirdPartyDir { get; }
    string ImageDir { get; }
    string XslDir { get; }
    string ContestDir { get; }
    string OutputDir { get; }
    string EncryptedOutputDir { get; }
    string PdfOutputDir { get; }
    string PsOutputDir { get; }
    string TempDir { get; }
    string XslFoTempDir { get; }
    string CardXmlTempDir { get; }
    string XslXmlTempDir { get; }
    string PrePsTempDir { get; }
    string ZipTempDir { get; }
    string JrePath { get; }
}