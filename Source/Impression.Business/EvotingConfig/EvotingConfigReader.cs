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

    public EvotingConfigFile<T> Read(string filename)
    {
        Logger.Debug("Read [Filename: {0}]", filename);
        var filestream = new FileStream(filename, FileMode.Open, FileAccess.Read, FileShare.Read);
        using (filestream)
        {
            return Read(filestream, filename);
        }
    }

    public EvotingConfigFile<T> Read(byte[] content)
    {
        Logger.Debug("Read [content: {0}]", content.Length);
        using var mem = new MemoryStream(content);
        return Read(mem, "InMemoryEvotingConfig.xml");
    }

    private EvotingConfigFile<T> Read(Stream stream, string streamname)
    {
        Logger.Debug("Read [stream : {0}]", stream.GetType().ToString());
        Logger.Debug("Read [streamname : {0}]", streamname);

        using var file = new StreamReader(stream, _encoding);
        var reader = new XmlSerializer(typeof(T));
        var configuration = (T)reader.Deserialize(file);

        var result = new EvotingConfigFile<T>
        {
            configuration = configuration,
            FileName = Path.GetFileName(streamname),
        };

        return result;
    }

    public void Write(T gravtiy, string filename)
    {
        Logger.Debug("Write [Filename: {0}]", filename);

        using var stream = new FileStream(filename, FileMode.Create, FileAccess.Write, FileShare.None);
        using var writer = new XmlTextWriter(stream, _encoding);
        var reader = new XmlSerializer(typeof(T));
        reader.Serialize(writer, gravtiy);
    }
}
