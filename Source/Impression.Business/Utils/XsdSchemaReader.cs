using Impression.Enums;
using System.Xml.Schema;

namespace Impression.Business.Utils;

public class XsdSchemaReader
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(XsdSchemaReader));

    public XmlSchema Read(string embeddedResourceName)
    {
        XmlSchema schema;

        using (var xsdBallot = System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream(embeddedResourceName))
        {
            schema = XmlSchema.Read(xsdBallot, (_, _) =>
            {
                Logger.Error(ErrorEnum.XsdSchemaReaderCtorInvalidXsd);
            });
        }
        return schema;
    }
}
