// (c) Copyright 2025 Swiss Post Ltd.

namespace Impression.Configuration.Interfaces;

public interface IDirectoryConfig
{
    string BinDir { get; }
    string BaseDir { get; }
    string ThirdPartyDir { get; }
    string ImageDir { get; }
    string XslDir { get; }
    string XslWidgetDir { get; }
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