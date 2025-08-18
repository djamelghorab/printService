// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.EvotingConfig.Register;
using Impression.Bo.VotingCard.Interfaces;
using System.Collections.Generic;

namespace Impression.Bo.VotingCard;

public class Election : IVoteElection
{
    public TypeOfElection TypeOfElection { get; set; }
    public CenteredType CenteredType { get; set; }
    public int Accumulation { get; set; }
    public string ElectionIdentification { get; set; }
    public LanguageLabels ElectionDescription { get; set; }
    public LanguageLabels ElectionDescriptionShort { get; set; }
    public DomainOfInfluenceBo DomainOfInfluence { get; set; }
    public bool PageBreak { get; set; }
    public List<ElectoralList> Lists { get; set; }
    public int Position { get; set; }
}
