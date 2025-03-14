// (c) Copyright 2025 Swiss Post Ltd.

using System;
using System.Collections.Concurrent;
using System.Collections.Specialized;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace Impression.CantonConfiguration;

public class ConfigurationUtil
{
    private const string BASE_DIR_DEFAULT = @"{BinDir}";
    private const string CONTEST_DIR_DEFAULT = @"{BaseDir}";
    private const string THIRD_PARTY_DIR_DEFAULT = @"{BaseDir}\3rdparty";
    private const string XSL_DIR_DEFAULT = @"{BaseDir}\XslLayout";
    private const string XSL_WIDGET_DIR_DEFAULT = @"{BaseDir}\XslWidget";
    private const string IMAGE_DIR_DEFAULT = @"{BaseDir}\Image";
    private const string OUTPUT_DIR_DEFAULT = @"{ContestDir}\Output";
    private const string TEMP_DIR_DEFAULT = @"{OutputDir}\Temp";

    private readonly NameValueCollection _nameValueCollection;

    public ConfigurationUtil(NameValueCollection nameValueCollection)
    {
        _nameValueCollection = nameValueCollection;
    }

    private readonly ConcurrentDictionary<string, Regex> _cache = new();
    public Regex RegexOrDefault(string key, string defaultv, RegexOptions options = RegexOptions.Compiled)
    {
        var result = _cache.GetOrAdd(key,
            (k) =>
            {
                string regex = StringOrDefault(k, defaultv);
                var r = new Regex(regex, options, TimeSpan.FromSeconds(1));
                return r;
            });

        return result;
    }

    public string StringOrDefault(string key, string defaultv)
    {
        string setting = _nameValueCollection[key];
        return setting ?? defaultv;
    }

    public bool BoolOrDefault(string key, bool defaultv)
    {
        string setting = _nameValueCollection[key];
        if (setting == null)
        {
            return defaultv;
        }

        bool parsed = bool.TryParse(setting, out bool result);
        return parsed ? result : defaultv;
    }

    public bool TryEnumOrDefault<T>(string key, T defaultv, out T result) where T : struct, IComparable
    {
        string setting = _nameValueCollection[key];
        if (setting == null)
        {
            result = defaultv;
            return false;
        }

        bool parsed = Enum.TryParse<T>(setting, out result);

        if (!parsed)
        {
            result = defaultv;
        }

        return parsed;
    }

    public T EnumOrDefault<T>(string key, T defaultv) where T : struct, IComparable
    {
        TryEnumOrDefault(key, defaultv, out var result);

        return result;
    }

    public string DirOrDefault(string key, string defaultValue)
    {
        string binDir = BinDir();
        string baseDir = StringOrDefault("VCPS.Directory.BaseDir", BASE_DIR_DEFAULT);
        string contestDir = StringOrDefault("VCPS.Directory.ContestDir", CONTEST_DIR_DEFAULT);
        string thirdpartyDir = StringOrDefault("VCPS.Directory.ThirdPartyDir", THIRD_PARTY_DIR_DEFAULT);
        string xslDir = StringOrDefault("VCPS.Directory.XslDir", XSL_DIR_DEFAULT);
        string xslWidgetDir = StringOrDefault("VCPS.Directory.XslWidgetDir", XSL_WIDGET_DIR_DEFAULT);
        string imageDir = StringOrDefault("VCPS.Directory.ImageDir", IMAGE_DIR_DEFAULT);
        string outputDir = StringOrDefault("VCPS.Directory.OutputDir", OUTPUT_DIR_DEFAULT);
        string tempDir = StringOrDefault("VCPS.Directory.TempDir", TEMP_DIR_DEFAULT);

        string value = StringOrDefault(key, defaultValue);
        int maxIterations = 10;
        do
        {
            maxIterations--;
            value = value.Replace("{BaseDir}", baseDir)
                         .Replace("{ContestDir}", contestDir)
                         .Replace("{3rdpartyDir}", thirdpartyDir)
                         .Replace("{XslDir}", xslDir)
                         .Replace("{XslWidgetDir}", xslWidgetDir)
                         .Replace("{ImageDir}", imageDir)
                         .Replace("{OutputDir}", outputDir)
                         .Replace("{TempDir}", tempDir)
                         .Replace("{BinDir}", binDir);
        }
        while (maxIterations > 0 && value.Contains('{'));

        return value;
    }

    public string BinDir()
    {
        string exeDirectory = AppContext.BaseDirectory;
        string localPath = new Uri(exeDirectory).LocalPath;
        string binDir = Path.GetDirectoryName(localPath);
        return binDir;
    }

    public int IntOrDefault(string key, int defaultv)
    {
        string value = StringOrDefault(key, string.Empty);
        bool parsed = int.TryParse(value, out int result);
        return parsed ? result : defaultv;
    }

    public double DoubleOrDefault(string key, double defaultv)
    {
        string value = StringOrDefault(key, string.Empty);

        return double.TryParse(value, out double result) ? result : defaultv;
    }

    public Encoding EncodingOrDefault(string key, Encoding defaultv)
    {
        string value = StringOrDefault(key, string.Empty);
        if (string.IsNullOrEmpty(value))
        {
            return defaultv;
        }
        try
        {
            var result = Encoding.GetEncoding(value);
            return result;
        }
        catch
        {
            // default value already set
        }
        return defaultv;
    }
}
