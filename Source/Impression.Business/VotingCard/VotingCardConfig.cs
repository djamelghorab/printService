using System.Collections.Generic;

namespace Impression.Business.VotingCard;

public class VotingCardConfig
{
    public XslFoPageBreakVoteElectionConfig XslFoPageBreakElectionConfig { get; set; }
    public XslFoPageBreakVoteElectionConfig XslFoPageBreakVoteConfig { get; set; }
    public bool ElectionLabelAccumulationStartZone { get; set; }
    public string EvotingIndicationFormatTextDe { get; set; }
    public string EvotingIndicationFormatTextFr { get; set; }
    public string EvotingIndicationFormatTextIt { get; set; }
    public string EvotingIndicationFormatTextRm { get; set; }
    public string EndDatePostalVoteFormatText { get; set; }
    public string EndDateEvoteIndicationFormatTextDe { get; set; }
    public string EndDateEvoteIndicationFormatTextFr { get; set; }
    public string EndDateEvoteIndicationFormatTextIt { get; set; }
    public string EndDateEvoteIndicationFormatTextRm { get; set; }
}

public class XslFoPageBreakVoteElectionConfig
{
    public bool WildCardAllSpecified { get; set; }
    public bool WildCardAllValue { get; set; }
    public Dictionary<string, bool> PageBreaksById { get; set; }
}