// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Enums;
using System.Xml.Schema;

namespace Impression.Business.Utils;

public class XsdSchemaReader
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(XsdSchemaReader));

    public XmlSchema Read(string embeddedResourceName)
    {
        XmlSchema xmlSchema;

        using (var xsdBallot = System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream(embeddedResourceName))
        {
            xmlSchema = XmlSchema.Read(xsdBallot, (_, _) =>
            {
                Logger.Error(Error.XsdSchemaReaderCtorInvalidXsd);
            });
        }

        return xmlSchema;
    }
}
