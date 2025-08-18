// (c) Copyright 2025 Swiss Post Ltd.

using System;
using System.Globalization;
using System.Linq;

namespace Impression.Business.EvotingConfig.DateFormatter;

public class DateTimeFormatter : IDateTimeFormatter
{
    private static Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(DateTimeFormatter));
    private static readonly string[] _authorizedLanguages = ["de", "fr", "it", "rm"];

    public string Format(string text, DateTime dateTime, string language)
    {
        if (string.IsNullOrEmpty(text))
        {
            return string.Empty;
        }

        if (!_authorizedLanguages.Contains(language))
        {
            Logger.Error(
                Enums.Error.DateTimeFormatter_Format, "Text language [{0}] is not part of the supported languages [{1}]",
                language,
                string.Join(",", _authorizedLanguages));
            return text;
        }

        string dayOfWeek = GetDayOfWeek(dateTime, language);
        string day = dateTime.Day.ToString("D2");
        string month = dateTime.Month.ToString("D2");
        string monthName = GetMonthName(dateTime, language);
        string year = dateTime.Year.ToString();
        string hour = dateTime.Hour.ToString("D2");
        string minute = dateTime.Minute.ToString("D2");
        string timeZone = GetTimeZone(dateTime, language);

        return text
            .Replace("{DayOfWeek}", dayOfWeek)
            .Replace("{Day}", day)
            .Replace("{Month}", month)
            .Replace("{MonthName}", monthName)
            .Replace("{Year}", year)
            .Replace("{Hour}", hour)
            .Replace("{Minute}", minute)
            .Replace("{TimeZone}", timeZone);
    }

    private string GetDayOfWeek(DateTime dateTime, string language)
    {
        if (language == "rm")
        {
            return TranslateDayOfWeekToRomansh(dateTime.DayOfWeek);
        }

        var culture = GetCultureInfo(language);
        return culture.DateTimeFormat.GetDayName(dateTime.DayOfWeek);
    }

    private string GetMonthName(DateTime dateTime, string language)
    {
        if (language == "rm")
        {
            return TranslateMonthNameToRomansh(dateTime.Month);
        }

        var culture = GetCultureInfo(language);
        return culture.DateTimeFormat.GetMonthName(dateTime.Month);
    }

    private string TranslateDayOfWeekToRomansh(DayOfWeek dayOfWeek)
    {
        return dayOfWeek switch
        {
            DayOfWeek.Monday => "glindesdi",
            DayOfWeek.Tuesday => "mardi",
            DayOfWeek.Wednesday => "mesemna",
            DayOfWeek.Thursday => "gievgia",
            DayOfWeek.Friday => "venderdi",
            DayOfWeek.Saturday => "sonda",
            DayOfWeek.Sunday => "dumengia",
            _ => string.Empty,
        };
    }

    private string TranslateMonthNameToRomansh(int month)
    {
        return month switch
        {
            1 => "schaner",
            2 => "favrer",
            3 => "mars",
            4 => "avrigl",
            5 => "matg",
            6 => "zercladur",
            7 => "fanadur",
            8 => "avust",
            9 => "settember",
            10 => "october",
            11 => "november",
            12 => "december",
            _ => string.Empty,
        };
    }

    private CultureInfo GetCultureInfo(string language)
    {
        return language switch
        {
            "fr" => CultureInfo.CreateSpecificCulture("fr-CH"),
            "de" => CultureInfo.CreateSpecificCulture("de-CH"),
            "it" => CultureInfo.CreateSpecificCulture("it-CH"),
            _ => CultureInfo.InvariantCulture,
        };
    }

    /// <summary>
    /// Daylight Saving Time = Summer time
    /// CET = Central Europe Time
    /// CEST = Central Europe Summer Time
    /// </summary>
    private string GetTimeZone(DateTime date, string language)
    {
        // https://msdn.microsoft.com/en-us/library/gg154758.aspx
        // W.Europe Standard Time = (UTC+01:00) Amsterdam, Berlin, Bern, Rome, Stockholm, Vienna
        var westEuropeTimeZone = TimeZoneInfo.FindSystemTimeZoneById("W. Europe Standard Time");
        bool isDaylightSavingTime = westEuropeTimeZone.IsDaylightSavingTime(date);

        return language switch
        {
            "de" => isDaylightSavingTime ? "MESZ" : "MEZ",
            _ => isDaylightSavingTime ? "CEST" : "CET"
        };
    }
}