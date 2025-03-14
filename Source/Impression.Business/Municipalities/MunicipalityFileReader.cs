// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Enums;
using Impression.Generated.MunicipalitiesXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml.Serialization;

namespace Impression.Business.Municipalities;

public class MunicipalityFileReader
{
    private static Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(MunicipalityFileReader));

    public Dictionary<string, Municipality> Read(string path)
    {
        using var fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        return Read(fileStream);
    }

    public Dictionary<string, Municipality> ReadString(string xmlData)
    {
        using var memoryStream = new MemoryStream(Encoding.UTF8.GetBytes(xmlData));
        return Read(memoryStream);
    }

    private static Dictionary<string, Municipality> Read(Stream stream)
    {
        Logger.Debug("Read");

        var xmlSerializer = new XmlSerializer(typeof(Generated.MunicipalitiesXml.Municipalities));
        var municipalities = (Generated.MunicipalitiesXml.Municipalities)xmlSerializer.Deserialize(stream);

        municipalities = ReplaceNullValue(municipalities);

        var result = Transform(municipalities);

        return result;
    }

    private static Generated.MunicipalitiesXml.Municipalities ReplaceNullValue(
        Generated.MunicipalitiesXml.Municipalities municipalities)
    {
        foreach (var municipality in municipalities.Municipality)
        {
            municipality.MunicipalityId ??= string.Empty;
        }

        return municipalities;
    }

    private static Dictionary<string, Municipality> Transform(
        Generated.MunicipalitiesXml.Municipalities municipalities)
    {
        var result = new Dictionary<string, Municipality>();

        foreach (var municipality in municipalities.Municipality)
        {
            try
            {
                result.Add(municipality.MunicipalityId, municipality);
            }
            catch (ArgumentException)
            {
                Logger.Error(Error.MunicipalityFileReaderTransformDuplicateKey, "Key [{0}]", municipality.MunicipalityId);
            }
        }

        return result;
    }
}
