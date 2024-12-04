using System;

namespace Impression.Business.EvotingConfig.OpeningHours;

public class EvotingEndDateFormatterSummerWinterTime : IEvotingEndDateFormatter
{
    private readonly bool _active;

    public EvotingEndDateFormatterSummerWinterTime(bool active)
    {
        _active = active;
    }

    public string FormatDe(string indication, DateTime dateTo)
    {
        if (!_active)
        {
            return string.Empty;
        }
        return Format(indication, dateTo, "HH:mm", "MESZ", "MEZ");
    }

    public string FormatFr(string indication, DateTime dateTo)
    {
        return string.Empty;
    }

    public string FormatIt(string indication, DateTime dateTo)
    {
        if (!_active)
        {
            return string.Empty;
        }
        return Format(indication, dateTo, "HH.mm", "CEST", "CET");
    }

    public string FormatRm(string indication, DateTime dateTo)
    {
        return FormatIt(indication, dateTo);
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
        string hour = dateTo.ToString(dateFormat);
        bool isDaylightSavingTime = IsDaylightSavingTime(dateTo);
        string timeZone = isDaylightSavingTime ? labelIsDaylightSavingTime : labelIsNotDaylightSavingTime;
        string result = string.Format(indication, hour, timeZone);
        return result;
    }
}