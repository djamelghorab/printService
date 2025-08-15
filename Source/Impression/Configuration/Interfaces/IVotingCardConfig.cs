// (c) Copyright 2025 Swiss Post Ltd.

namespace Impression.Configuration.Interfaces;

public interface IVotingCardConfig
{
    string XslFoPageBreakElection { get; }
    string XslFoPageBreakVote { get; }
    string EvotingInstructionsTextDe { get; }
    string EvotingInstructionsTextFr { get; }
    string EvotingInstructionsTextIt { get; }
    string EvotingInstructionsTextRm { get; }
    string EndDatePostalVoteFormatText { get; }
    string EvotingOpeningHoursTextDe { get; }
    string EvotingOpeningHoursTextFr { get; }
    string EvotingOpeningHoursTextIt { get; }
    string EvotingOpeningHoursTextRm { get; }
    string EvotingClosingHoursTextDe { get; }
    string EvotingClosingHoursTextFr { get; }
    string EvotingClosingHoursTextIt { get; }
    string EvotingClosingHoursTextRm { get; }
}
