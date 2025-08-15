// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Enums;
using Impression.Utils;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace Impression.Configuration;

public class ConfigurationEditor
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(ConfigurationEditor));

    private readonly string _configPath;

    public ConfigurationEditor()
    {
        _configPath = ConfigurationUtil.GetVotingCardPrintServiceConfigFilePath();
    }

    public bool SetBaseCantonConfiguration(LayoutType layoutType)
    {
        string xmlInput = File.ReadAllText(_configPath, Encoding.UTF8);

        if (!TrySetBaseCantonConfiguration(layoutType, xmlInput, out string xmlOutput))
        {
            return false;
        }

        File.WriteAllText(_configPath, xmlOutput, Encoding.UTF8);
        return true;
    }

    public bool TrySetBaseCantonConfiguration(LayoutType layoutType, string xmlInput, out string xmlOutput)
    {
        xmlOutput = null;

        string typeSuffix = layoutType switch
        {
            LayoutType.SwissResident => "SwissResident",
            LayoutType.SwissAbroad => "SwissAbroad",
            _ => null
        };

        if (typeSuffix == null)
        {
            return false;
        }

        var document = XDocument.Parse(xmlInput, LoadOptions.PreserveWhitespace);

        var setting = document
            .Descendants("add")
            .FirstOrDefault(e => (string)e.Attribute("key") == ConfigurationUtil.BaseCantonConfigurationKeyName);

        if (setting == null)
        {
            Logger.Error(Error.ConfigurationEditor_SetBaseCantonConfiguration, "{0} key is not found in config file.", ConfigurationUtil.BaseCantonConfigurationKeyName);
            return false;
        }

        string currentValue = setting.Attribute("value")?.Value;
        if (string.IsNullOrWhiteSpace(currentValue))
        {
            Logger.Error(Error.ConfigurationEditor_SetBaseCantonConfiguration, "{0} key found but value is empty.", ConfigurationUtil.BaseCantonConfigurationKeyName);
            return false;
        }

        string fileName = Path.GetFileName(currentValue);
        string directory = Path.GetDirectoryName(currentValue);

        if (fileName == null || directory == null)
        {
            Logger.Error(Error.ConfigurationEditor_SetBaseCantonConfiguration, "Failed to parse current BaseCantonConfiguration path.");
            return false;
        }

        string updatedFileName = fileName;
        if (fileName.Contains("SwissResident"))
        {
            updatedFileName = fileName.Replace("SwissResident", typeSuffix);
        }
        else if (fileName.Contains("SwissAbroad"))
        {
            updatedFileName = fileName.Replace("SwissAbroad", typeSuffix);
        }

        string updatedFullPath = Path.Combine(directory, updatedFileName);

        setting.SetAttributeValue("value", updatedFullPath);

        var settings = new XmlWriterSettings
        {
            Indent = true,
            IndentChars = "  ",
            NewLineOnAttributes = false,
            OmitXmlDeclaration = false
        };

        using var stringWriter = new Utf8StringWriter();
        using var xmlWriter = XmlWriter.Create(stringWriter, settings);
        document.Save(xmlWriter);
        xmlWriter.Flush();

        xmlOutput = stringWriter.ToString();
        return true;
    }
}
