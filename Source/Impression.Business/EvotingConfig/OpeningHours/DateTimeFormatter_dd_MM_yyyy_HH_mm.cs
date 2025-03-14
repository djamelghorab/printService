// (c) Copyright 2025 Swiss Post Ltd.

using System;

namespace Impression.Business.EvotingConfig.OpeningHours;

#pragma warning disable CA1707, S101
public class DateTimeFormatter_dd_MM_yyyy_HH_mm : IDateTimeFormatter
#pragma warning restore CA1707, S101
{
    public string FormatDe(DateTime dateFrom, DateTime dateTo)
    {
        return Format(dateFrom, dateTo);
    }

    public string FormatFr(DateTime dateFrom, DateTime dateTo)
    {
        return Format(dateFrom, dateTo);
    }

    private string Format(DateTime dateFrom, DateTime dateTo)
    {
        string from = string.Format("{0} {1}", dateFrom.ToString("dd.MM.yyyy"), dateFrom.ToString("HH:mm"));
        string to = string.Format("{0} {1}", dateTo.ToString("dd.MM.yyyy"), dateTo.ToString("HH:mm"));
        string result = string.Format("{0} - {1}", from, to);
        return result;
    }
}