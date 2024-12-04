using System;

namespace Impression.Business.EvotingConfig.OpeningHours;

public interface IEvotingEndDateFormatter
{
    string FormatDe(string indication, DateTime dateTo);
    string FormatFr(string indication, DateTime dateTo);
    string FormatIt(string indication, DateTime dateTo);
    string FormatRm(string indication, DateTime dateTo);
}