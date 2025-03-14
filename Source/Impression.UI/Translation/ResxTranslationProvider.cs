// (c) Copyright 2025 Swiss Post Ltd.

using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Resources;

namespace Impression.UI.Translation;

/// <summary>
/// https://www.wpftutorial.net/LocalizeMarkupExtension.html
/// </summary>
public class ResxTranslationProvider : ITranslationProvider
{
    private const string French = "fr";
    private const string German = "de";

    private readonly Dictionary<string, ResourceManager> _resourceManagerDictionary;

    public IEnumerable<CultureInfo> Languages
    {
        get
        {
            yield return new CultureInfo(French);
            yield return new CultureInfo(German);
        }
    }

    public ResxTranslationProvider(string baseName, Assembly assembly)
    {
        _resourceManagerDictionary = new Dictionary<string, ResourceManager>
        {
            [French] = new ResourceManager(baseName + "_" + French, assembly),
            [German] = new ResourceManager(baseName + "_" + German, assembly)
        };
    }

    public object Translate(string key, CultureInfo cultureInfo)
    {
        return cultureInfo.TwoLetterISOLanguageName switch
        {
            French => _resourceManagerDictionary[French].GetString(key),
            German => _resourceManagerDictionary[German].GetString(key),
            _ => _resourceManagerDictionary[French].GetString(key),
        };
    }
}
