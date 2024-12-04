using System;

namespace Impression.Business.EvotingConfig.OpeningHours;

public interface IDateTimeFormatter
{
    string FormatFr(DateTime dateFrom, DateTime dateTo);

    string FormatDe(DateTime dateFrom, DateTime dateTo);
}