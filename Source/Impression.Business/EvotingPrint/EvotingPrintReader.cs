using Impression.Enums;
using Impression.Generated.EvotingPrint.V13;
using System.IO;
using System.Xml.Serialization;

namespace Impression.Business.EvotingPrint;

public class EvotingPrintReader
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(EvotingPrintReader));

    public votingCardList Read(string filename)
    {
        Logger.Debug("Read [Filename: {0}]", filename);

        if (filename == null || !File.Exists(filename))
        {
            Logger.Error(ErrorEnum.EvotingPrintReaderFileNotFound, "Read [Filename: {0}]", filename);
            return null;
        }

        var fileStream = new FileStream(filename, FileMode.Open, FileAccess.Read, FileShare.Read);

        using (fileStream)
        {
            return Read(fileStream, filename);
        }
    }

    public votingCardList Read(byte[] content)
    {
        Logger.Debug("Read [byte[]: {0}]", content.Length);

        using var mem = new MemoryStream(content);
        return Read(mem, "InMemory.xml");
    }

    public votingCardList Read(Stream stream, string streamName)
    {
        Logger.Debug("Read [stream : {0}]", stream.GetType().ToString());
        Logger.Debug("Read [streamName : {0}]", streamName);

        using var file = new StreamReader(stream);
        var reader = new XmlSerializer(typeof(votingCardList));
        return (votingCardList)reader.Deserialize(file);
    }
}