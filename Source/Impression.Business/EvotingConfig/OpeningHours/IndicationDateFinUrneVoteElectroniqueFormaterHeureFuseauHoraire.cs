using System;

namespace Impression.Business.EvotingConfig.OpeningHours;

public class IndicationDateFinUrneVoteElectroniqueFormaterHeureFuseauHoraire : IIndicationDateFinUrneVoteElectroniqueFormater
{
    private readonly bool _active;

    public IndicationDateFinUrneVoteElectroniqueFormaterHeureFuseauHoraire(bool active)
    {
        _active = active;
    }

    public string FormatDE(string indication, DateTime dateTo)
    {
        if (!_active)
        {
            return string.Empty;
        }
        return Format(indication, dateTo, "HH:mm", "MESZ", "MEZ");
    }

    public string FormatFR(string indication, DateTime dateTo)
    {
        return string.Empty;
    }

    public string FormatIT(string indication, DateTime dateTo)
    {
        if (!_active)
        {
            return string.Empty;
        }
        return Format(indication, dateTo, "HH.mm", "CEST", "CET");
    }

    public string FormatRM(string indication, DateTime dateTo)
    {
        if (!_active)
        {
            return string.Empty;
        }
        return Format(indication, dateTo, "HH.mm", "CEST", "CET");
    }

    private bool IsDaylightSavingTime(DateTime date)
    {
        //https://msdn.microsoft.com/en-us/library/gg154758.aspx
        //W.Europe Standard Time = (UTC+01:00) Amsterdam, Berlin, Bern, Rome, Stockholm, Vienna
        var westEuropeTimeZone = TimeZoneInfo.FindSystemTimeZoneById("W. Europe Standard Time");
        return westEuropeTimeZone.IsDaylightSavingTime(date);
    }

    private string Format(string indication,
        DateTime dateTo,
        string dateFormat,
        string labelIsDaylightSavingTime,
        string labelIsNotDaylightSavingTime)
    {
        string heure = dateTo.ToString(dateFormat);
        bool isDaylightSavingTime = IsDaylightSavingTime(dateTo);
        string fuseauHoraire = isDaylightSavingTime ? labelIsDaylightSavingTime : labelIsNotDaylightSavingTime;
        string result = string.Format(indication, heure, fuseauHoraire);
        return result;
    }
}