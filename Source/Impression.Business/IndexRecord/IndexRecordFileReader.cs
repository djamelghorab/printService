using System.IO;
using System.Xml.Serialization;

namespace Impression.Business.IndexRecord;

public class IndexRecordFileReader
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(IndexRecordFileReader));

    public Generated.IndexRecordXml.IndexRecord Read(Stream stream)
    {
        Logger.Debug("Read");

        var reader = new XmlSerializer(typeof(Generated.IndexRecordXml.IndexRecord));
        var result = (Generated.IndexRecordXml.IndexRecord)reader.Deserialize(stream);

        return result;
    }
}
