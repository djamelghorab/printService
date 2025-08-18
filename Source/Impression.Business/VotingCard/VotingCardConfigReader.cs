// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.VotingCard;
using Impression.Configuration.Interfaces;
using Impression.Enums;

namespace Impression.Business.VotingCard;

public class VotingCardConfigReader
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(VotingCardConfigReader));

    public VotingCardConfig Read(IVotingCardConfig votingCardConfig)
    {
        return new VotingCardConfig
        {
            XslFoPageBreakElectionConfig = ReadXslFoPageBreakVoteElectionConfig(votingCardConfig.XslFoPageBreakElection),
            XslFoPageBreakVoteConfig = ReadXslFoPageBreakVoteElectionConfig(votingCardConfig.XslFoPageBreakVote),
            EvotingInstructionsText = new LanguageLabels()
            {
                LanguageValuesDictionary = new()
                {
                    { "de", votingCardConfig.EvotingInstructionsTextDe },
                    { "fr", votingCardConfig.EvotingInstructionsTextFr },
                    { "it", votingCardConfig.EvotingInstructionsTextIt },
                    { "rm", votingCardConfig.EvotingInstructionsTextRm }
                }
            },
            EndDatePostalVoteFormatText = votingCardConfig.EndDatePostalVoteFormatText,
            EvotingOpeningHoursText = new LanguageLabels()
            {
                LanguageValuesDictionary = new()
                {
                    { "de", votingCardConfig.EvotingOpeningHoursTextDe },
                    { "fr", votingCardConfig.EvotingOpeningHoursTextFr },
                    { "it", votingCardConfig.EvotingOpeningHoursTextIt },
                    { "rm", votingCardConfig.EvotingOpeningHoursTextRm }
                }
            },
            EvotingClosingHoursText = new LanguageLabels()
            {
                LanguageValuesDictionary = new()
                {
                    { "de", votingCardConfig.EvotingClosingHoursTextDe },
                    { "fr", votingCardConfig.EvotingClosingHoursTextFr },
                    { "it", votingCardConfig.EvotingClosingHoursTextIt },
                    { "rm", votingCardConfig.EvotingClosingHoursTextRm }
                }
            },
        };
    }

    private XslFoPageBreakVoteElectionConfig ReadXslFoPageBreakVoteElectionConfig(string pageBreakConfig)
    {
        var result = new XslFoPageBreakVoteElectionConfig()
        {
            WildCardAllSpecified = false,
            WildCardAllValue = false,
            PageBreaksById = [],
        };

        if (string.IsNullOrEmpty(pageBreakConfig))
        {
            return result;
        }

        string[] values = pageBreakConfig.Split(';');

        if (values.Length % 2 != 0)
        {
            Logger.Error(Error.VotingCardConfigReaderReadXslFoPageBreakVoteElectionConfigOddValues,
                "CSV : [{0}]",
                pageBreakConfig);
        }

        int i = 0;
        while (i + 1 < values.Length)
        {
            string id = values[i];
            string value = values[i + 1];

            bool success = bool.TryParse(value, out bool boolValue);

            if (!success)
            {
                Logger.Error(Error.VotingCardConfigReaderReadXslFoPageBreakVoteElectionConfigTryParseError,
                    "Value : [{0}]",
                    value);
            }

            if (id == "*")
            {
                result.WildCardAllSpecified = true;
                result.WildCardAllValue = boolValue;
                return result;
            }

            result.PageBreaksById.Add(id, boolValue);
            i += 2;
        }

        return result;
    }
}