using System;

namespace Impression.Business.EvotingConfig.OpeningHours;

public interface IIndicationDateFinUrneVoteElectroniqueFormater
{
    string FormatDE(string indication, DateTime dateTo);
    string FormatFR(string indication, DateTime dateTo);
    string FormatIT(string indication, DateTime dateTo);
    string FormatRM(string indication, DateTime dateTo);
}