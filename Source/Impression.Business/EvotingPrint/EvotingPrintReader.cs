// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Enums;
using Impression.Generated.EvotingPrint.V13;
using System.IO;
using System.Xml.Serialization;

namespace Impression.Business.EvotingPrint;

public class EvotingPrintReader
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(EvotingPrintReader));

    public votingCardList Read(string fileName)
    {
        Logger.Debug("Read [fileName: {0}]", fileName);

        if (fileName == null || !File.Exists(fileName))
        {
            Logger.Error(Error.EvotingPrintReaderFileNotFound, "Read [FileName: {0}]", fileName);
            return null;
        }

        var fileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.Read);

        using (fileStream)
        {
            return Read(fileStream, fileName);
        }
    }

    public votingCardList Read(byte[] content)
    {
        Logger.Debug("Read [byte[]: {0}]", content.Length);

        using var memoryStream = new MemoryStream(content);
        return Read(memoryStream, "InMemory.xml");
    }

    public votingCardList Read(Stream stream, string streamName)
    {
        Logger.Debug("Read [stream : {0}]", stream.GetType().ToString());
        Logger.Debug("Read [streamName : {0}]", streamName);

        using var streamReader = new StreamReader(stream);
        var xmlSerializer = new XmlSerializer(typeof(votingCardList));
        return (votingCardList)xmlSerializer.Deserialize(streamReader);
    }
}