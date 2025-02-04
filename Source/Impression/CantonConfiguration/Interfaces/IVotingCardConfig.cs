namespace Impression.CantonConfiguration.Interfaces;

public interface IVotingCardConfig
{
    string XslFoPageBreakElection { get; }
    string XslFoPageBreakVote { get; }
    bool ElectionLabelAccumulationStartZone { get; }
    string EvotingInstructionsTextDe { get; }
    string EvotingInstructionsTextFr { get; }
    string EvotingInstructionsTextIt { get; }
    string EvotingInstructionsTextRm { get; }
    string EndDatePostalVoteFormatText { get; }
    string EvotingOpeningHoursTextDe { get; }
    string EvotingOpeningHoursTextFr { get; }
    string EvotingOpeningHoursTextIt { get; }
    string EvotingOpeningHoursTextRm { get; }
}
