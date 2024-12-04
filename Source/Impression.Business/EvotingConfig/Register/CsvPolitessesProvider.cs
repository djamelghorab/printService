using Impression.Bo.EvotingConfig.Register;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;

namespace Impression.Business.EvotingConfig.Register;

public class CsvPolitessesProvider
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(CsvPolitessesProvider));

    public Dictionary<string, PolitesseBo> PolitessesDictionary { get; private set; }

    public CsvPolitessesProvider(string fileName)
    {
        var assembly = Assembly.GetExecutingAssembly();
        var stream = assembly.GetManifestResourceStream(fileName);

        using var reader = new StreamReader(stream);
        string content = reader.ReadToEnd();
        PolitessesDictionary = ConstructPolitessesDictionary(content);
    }

    internal CsvPolitessesProvider(byte[] fileStream = null)
    {
        if (fileStream == null)
        {
            return;
        }

        var encoding = Encoding.UTF8;
        string content = encoding.GetString(fileStream);
        PolitessesDictionary = ConstructPolitessesDictionary(content);
    }

    private Dictionary<string, PolitesseBo> ConstructPolitessesDictionary(string content)
    {
        var result = new Dictionary<string, PolitesseBo>();

        string[] lines = content.Split(Environment.NewLine.ToCharArray(), StringSplitOptions.RemoveEmptyEntries);

        foreach (string line in lines)
        {
            string[] entries = line.Split(";".ToCharArray());

            string language = entries[0].Trim();
            var politesse = ConstructPolitesse(entries);
            if (politesse != null)
            {
                result.Add(language, politesse);
                Logger.Info("CsvPolitessesProvider Add");
                Logger.Info("Language   : [{0}]", language);
                Logger.Info("Mrs Value  : [{0}]", politesse.Madame);
                Logger.Info("Mr Value   : [{0}]", politesse.Monsieur);
                Logger.Info("Miss Value : [{0}]", politesse.Mademoiselle);
            }
        }

        return result;
    }

    internal PolitesseBo ConstructPolitesse(string[] entries)
    {
        var result = new PolitesseBo
        {
            Madame = entries[1] != null ? entries[1].Trim() : string.Empty,
            Monsieur = entries[2] != null ? entries[2].Trim() : string.Empty,
            Mademoiselle = entries[3] != null ? entries[3].Trim() : string.Empty
        };

        return result;
    }

    public bool TryByLanguageAndMrMrs(string language, string mrMrs, out string politesse)
    {
        //Selon la convention du tag physicalAddress/mrMrs:
        // "1" => Madame
        // "2" => Monsieur
        // "3" => Mademoiselle

        politesse = string.Empty;

        if (string.IsNullOrEmpty(language) ||
            string.IsNullOrEmpty(mrMrs) ||
!PolitessesDictionary.TryGetValue(language, out var languagePolitesse))
        {
            return false;
        }

        bool result = true;

        switch (mrMrs)
        {
            case "1":
                politesse = languagePolitesse.Madame;
                break;
            case "2":
                politesse = languagePolitesse.Monsieur;
                break;
            case "3":
                politesse = languagePolitesse.Mademoiselle;
                break;
            default:
                result = false;
                break;
        }

        if (string.IsNullOrEmpty(politesse))
        {
            result = false;
        }

        return result;
    }
}