// (c) Copyright 2025 Swiss Post Ltd.

using System.Text;

namespace Impression.CantonConfiguration.Interfaces;

public interface IXslTransformerConfig
{
    string XsdEmbeddedResourceBallot { get; }
    string XslXml { get; }
    Encoding XslXmlEncoding { get; }
    string XslFo { get; }
    Encoding XslFoEncoding { get; }
}