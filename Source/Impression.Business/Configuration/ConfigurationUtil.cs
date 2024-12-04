using Impression.Enums;
using System;
using System.Collections.Concurrent;
using System.Collections.Specialized;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace Impression.Business.Configuration;

public class ConfigurationUtil
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(ConfigurationUtil));

    private const string BASE_DIR_DEFAULT = @"{BinDir}";
    private const string SCRUTIN_DIR_DEFAULT = @"{BaseDir}";
    private const string THIRD_PARTY_DIR_DEFAULT = @"{BaseDir}\3rdparty";
    private const string XSL_DIR_DEFAULT = @"{BaseDir}\Xsl";
    private const string IMAGE_DIR_DEFAULT = @"{BaseDir}\Image";
    private const string OUTPUT_DIR_DEFAULT = @"{ScrutinDir}\Output";
    private const string TEMP_DIR_DEFAULT = @"{OutputDir}\Temp";

    private readonly NameValueCollection _config;

    public ConfigurationUtil(NameValueCollection config)
    {
        _config = config;
    }

    public IConfiguration GetCantonConfiguration()
    {
        bool succeed = TryEnumOrDefault<CantonEnum>("Impression.Canton", CantonEnum.Poste, out var canton);

        if (!succeed)
        {
            string scanton = StringOrDefault("Impression.Canton", "CantonUnspecified");
            Logger.Error(ErrorEnum.ConfigurationUtilGetCantonConfigurationCantonInvalid,
                "[Impression.Canton: {0}]", scanton);
        }

        var dico = new ConcurrentDictionary<CantonEnum, Func<ConfigurationUtil, IConfiguration>>();
        dico.TryAdd(CantonEnum.BaleVille, util => new ConfigurationBaleVille(util));
        dico.TryAdd(CantonEnum.Poste, util => new ConfigurationPoste(util));
        dico.TryAdd(CantonEnum.Grisons, util => new ConfigurationGrisons(util));
        dico.TryAdd(CantonEnum.Thurgovie, util => new ConfigurationThurgovie(util));

        succeed = dico.TryGetValue(canton, out var dicoResult);

        if (!succeed)
        {
            Logger.Error(ErrorEnum.ConfigurationUtilGetCantonConfigurationCantonNotConfigured,
                "[CantonEnum: {0}]", canton.ToString());

            throw new InvalidProgramException();
        }

        var result = dicoResult(this);

        return result;
    }

    private readonly ConcurrentDictionary<string, Regex> _cache = new();
    internal Regex RegexOrDefault(string key, string defaultv, RegexOptions options = RegexOptions.Compiled)
    {
        var result = _cache.GetOrAdd(key,
            (k) =>
            {
                string regex = StringOrDefault(k, defaultv);
                var r = new Regex(regex, options);
                return r;
            });

        return result;
    }

    internal string StringOrDefault(string key, string defaultv)
    {
        string setting = _config[key];
        return setting ?? defaultv;
    }

    internal bool BoolOrDefault(string key, bool defaultv)
    {
        string setting = _config[key];
        if (setting == null)
        {
            return defaultv;
        }

        bool parsed = bool.TryParse(setting, out bool result);
        return parsed ? result : defaultv;
    }

    internal bool TryEnumOrDefault<T>(string key, T defaultv, out T result) where T : struct, IComparable
    {
        string setting = _config[key];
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

    internal T EnumOrDefault<T>(string key, T defaultv) where T : struct, IComparable
    {
        TryEnumOrDefault(key, defaultv, out var result);

        return result;
    }

    internal string DirOrDefault(string key, string defaultValue)
    {
        string binDir = BinDir();
        string baseDir = StringOrDefault("Impression.BaseDir", BASE_DIR_DEFAULT);
        string scrutinDir = StringOrDefault("Impression.ScrutinDir", SCRUTIN_DIR_DEFAULT);
        string thirdpartyDir = StringOrDefault("Impression.ThirdPartyDir", THIRD_PARTY_DIR_DEFAULT);
        string xslDir = StringOrDefault("Impression.Xsl.Dir", XSL_DIR_DEFAULT);
        string imageDir = StringOrDefault("Impression.Image.Dir", IMAGE_DIR_DEFAULT);
        string outputDir = StringOrDefault("Impression.Output.Dir", OUTPUT_DIR_DEFAULT);
        string tempDir = StringOrDefault("Impression.Temp.Dir", TEMP_DIR_DEFAULT);

        string value = StringOrDefault(key, defaultValue);
        int maxi = 10;
        do
        {
            maxi--;
            value = value.Replace("{BaseDir}", baseDir)
                         .Replace("{ScrutinDir}", scrutinDir)
                         .Replace("{3rdpartyDir}", thirdpartyDir)
                         .Replace("{XslDir}", xslDir)
                         .Replace("{ImageDir}", imageDir)
                         .Replace("{OutputDir}", outputDir)
                         .Replace("{TempDir}", tempDir)
                         .Replace("{BinDir}", binDir);
        }
        while (maxi > 0 && value.Contains('{'));

        return value;
    }

    internal string BinDir()
    {
        string codebase = AppDomain.CurrentDomain.BaseDirectory;
        string localpath = new Uri(codebase).LocalPath;
        string bindir = Path.GetDirectoryName(localpath);

        return bindir;
    }

    internal int IntOrDefault(string key, int defaultv)
    {
        string value = StringOrDefault(key, string.Empty);
        bool parsed = int.TryParse(value, out int result);
        return parsed ? result : defaultv;
    }

    internal double DoubleOrDefault(string key, double defaultv)
    {
        string value = StringOrDefault(key, string.Empty);

        return double.TryParse(value, out double result) ? result : defaultv;
    }

    internal Encoding EncodingOrDefault(string key, Encoding defaultv)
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
            // default value already setted
        }
        return defaultv;
    }
}
