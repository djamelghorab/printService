// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Business.Utils;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace Impression.Business.Render;

public class XslTransformer
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(XslTransformer));

    private readonly XmlResourceResolver _xmlResourceResolver;

    public XslTransformer(XmlResourceResolver xmlResourceResolver)
    {
        _xmlResourceResolver = xmlResourceResolver;
    }

    public void Transform(
        string xml,
        string xsl,
        string fo,
        Encoding encoding)
    {
        Logger.Debug("Transform [Xml      : {0}]", xml);
        Logger.Debug("Transform [Xsl      : {0}]", xsl);
        Logger.Debug("Transform [Fo       : {0}]", fo);
        Logger.Debug("Transform [Encoding : {0}]", encoding);

        var xmlDoc = new XPathDocument(xml);
        var xslDoc = new XslCompiledTransform();

        using var stream = new FileStream(xsl, FileMode.Open, FileAccess.Read, FileShare.Read);
        using var reader = new StreamReader(stream);
        using var xmlReader = XmlReader.Create(reader);
        using var writer = new XmlTextWriter(fo, encoding ?? Encoding.UTF8);

        xslDoc.Load(xmlReader, null, _xmlResourceResolver);
        xslDoc.Transform(xmlDoc, null, writer);
    }
}
