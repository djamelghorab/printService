// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.EvotingConfig.Register;
using Impression.Configuration.Interfaces;
using Impression.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;

namespace Impression.Business.EvotingConfig;

public class EvotingConfigFileFilter
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(EvotingConfigFileFilter));

    private readonly IApplicationConfig _applicationConfig;

    public EvotingConfigFileFilter(IApplicationConfig applicationConfig)
    {
        _applicationConfig = applicationConfig;
    }

    public List<string> Filter(List<string> evotingConfigFiles)
    {
        return _applicationConfig.LayoutType switch
        {
            LayoutType.SwissAbroad => FilterByVoterType(evotingConfigFiles, [VoterType.SwissAbroad]),
            LayoutType.SwissResident => FilterByVoterType(evotingConfigFiles, [VoterType.SwissResident, VoterType.Foreigner]),
            _ => evotingConfigFiles,
        };
    }

    private List<string> FilterByVoterType(List<string> evotingConfigFiles, VoterType[] selectedVoterTypes)
    {
        var filtered = new List<string>();

        foreach (string file in evotingConfigFiles)
        {
            var voterTypes = GetVoterTypes(file);

            if (voterTypes.Count == 0)
            {
                Logger.Info("No VoterType found.");
            }

            if (voterTypes.Count > 1)
            {
                Logger.Warning(
                    Warning.EvotingConfigFileFilter_FilterByVoterType,
                    "E-Voting config file [{0}] contains multiple VoterType [{1}]. This behavior is not expected.",
                    file,
                    string.Join(',', voterTypes));
            }

            if (voterTypes.All(x => selectedVoterTypes.Contains(x)))
            {
                filtered.Add(file);
            }
        }

        return filtered;
    }

    public static List<VoterType> GetVoterTypes(string filePath)
    {
        var xDocument = XDocument.Load(filePath);

        var defaultNamespace = xDocument.Root?.Name?.Namespace;

        if (defaultNamespace == null || string.IsNullOrEmpty(defaultNamespace.NamespaceName))
        {
            return [];
        }

        var xmlNamespaceManager = new XmlNamespaceManager(new NameTable());
        xmlNamespaceManager.AddNamespace("config", defaultNamespace.NamespaceName);

        var elements = xDocument.XPathSelectElements("//config:register/config:voter/config:voterType", xmlNamespaceManager);

        return elements
            .Select(e => e.Value.Trim())
            .Where(v => !string.IsNullOrEmpty(v))
            .Distinct()
            .Select(s => ParseVoterType(s))
            .ToList();
    }

    private static VoterType ParseVoterType(string value)
    {
        if (Enum.TryParse<VoterType>(value, ignoreCase: true, out var result))
        {
            return result;
        }
        else
        {
            return VoterType.Unknown;
        }
    }
}
