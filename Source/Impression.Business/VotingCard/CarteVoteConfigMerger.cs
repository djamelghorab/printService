using Impression.Bo.CarteVote;
using Impression.Bo.EvotingConfig.Contest;
using Impression.Business.EvotingConfig.OpeningHours;
using Impression.Enums;
using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Impression.Business.VotingCard;

public class CarteVoteConfigMerger
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(CarteVoteConfigMerger));
    private readonly IIndicationDateFinUrneVoteElectroniqueFormater _indicationDateFinUrneVoteElectroniqueFormater;

    public CarteVoteConfigMerger(IIndicationDateFinUrneVoteElectroniqueFormater indicationDateFinUrneVoteElectroniqueFormater)
    {
        _indicationDateFinUrneVoteElectroniqueFormater = indicationDateFinUrneVoteElectroniqueFormater;
    }


    public void Merge(CarteVote carte,
        CarteVoteConfig config,
        ContestBo scrutin)
    {
        MergeElectionPageBreak(carte, config);
        MergeVotePageBreak(carte, config);
        carte.ElectionLegendeCumulEmplacementDebut = config.ElectionLegendeCumulEmplacementDebut;

        IndicationVoteElectronique(carte, config);

        carte.DateFinUrneVoteCorrespondance = FormatDateFromDesiredDay(scrutin.Date, config.TextFormatDateFinUrneVoteCorrespondance);

        if (carte.BureauxDeVoteHorairesOuverture != null)
        {
            carte.BureauxDeVoteHorairesOuverture.DateDebut = FormatDateFromDesiredDay(scrutin.Date, carte.BureauxDeVoteHorairesOuverture.FormatDateDebut);
            carte.BureauxDeVoteHorairesOuverture.DateFin = FormatDateFromDesiredDay(scrutin.Date, carte.BureauxDeVoteHorairesOuverture.FormatDateFin);
        }

        IndicationDateFinUrneVoteElectronique(carte, scrutin.Authorizations, config);
    }

    private void MergeElectionPageBreak(
        CarteVote carte,
        CarteVoteConfig config)
    {
        if (carte.Elections == null)
        {
            return;
        }

        foreach (var election in carte.Elections)
        {
            if (config.XslFoPageBreakElectionConfig.WildCardAllSpecified)
            {
                election.PageBreak = config.XslFoPageBreakElectionConfig.WildCardAllValue;
                continue;
            }

            if (config.XslFoPageBreakElectionConfig.PageBreaksById.ContainsKey(election.ElectionIdentification))
            {
                config.XslFoPageBreakElectionConfig.PageBreaksById.TryGetValue(election.ElectionIdentification, out bool boolValue);
                election.PageBreak = boolValue;
                continue;
            }

            election.PageBreak = false;
        }
    }

    private void MergeVotePageBreak(
        CarteVote carte,
        CarteVoteConfig config)
    {
        if (carte.GroupeVotation == null)
        {
            return;
        }

        foreach (var vote in carte.GroupeVotation)
        {
            if (config.XslFoPageBreakVoteConfig.WildCardAllSpecified)
            {
                vote.PageBreak = config.XslFoPageBreakVoteConfig.WildCardAllValue;
                continue;
            }

            if (config.XslFoPageBreakVoteConfig.PageBreaksById.ContainsKey(vote.VoteIdentification))
            {
                config.XslFoPageBreakVoteConfig.PageBreaksById.TryGetValue(vote.VoteIdentification, out bool boolValue);
                vote.PageBreak = boolValue;
                continue;
            }

            vote.PageBreak = false;
        }
    }


    internal string FormatDateFromDesiredDay(string contestDate, string format)
    {
        string result = "";

        if (string.IsNullOrEmpty(contestDate)
            || string.IsNullOrEmpty(format))
        {
            return result;
        }

        string patternDayInGerman = "(montag|dienstag|mittwoch|donnerstag|freitag|samstag|sonntag)";
        var regex = new Regex(patternDayInGerman, RegexOptions.IgnoreCase);
        var match = regex.Match(format);

        string jourFin;

        if (match.Success)
        {
            jourFin = match.Value.Trim();
        }
        else
        {
            Logger.Warning(WarningEnum.CarteVoteConfigMergerFormatDateFromDesiredDayFailed,
                "The given configuration does not contain a valid day of week name. Date : [{0}], FormatDate : [{1}]",
                contestDate,
                format);

            return result;
        }

        var dateFin = DateTime.Parse(contestDate);
        var cultureInfo = new CultureInfo("de-DE");

        bool found = false;
        int maxAttempts = 7; // Search up to 6 days before contest date

        while (!found && maxAttempts > 0)
        {
            string jourFinAComparer = cultureInfo.DateTimeFormat.GetDayName(dateFin.DayOfWeek);

            if (jourFin.ToLower() == jourFinAComparer.ToLower())
            {
                found = true;
            }
            else
            {
                dateFin = dateFin.AddDays(-1);
            }

            maxAttempts--;
        }

        if (!found)
        {
            Logger.Warning(WarningEnum.CarteVoteConfigMergerFormatDateFromDesiredDayFailed,
                "Could not find determine the date from the given configuration. Date : [{0}], FormatDate : [{1}]",
                contestDate,
                format);

            return result;
        }

        string sdateFin = dateFin.ToString("dd. MMMM yyyy", cultureInfo);
        return format.Replace("%", sdateFin);
    }

    internal void IndicationVoteElectronique(CarteVote c, CarteVoteConfig config)
    {
        c.IndicationVoteElectroniqueDE = config.TextFormatIndicationVoteElectroniqueDE;
        c.IndicationVoteElectroniqueFR = config.TextFormatIndicationVoteElectroniqueFR;
        c.IndicationVoteElectroniqueIT = config.TextFormatIndicationVoteElectroniqueIT;
        c.IndicationVoteElectroniqueRM = config.TextFormatIndicationVoteElectroniqueRM;
    }

    internal void IndicationDateFinUrneVoteElectronique(CarteVote c, AuthorizationBo[] authorizations, CarteVoteConfig config)
    {
        c.IndicationDateFinUrneVoteElectroniqueDE = string.Empty;
        c.IndicationDateFinUrneVoteElectroniqueFR = string.Empty;
        c.IndicationDateFinUrneVoteElectroniqueIT = string.Empty;
        c.IndicationDateFinUrneVoteElectroniqueRM = string.Empty;

        if (c.ElecteurAuthorization == null || authorizations == null)
        {
            return;
        }

        string electeurAuthorization = c.ElecteurAuthorization;

        foreach (var authorization in authorizations)
        {
            if (authorization.authorizationIdentification.Equals(electeurAuthorization, StringComparison.Ordinal))
            {
                c.IndicationDateFinUrneVoteElectroniqueDE = _indicationDateFinUrneVoteElectroniqueFormater.FormatDE(
                    config.TextFormatIndicationDateFinUrneVoteElectroniqueDE,
                    authorization.authorizationToDate);

                c.IndicationDateFinUrneVoteElectroniqueFR = _indicationDateFinUrneVoteElectroniqueFormater.FormatFR(
                    config.TextFormatIndicationDateFinUrneVoteElectroniqueFR,
                    authorization.authorizationToDate);

                c.IndicationDateFinUrneVoteElectroniqueIT = _indicationDateFinUrneVoteElectroniqueFormater.FormatIT(
                    config.TextFormatIndicationDateFinUrneVoteElectroniqueIT,
                    authorization.authorizationToDate);

                c.IndicationDateFinUrneVoteElectroniqueRM = _indicationDateFinUrneVoteElectroniqueFormater.FormatRM(
                    config.TextFormatIndicationDateFinUrneVoteElectroniqueRM,
                    authorization.authorizationToDate);
            }
        }
    }
}
