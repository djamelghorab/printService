// (c) Copyright 2025 Swiss Post Ltd.

using System;

namespace Impression.Business.EvotingConfig.OpeningHours;

public class EvotingOpeningHoursFormatter : IEvotingOpeningHoursFormatter
{
    private readonly bool _active;

    public EvotingOpeningHoursFormatter(bool active)
    {
        _active = active;
    }

    /// <summary>
    /// Insert date and time in the text input.
    /// 
    /// For example:
    /// Wahl- und Abstimmungszeitraum: Dienstag, {0}, {1} bis Samstag, {2}, {3} ({4})
    /// =>
    /// Wahl- und Abstimmungszeitraum: Dienstag, 22.10.2024, 13:00 bis Samstag, 23.11.2024, 12:00 (CEST/CET)
    /// 
    /// Periodo in cui è possibile esprimere il proprio voto: da lunedì {0}, ore {1} a sabato, {2}, ore {3} ({4})
    /// =>
    /// Periodo in cui è possibile esprimere il proprio voto: da lunedì <dd.mm.yyy>, ore <hh:mm> a sabato, <dd.mm.yyy>, ore <hh:mm> (CET/CEST)
    /// </summary>
    public string Format(string text, DateTime dateTimeFrom, DateTime dateTimeTo)
    {
        if (!_active)
        {
            return text;
        }

        if (string.IsNullOrEmpty(text))
        {
            return string.Empty;
        }

        string fromDate = dateTimeFrom.ToString("dd.MM.yyyy");
        string fromHour = dateTimeFrom.ToString("HH:mm");

        string toDate = dateTimeTo.ToString("dd.MM.yyyy");
        string toHour = dateTimeTo.ToString("HH:mm");

        bool isDaylightSavingTime = IsDaylightSavingTime(dateTimeTo);
        string timeZone = isDaylightSavingTime ? "CEST" : "CET";

        return string.Format(text, fromDate, fromHour, toDate, toHour, timeZone);
    }

    /// <summary>
    /// Daylight Saving Time = Summer time
    /// CET = Central Europe Time
    /// CEST = Central Europe Summer Time
    /// </summary>
    /// <param name="date">Date to check</param>
    /// <returns>Is summer time ?</returns>
    private bool IsDaylightSavingTime(DateTime date)
    {
        // https://msdn.microsoft.com/en-us/library/gg154758.aspx
        // W.Europe Standard Time = (UTC+01:00) Amsterdam, Berlin, Bern, Rome, Stockholm, Vienna
        var westEuropeTimeZone = TimeZoneInfo.FindSystemTimeZoneById("W. Europe Standard Time");
        return westEuropeTimeZone.IsDaylightSavingTime(date);
    }
}