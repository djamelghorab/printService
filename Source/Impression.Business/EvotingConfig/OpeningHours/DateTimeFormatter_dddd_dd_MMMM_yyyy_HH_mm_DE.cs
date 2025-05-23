// (c) Copyright 2025 Swiss Post Ltd.

using System;
using System.Globalization;

namespace Impression.Business.EvotingConfig.OpeningHours;

#pragma warning disable CA1707, S101
public class DateTimeFormatter_dddd_dd_MMMM_yyyy_HH_mm_DE : IDateTimeFormatter
#pragma warning restore CA1707, S101
{
    public string FormatDe(DateTime dateFrom, DateTime dateTo)
    {
        var culture = CultureInfo.CreateSpecificCulture("de-DE");
        //\u000A = Line feed
        //\u000D = Carriage return
        //\u00A0 = Non-breaking space
        string from = string.Format("{0},\u000D\u000A{1}\u00A0Uhr", dateFrom.ToString("dddd, d. MMMM yyyy", culture), dateFrom.ToString("HH.mm", culture));
        string to = string.Format("{0}\u00A0Uhr", dateTo.ToString("dddd, d. MMMM yyyy, HH.mm", culture));
        string result = string.Format("{0} bis {1}", from, to);

        return result;
    }

    public string FormatFr(DateTime dateFrom, DateTime dateTo)
    {
        return string.Empty;
    }
}