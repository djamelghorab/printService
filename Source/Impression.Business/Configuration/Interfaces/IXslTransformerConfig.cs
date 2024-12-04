using System.Text;

namespace Impression.Business.Configuration.Interfaces;

public interface IXslTransformerConfig
{
    string XsdEmbeddedResourceBallot { get; }
    string XslXml { get; }
    Encoding XslXmlEncoding { get; }
    string XslFo { get; }
    Encoding XslFoEncoding { get; }
}