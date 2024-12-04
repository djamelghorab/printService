namespace Impression.CantonConfiguration.Interfaces;

public interface IVotingCardConfig
{
    string XslFoPageBreakElection { get; }
    string XslFoPageBreakVote { get; }
    bool ElectionLabelAccumulationStartZone { get; }
    string EvotingIndicationFormatTextDE { get; }
    string EvotingIndicationFormatTextFR { get; }
    string EvotingIndicationFormatTextIT { get; }
    string EvotingIndicationFormatTextRM { get; }
    string EndDatePostalVoteFormatText { get; }
    string EndDateEvoteIndicationFormatTextDE { get; }
    string EndDateEvoteIndicationFormatTextFR { get; }
    string EndDateEvoteIndicationFormatTextIT { get; }
    string EndDateEvoteIndicationFormatTextRM { get; }
}
