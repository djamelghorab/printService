// (c) Copyright 2025 Swiss Post Ltd.

namespace Impression.Configuration.Interfaces;

public interface IFopRendererConfig
{
    string FopPath { get; }
    string FopXconf { get; }
    string FopOpts { get; }
    string FopPdfReader { get; }
}
