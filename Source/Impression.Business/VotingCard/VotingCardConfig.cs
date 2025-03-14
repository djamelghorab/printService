using System.Collections.Generic;

namespace Impression.Business.VotingCard;

public class VotingCardConfig
{
    public XslFoPageBreakVoteElectionConfig XslFoPageBreakElectionConfig { get; set; }
    public XslFoPageBreakVoteElectionConfig XslFoPageBreakVoteConfig { get; set; }
    public bool ElectionLabelAccumulationStartZone { get; set; }
    public string EvotingInstructionsTextDe { get; set; }
    public string EvotingInstructionsTextFr { get; set; }
    public string EvotingInstructionsTextIt { get; set; }
    public string EvotingInstructionsTextRm { get; set; }
    public string EndDatePostalVoteFormatText { get; set; }
    public string EvotingOpeningHoursTextDe { get; set; }
    public string EvotingOpeningHoursTextFr { get; set; }
    public string EvotingOpeningHoursTextIt { get; set; }
    public string EvotingOpeningHoursTextRm { get; set; }
}

public class XslFoPageBreakVoteElectionConfig
{
    public bool WildCardAllSpecified { get; set; }
    public bool WildCardAllValue { get; set; }
    public Dictionary<string, bool> PageBreaksById { get; set; }
}