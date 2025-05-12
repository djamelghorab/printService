// (c) Copyright 2025 Swiss Post Ltd.

namespace Impression.Configuration.Interfaces;

public interface IGsConfig
{
    bool GsGeneratePdf { get; }
    string GsPath { get; }
    string GsArgs { get; }
}
