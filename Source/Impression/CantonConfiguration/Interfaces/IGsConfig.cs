// (c) Copyright 2025 Swiss Post Ltd.

namespace Impression.CantonConfiguration.Interfaces;

public interface IGsConfig
{
    bool GsGeneratePdf { get; }
    string GsPath { get; }
    string GsArgs { get; }
}
