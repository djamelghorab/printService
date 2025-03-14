// (c) Copyright 2025 Swiss Post Ltd.

using System;

namespace Impression.Business.EvotingConfig.OpeningHours;

public class DateTimeFormatterBlank : IDateTimeFormatter
{
    public string FormatFr(DateTime dateFrom, DateTime dateTo)
    {
        return string.Empty;
    }

    public string FormatDe(DateTime dateFrom, DateTime dateTo)
    {
        return string.Empty;
    }
}