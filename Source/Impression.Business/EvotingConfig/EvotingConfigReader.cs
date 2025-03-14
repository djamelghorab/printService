// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.EvotingConfig;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace Impression.Business.EvotingConfig;

public class EvotingConfigReader<T>
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(EvotingConfigReader<T>));

    private readonly Encoding _encoding;

    public EvotingConfigReader(Encoding encoding)
    {
        _encoding = encoding;
    }

    public EvotingConfigFileBo<T> Read(string fileName)
    {
        Logger.Debug("Read [FileName: {0}]", fileName);
        var fileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.Read);
        using (fileStream)
        {
            return Read(fileStream, fileName);
        }
    }

    public EvotingConfigFileBo<T> Read(byte[] content)
    {
        Logger.Debug("Read [content: {0}]", content.Length);
        using var memoryStream = new MemoryStream(content);
        return Read(memoryStream, "InMemoryEvotingConfig.xml");
    }

    private EvotingConfigFileBo<T> Read(Stream stream, string streamName)
    {
        Logger.Debug("Read [stream : {0}]", stream.GetType().ToString());
        Logger.Debug("Read [streamName : {0}]", streamName);

        using var fileReader = new StreamReader(stream, _encoding);
        var xmlSerializer = new XmlSerializer(typeof(T));
        var configuration = (T)xmlSerializer.Deserialize(fileReader);

        var result = new EvotingConfigFileBo<T>
        {
            Configuration = configuration,
            FileName = Path.GetFileName(streamName),
        };

        return result;
    }

    public void Write(T file, string fileName)
    {
        Logger.Debug("Write [FileName: {0}]", fileName);

        using var fileStream = new FileStream(fileName, FileMode.Create, FileAccess.Write, FileShare.None);
        using var xmlTextWriter = new XmlTextWriter(fileStream, _encoding);
        var xmlSerializer = new XmlSerializer(typeof(T));
        xmlSerializer.Serialize(xmlTextWriter, file);
    }
}
