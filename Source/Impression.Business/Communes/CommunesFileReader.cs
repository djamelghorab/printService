using Impression.Enums;
using Impression.Generated.CommunesXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml.Serialization;

namespace Impression.Business.Communes;

public class CommunesFileReader
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(CommunesFileReader));

    public Dictionary<string, Commune> Read(string path)
    {
        using var filestream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        return Read(filestream);
    }

    public Dictionary<string, Commune> ReadString(string xmldata)
    {
        using var mem = new MemoryStream(Encoding.UTF8.GetBytes(xmldata));
        return Read(mem);
    }

    private Dictionary<string, Commune> Read(Stream stream)
    {
        Logger.Debug("Read");

        var reader = new XmlSerializer(typeof(Generated.CommunesXml.Communes));
        var communes = (Generated.CommunesXml.Communes)reader.Deserialize(stream);

        communes = ReplaceNullValue(communes);

        var result = Transform(communes);

        return result;
    }

    private Generated.CommunesXml.Communes ReplaceNullValue(Generated.CommunesXml.Communes communes)
    {
        foreach (var commune in communes.Commune)
        {
            if (commune.NumeroOFS == null)
            {
                commune.NumeroOFS = string.Empty;
            }
        }

        return communes;
    }

    private Dictionary<string, Commune> Transform(Generated.CommunesXml.Communes communes)
    {
        var result = new Dictionary<string, Commune>();

        foreach (var commune in communes.Commune)
        {
            try
            {
                result.Add(commune.NumeroOFS, commune);
            }
            catch (ArgumentException)
            {
                Logger.Error(ErrorEnum.CommunesFileReaderTransformDuplicateKey, "Key [{0}]", commune.NumeroOFS);
            }
        }

        return result;
    }
}
