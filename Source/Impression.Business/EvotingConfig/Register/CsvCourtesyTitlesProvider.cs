// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.EvotingConfig.Register;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;

namespace Impression.Business.EvotingConfig.Register;

public class CsvCourtesyTitlesProvider
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(CsvCourtesyTitlesProvider));

    public Dictionary<string, CourtesyTitleBo> CourtesyTitlesDictionary { get; private set; }

    public CsvCourtesyTitlesProvider(string fileName)
    {
        var assembly = Assembly.GetExecutingAssembly();
        var stream = assembly.GetManifestResourceStream(fileName);

        using var reader = new StreamReader(stream);
        string content = reader.ReadToEnd();
        CourtesyTitlesDictionary = ConstructCourtesyTitlesDictionary(content);
    }

    internal CsvCourtesyTitlesProvider(byte[] fileStream = null)
    {
        if (fileStream == null)
        {
            return;
        }

        var encoding = Encoding.UTF8;
        string content = encoding.GetString(fileStream);
        CourtesyTitlesDictionary = ConstructCourtesyTitlesDictionary(content);
    }

    private Dictionary<string, CourtesyTitleBo> ConstructCourtesyTitlesDictionary(string content)
    {
        var result = new Dictionary<string, CourtesyTitleBo>();

        string[] lines = content.Split(Environment.NewLine.ToCharArray(), StringSplitOptions.RemoveEmptyEntries);

        foreach (string line in lines)
        {
            string[] entries = line.Split(";".ToCharArray());

            string language = entries[0].Trim();
            var courtesyTitle = ConstructCourtesyTitle(entries);
            if (courtesyTitle != null)
            {
                result.Add(language, courtesyTitle);
                Logger.Info("CsvCourtesyTitlesProvider Add");
                Logger.Info("Language   : [{0}]", language);
                Logger.Info("Mrs Value  : [{0}]", courtesyTitle.Madam);
                Logger.Info("Mr Value   : [{0}]", courtesyTitle.Sir);
                Logger.Info("Miss Value : [{0}]", courtesyTitle.Miss);
            }
        }

        return result;
    }

    internal CourtesyTitleBo ConstructCourtesyTitle(string[] entries)
    {
        var result = new CourtesyTitleBo
        {
            Madam = entries[1] != null ? entries[1].Trim() : string.Empty,
            Sir = entries[2] != null ? entries[2].Trim() : string.Empty,
            Miss = entries[3] != null ? entries[3].Trim() : string.Empty
        };

        return result;
    }

    public bool TryByLanguageAndMrMrs(string language, string mrMrs, out string courtesyTitle)
    {
        // According to the convention of the physicalAddress/mrMrs tag:
        // "1" => Madam
        // "2" => Sir
        // "3" => Miss

        courtesyTitle = string.Empty;

        if (string.IsNullOrEmpty(language) ||
            string.IsNullOrEmpty(mrMrs) ||
            !CourtesyTitlesDictionary.TryGetValue(language, out var languageCourtesyTitle))
        {
            return false;
        }

        bool result = true;

        switch (mrMrs)
        {
            case "1":
                courtesyTitle = languageCourtesyTitle.Madam;
                break;
            case "2":
                courtesyTitle = languageCourtesyTitle.Sir;
                break;
            case "3":
                courtesyTitle = languageCourtesyTitle.Miss;
                break;
            default:
                result = false;
                break;
        }

        if (string.IsNullOrEmpty(courtesyTitle))
        {
            result = false;
        }

        return result;
    }
}