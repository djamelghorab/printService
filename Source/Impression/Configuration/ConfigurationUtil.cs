// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Exceptions;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Configuration;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace Impression.Configuration;

public class ConfigurationUtil
{
    private readonly ConcurrentDictionary<string, Regex> _regexCache = [];

    public static readonly string ConfigFileName = "VotingCardPrintService.config";
    public static readonly string BaseCantonConfigurationKeyName = "VCPS.Application.BaseCantonConfiguration";

    public static readonly string BinDirDefault = @"{BinDir}";
    public static readonly string BaseDirDefault = @"{BinDir}";
    public static readonly string ContestDirDefault = @"{BaseDir}\Work";
    public static readonly string ThirdPartyDirDefault = @"{BaseDir}\3rdparty";
    public static readonly string XslDirDefault = @"{BaseDir}\Layout";
    public static readonly string XslWidgetDirDefault = @"{BaseDir}\Layout";
    public static readonly string ImageDirDefault = @"{BaseDir}\Images";
    public static readonly string OutputDirDefault = @"{ContestDir}\Output";
    public static readonly string TempDirDefault = @"{OutputDir}\Temp";

    public ImmutableDictionary<string, string> BaseConfiguration { get; private set; } = ImmutableDictionary.Create<string, string>();
    public ImmutableDictionary<string, string> ConfigurationOverride { get; private set; } = ImmutableDictionary.Create<string, string>();

    public ConfigurationUtil(Dictionary<string, string> configurationOverride)
    {
        if (configurationOverride != null)
        {
            ConfigurationOverride = configurationOverride.ToImmutableDictionary();
        }

        BaseConfiguration = LoadBaseConfiguration(configurationOverride).ToImmutableDictionary();
    }

    internal ConfigurationUtil(
        Dictionary<string, string> baseConfiguration,
        Dictionary<string, string> configurationOverride
        )
    {
        if (baseConfiguration != null)
        {
            BaseConfiguration = baseConfiguration.ToImmutableDictionary();
        }

        if (configurationOverride != null)
        {
            ConfigurationOverride = configurationOverride.ToImmutableDictionary();
        }
    }

    public static string GetVotingCardPrintServiceConfigFilePath()
    {
        string exeDirectory = Path.GetDirectoryName(AppContext.BaseDirectory);
        return Path.Combine(exeDirectory, ConfigFileName);
    }

    public static Dictionary<string, string> GetDictionaryFromConfigurationFile(string configurationFilePath)
    {
        if (!File.Exists(configurationFilePath))
        {
            throw new InvalidProgramException($"Configuration file not found [Expected location: {configurationFilePath}]");
        }

        var exeConfigurationFileMap = new ExeConfigurationFileMap
        {
            ExeConfigFilename = configurationFilePath
        };

        var configuration = ConfigurationManager.OpenMappedExeConfiguration(exeConfigurationFileMap, ConfigurationUserLevel.None);

        var result = new Dictionary<string, string>();

        foreach (string key in configuration.AppSettings.Settings.AllKeys)
        {
            if (configuration.AppSettings.Settings[key] != null
                && configuration.AppSettings.Settings[key].Value != null)
            {
                result[key] = configuration.AppSettings.Settings[key].Value;
            }
        }

        return result;
    }

    public Regex RegexOrDefault(string key, string defaultValue, RegexOptions options = RegexOptions.Compiled)
    {
        return _regexCache.GetOrAdd(
            key,
            (k) =>
            {
                if (!TryGetBaseOrOverridenValue(k, out string value))
                {
                    value = defaultValue;
                }

                return new Regex(value, options, TimeSpan.FromSeconds(1));
            });
    }

    public string StringOrDefault(string key, string defaultValue)
    {
        if (!TryGetBaseOrOverridenValue(key, out string value))
        {
            return defaultValue;
        }

        return value;
    }

    public string StringOrDefaultInvalidThrow(string key, string defaultValue, string pattern)
    {
        if (!TryGetBaseOrOverridenValue(key, out string value))
        {
            return defaultValue;
        }

        if (!Regex.IsMatch(value, pattern, RegexOptions.None, TimeSpan.FromSeconds(1)))
        {
            throw new InvalidConfigurationException(key);
        }

        return value;
    }

    public string StringOrThrow(string key)
    {
        if (!TryGetBaseOrOverridenValue(key, out string value))
        {
            throw new InvalidConfigurationException(key);
        }

        return value;
    }

    public int IntOrDefault(string key, int defaultValue)
    {
        return ParseInt(key, out int result) ? result : defaultValue;
    }

    public int IntOrThrow(string key)
    {
        return ParseInt(key, out int result) ? result : throw new InvalidConfigurationException(key);
    }

    private bool ParseInt(string key, out int result)
    {
        result = default;

        if (!TryGetBaseOrOverridenValue(key, out string setting))
        {
            return false;
        }

        return int.TryParse(setting, out result);
    }

    public double DoubleOrDefault(string key, double defaultValue)
    {
        return ParseDouble(key, out double result) ? result : defaultValue;
    }

    public double DoubleOrThrow(string key)
    {
        return ParseDouble(key, out double result) ? result : throw new InvalidConfigurationException(key);
    }

    private bool ParseDouble(string key, out double result)
    {
        result = default;

        if (!TryGetBaseOrOverridenValue(key, out string setting))
        {
            return false;
        }

        return double.TryParse(setting, out result);
    }

    public bool BoolOrDefault(string key, bool defaultValue)
    {
        return ParseBool(key, out bool result) ? result : defaultValue;
    }

    public bool BoolOrThrow(string key)
    {
        return ParseBool(key, out bool result) ? result : throw new InvalidConfigurationException(key);
    }

    private bool ParseBool(string key, out bool result)
    {
        result = default;

        if (!TryGetBaseOrOverridenValue(key, out string setting))
        {
            return false;
        }

        return bool.TryParse(setting, out result);
    }

    public T EnumOrDefault<T>(string key, T defaultValue) where T : struct, IComparable
    {
        return ParseEnum<T>(key, out var result) ? result : defaultValue;
    }

    public T EnumOrThrow<T>(string key) where T : struct, IComparable
    {
        return ParseEnum<T>(key, out var result) ? result : throw new InvalidConfigurationException(key);
    }

    private bool ParseEnum<T>(string key, out T result) where T : struct, IComparable
    {
        result = default;

        if (!TryGetBaseOrOverridenValue(key, out string value))
        {
            return false;
        }

        return Enum.TryParse(value, out result);
    }

    public Encoding EncodingOrDefault(string key, Encoding defaultValue)
    {
        if (!TryGetBaseOrOverridenValue(key, out string value))
        {
            return defaultValue;
        }

        try
        {
            return Encoding.GetEncoding(value);
        }
        catch
        {
            return defaultValue;
        }
    }

    public Encoding EncodingOrThrow(string key)
    {
        return EncodingOrDefault(key, null) ?? throw new InvalidConfigurationException(key);
    }

    public string DirOrThrow(string key)
    {
        return DirOrDefault(key, null) ?? throw new InvalidConfigurationException(key);
    }

    public string DirOrDefault(string key, string defaultValue)
    {
        string result = StringOrDefault(key, defaultValue);

        if (result == null)
        {
            return null;
        }

        string binDir = BinDir();
        string baseDir = StringOrDefault("VCPS.Directory.BaseDir", BaseDirDefault);
        string contestDir = StringOrDefault("VCPS.Directory.ContestDir", ContestDirDefault);
        string thirdpartyDir = StringOrDefault("VCPS.Directory.ThirdPartyDir", ThirdPartyDirDefault);
        string xslDir = StringOrDefault("VCPS.Directory.XslDir", XslDirDefault);
        string xslWidgetDir = StringOrDefault("VCPS.Directory.XslWidgetDir", XslWidgetDirDefault);
        string imageDir = StringOrDefault("VCPS.Directory.ImageDir", ImageDirDefault);
        string outputDir = StringOrDefault("VCPS.Directory.OutputDir", OutputDirDefault);
        string tempDir = StringOrDefault("VCPS.Directory.TempDir", TempDirDefault);

        int maxIterations = 10;
        do
        {
            maxIterations--;
            result = result.Replace("{BaseDir}", baseDir)
                         .Replace("{ContestDir}", contestDir)
                         .Replace("{3rdpartyDir}", thirdpartyDir)
                         .Replace("{XslDir}", xslDir)
                         .Replace("{XslWidgetDir}", xslWidgetDir)
                         .Replace("{ImageDir}", imageDir)
                         .Replace("{OutputDir}", outputDir)
                         .Replace("{TempDir}", tempDir)
                         .Replace("{BinDir}", binDir);
        }
        while (maxIterations > 0 && result.Contains('{'));

        return result;
    }

    internal Dictionary<string, string> LoadBaseConfiguration(Dictionary<string, string> configurationOverride)
    {
        if (configurationOverride == null)
        {
            return [];
        }

        string baseConfiguration = DirOrDefault(BaseCantonConfigurationKeyName, null);

        if (baseConfiguration == null)
        {
            return [];
        }

        return GetDictionaryFromConfigurationFile(baseConfiguration);
    }

    internal string BinDir()
    {
        if (TryGetBaseOrOverridenValue("VCPS.Directory.BinDir", out string binDirOverride))
        {
            return binDirOverride;
        }

        string exeDirectory = AppContext.BaseDirectory;
        string localPath = new Uri(exeDirectory).LocalPath;
        return Path.GetDirectoryName(localPath);
    }

    internal bool TryGetBaseOrOverridenValue(string key, out string value)
    {
        if (ConfigurationOverride.TryGetValue(key, out string overridenValue))
        {
            value = overridenValue;
            return true;
        }

        if (BaseConfiguration.TryGetValue(key, out string baseValue))
        {
            value = baseValue;
            return true;
        }

        value = null;
        return false;
    }
}
