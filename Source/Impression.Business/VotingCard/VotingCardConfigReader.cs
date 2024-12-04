using Impression.CantonConfiguration.Interfaces;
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
            ElectionLabelAccumulationStartZone = votingCardConfig.ElectionLabelAccumulationStartZone,
            EvotingIndicationFormatTextDe = votingCardConfig.EvotingIndicationFormatTextDE,
            EvotingIndicationFormatTextFr = votingCardConfig.EvotingIndicationFormatTextFR,
            EvotingIndicationFormatTextIt = votingCardConfig.EvotingIndicationFormatTextIT,
            EvotingIndicationFormatTextRm = votingCardConfig.EvotingIndicationFormatTextRM,
            EndDatePostalVoteFormatText = votingCardConfig.EndDatePostalVoteFormatText,
            EndDateEvoteIndicationFormatTextDe = votingCardConfig.EndDateEvoteIndicationFormatTextDE,
            EndDateEvoteIndicationFormatTextFr = votingCardConfig.EndDateEvoteIndicationFormatTextFR,
            EndDateEvoteIndicationFormatTextIt = votingCardConfig.EndDateEvoteIndicationFormatTextIT,
            EndDateEvoteIndicationFormatTextRm = votingCardConfig.EndDateEvoteIndicationFormatTextRM,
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