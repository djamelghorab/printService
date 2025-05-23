// (c) Copyright 2025 Swiss Post Ltd.

using System.Text;

namespace Impression.Configuration.Interfaces;

public interface IVotingCardXmlWriterConfig
{
    int XslFoPageNumberStartAt { get; }
    Encoding CardXmlEncoding { get; }
    bool CardXmlIndent { get; }
    bool CardXmlAsync { get; }
}