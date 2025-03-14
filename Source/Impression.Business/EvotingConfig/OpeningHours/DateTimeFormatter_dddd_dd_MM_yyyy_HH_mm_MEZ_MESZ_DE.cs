// (c) Copyright 2025 Swiss Post Ltd.

using System;
using System.Globalization;

namespace Impression.Business.EvotingConfig.OpeningHours;

#pragma warning disable CA1707, S101
public class DateTimeFormatter_dddd_dd_MM_yyyy_HH_mm_MEZ_MESZ_DE : IDateTimeFormatter
#pragma warning restore CA1707, S101
{
    /// <summary>
    /// Return string.empty dans tous les cas.
    /// </summary>
    public string FormatFr(DateTime dateFrom, DateTime dateTo)
    {
        return string.Empty;
    }

    /// <summary>
    /// Cette classe format une date de début et une date de fin dans le format "dddd, dd.MM.yyyy, HH:mm", culture de-DE, séparé par un tiret et un saut de ligne.
    /// var dateFrom = DateTime.Parse("01/09/2018 10:00 AM");
    /// var dateTo = DateTime.Parse("23/09/2018 12:00 PM");
    /// string expected = "Samstag, 01.09.2018, 10:00 (MESZ) - \nSonntag, 23.09.2018, 12:00 (MESZ)";
    /// </summary>
    public string FormatDe(DateTime dateFrom, DateTime dateTo)
    {
        var germanCulture = new CultureInfo("de-DE");
        var germanDateFormat = germanCulture.DateTimeFormat;
        string datesFormat = "dddd, dd.MM.yyyy, HH:mm";
        string dateFromFormated = dateFrom.ToString(datesFormat, germanDateFormat);
        string dateToFormated = dateTo.ToString(datesFormat, germanDateFormat);

        string dateFromTimeZone = TimeZone(dateFrom);
        string dateToTimeZone = TimeZone(dateTo);

        string result = string.Format("{0}\u00A0({1}) - \n{2}\u00A0({3})",
            dateFromFormated,
            dateFromTimeZone,
            dateToFormated,
            dateToTimeZone);

        return result;
    }

    private string TimeZone(DateTime date)
    {
        //https://msdn.microsoft.com/en-us/library/gg154758.aspx
        //W.Europe Standard Time = (UTC+01:00) Amsterdam, Berlin, Bern, Rome, Stockholm, Vienna
        var westEuropeTimeZone = TimeZoneInfo.FindSystemTimeZoneById("W. Europe Standard Time");

        bool isDayLight = westEuropeTimeZone.IsDaylightSavingTime(date);
        string timeZone = isDayLight ? "MESZ" //Mitteleuropäische Sommerzeit
                            : "MEZ"; //Mitteleuropäische Zeit

        return timeZone;
    }
}