// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.EvotingConfig.Contest;
using Impression.Bo.VotingCard;
using Impression.Business.EvotingConfig.DateFormatter;
using Impression.Enums;
using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace Impression.Business.VotingCard;

public class VotingCardConfigMerger
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(VotingCardConfigMerger));
    private readonly IDateTimeFormatter _dateTimeFormatter;
    private const string GermanDayRegexString = "(montag|dienstag|mittwoch|donnerstag|freitag|samstag|sonntag)";
    private readonly Regex _germanDayRegex;

    public VotingCardConfigMerger(IDateTimeFormatter dateTimeFormatter)
    {
        _dateTimeFormatter = dateTimeFormatter;
        _germanDayRegex = new(GermanDayRegexString, RegexOptions.IgnoreCase | RegexOptions.Compiled, TimeSpan.FromSeconds(1));
    }

    public void Merge(
        VotingCardLayout votingCard,
        VotingCardConfig votingCardConfig,
        ContestBo contest)
    {
        MergeElectionPageBreak(votingCard, votingCardConfig);
        MergeVotePageBreak(votingCard, votingCardConfig);
        votingCard.EvotingInstructionsText = votingCardConfig.EvotingInstructionsText;
        votingCard.EndDatePostalVote = FormatDateForDesiredDay(contest.Date, votingCardConfig.EndDatePostalVoteFormatText);

        if (votingCard.PollingStationsOpeningHours != null)
        {
            votingCard.PollingStationsOpeningHours.StartDateTime = FormatDateForDesiredDay(contest.Date, votingCard.PollingStationsOpeningHours.StartDateTimeFormat);
            votingCard.PollingStationsOpeningHours.EndDateTime = FormatDateForDesiredDay(contest.Date, votingCard.PollingStationsOpeningHours.EndDateTimeFormat);
        }

        MergeEvotingOpeningHoursText(votingCard, contest.Authorizations, votingCardConfig);
    }

    private void MergeElectionPageBreak(
        VotingCardLayout votingCard,
        VotingCardConfig votingCardConfig)
    {
        if (votingCard.VoteElections == null)
        {
            return;
        }

        foreach (var election in votingCard.VoteElections.OfType<Election>())
        {
            if (votingCardConfig.XslFoPageBreakElectionConfig.WildCardAllSpecified)
            {
                election.PageBreak = votingCardConfig.XslFoPageBreakElectionConfig.WildCardAllValue;
                continue;
            }

            if (votingCardConfig.XslFoPageBreakElectionConfig.PageBreaksById.ContainsKey(election.ElectionIdentification))
            {
                votingCardConfig.XslFoPageBreakElectionConfig.PageBreaksById.TryGetValue(election.ElectionIdentification, out bool boolValue);
                election.PageBreak = boolValue;
                continue;
            }

            election.PageBreak = false;
        }
    }

    private void MergeVotePageBreak(
        VotingCardLayout votingCard,
        VotingCardConfig votingCardConfig)
    {
        if (votingCard.VoteElections == null)
        {
            return;
        }

        foreach (var vote in votingCard.VoteElections.OfType<Vote>())
        {
            if (votingCardConfig.XslFoPageBreakVoteConfig.WildCardAllSpecified)
            {
                vote.PageBreak = votingCardConfig.XslFoPageBreakVoteConfig.WildCardAllValue;
                continue;
            }

            if (votingCardConfig.XslFoPageBreakVoteConfig.PageBreaksById.ContainsKey(vote.Identification))
            {
                votingCardConfig.XslFoPageBreakVoteConfig.PageBreaksById.TryGetValue(vote.Identification, out bool boolValue);
                vote.PageBreak = boolValue;
                continue;
            }

            vote.PageBreak = false;
        }
    }

    internal string FormatDateForDesiredDay(
        DateTime contestDate,
        string format)
    {
        string result = "";

        if (contestDate == default
            || string.IsNullOrEmpty(format))
        {
            return result;
        }

        var match = _germanDayRegex.Match(format);

        string dayEnd;

        if (match.Success)
        {
            dayEnd = match.Value.Trim();
        }
        else
        {
            Logger.Warning(Warning.VotingCardConfigMergerFormatDateFromDesiredDayFailed,
                "The given configuration does not contain a valid day of week name. Date : [{0}], FormatDate : [{1}]",
                contestDate,
                format);

            return result;
        }

        var dateEnd = contestDate;
        var cultureInfoGerman = new CultureInfo("de-DE");

        bool found = false;
        int maxAttempts = 7; // Search up to 6 days before contest date

        while (!found && maxAttempts > 0)
        {
            string dayEndToCompare = cultureInfoGerman.DateTimeFormat.GetDayName(dateEnd.DayOfWeek);

            if (dayEnd.Equals(dayEndToCompare, StringComparison.CurrentCultureIgnoreCase))
            {
                found = true;
            }
            else
            {
                dateEnd = dateEnd.AddDays(-1);
            }

            maxAttempts--;
        }

        if (!found)
        {
            Logger.Warning(Warning.VotingCardConfigMergerFormatDateFromDesiredDayFailed,
                "Could not find determine the date from the given configuration. Date : [{0}], FormatDate : [{1}]",
                contestDate,
                format);

            return result;
        }

        string sDateEnd = dateEnd.ToString("dd. MMMM yyyy", cultureInfoGerman);
        return format.Replace("%", sDateEnd);
    }

    internal void MergeEvotingOpeningHoursText(
        VotingCardLayout votingCard,
        AuthorizationBo[] authorizations,
        VotingCardConfig votingCardConfig)
    {
        if (votingCard.VoterAuthorization == null || authorizations == null)
        {
            return;
        }

        var matchingAuthorization = Array.Find(
            authorizations,
            x => x.AuthorizationIdentification.Equals(
                votingCard.VoterAuthorization,
                StringComparison.Ordinal));

        if (matchingAuthorization == null)
        {
            return;
        }

        if (votingCardConfig.EvotingOpeningHoursText != null)
        {
            foreach (var entry in votingCardConfig.EvotingOpeningHoursText.LanguageValuesDictionary)
            {
                string evotingOpeningHoursText = _dateTimeFormatter.Format(
                    entry.Value,
                    matchingAuthorization.AuthorizationFromDate,
                    entry.Key);

                votingCard.EvotingOpeningHoursText.LanguageValuesDictionary.Add(entry.Key, evotingOpeningHoursText);
            }
        }

        if (votingCardConfig.EvotingClosingHoursText != null)
        {
            foreach (var entry in votingCardConfig.EvotingClosingHoursText.LanguageValuesDictionary)
            {
                string evotingClosingHoursText = _dateTimeFormatter.Format(
                    entry.Value,
                    matchingAuthorization.AuthorizationToDate,
                    entry.Key);

                votingCard.EvotingClosingHoursText.LanguageValuesDictionary.Add(entry.Key, evotingClosingHoursText);
            }
        }
    }
}
