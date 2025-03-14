// (c) Copyright 2025 Swiss Post Ltd.

using System.IO;
using System.Xml.Serialization;

namespace Impression.Business.IndexRecord;

public class IndexRecordFileReader
{
    public Generated.IndexRecordXml.IndexRecord Read(Stream stream)
    {
        var reader = new XmlSerializer(typeof(Generated.IndexRecordXml.IndexRecord));
        return (Generated.IndexRecordXml.IndexRecord)reader.Deserialize(stream);
    }
}
