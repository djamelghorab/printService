// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.VotingCard;
using System.Collections.Generic;

namespace Impression.Business.VotingCard;

public class VotingCardConfig
{
    public XslFoPageBreakVoteElectionConfig XslFoPageBreakElectionConfig { get; set; }
    public XslFoPageBreakVoteElectionConfig XslFoPageBreakVoteConfig { get; set; }
    public LanguageLabels EvotingInstructionsText { get; set; }
    public LanguageLabels EvotingOpeningHoursText { get; set; }
    public LanguageLabels EvotingClosingHoursText { get; set; }
    public string EndDatePostalVoteFormatText { get; set; }
}

public class XslFoPageBreakVoteElectionConfig
{
    public bool WildCardAllSpecified { get; set; }
    public bool WildCardAllValue { get; set; }
    public Dictionary<string, bool> PageBreaksById { get; set; }
}