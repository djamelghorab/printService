// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.EvotingConfig.Register;
using Impression.Bo.VotingCard.Interfaces;
using System.Collections.Generic;

namespace Impression.Bo.VotingCard;

public class Vote : IVoteElection
{
    public string Identification { get; set; }
    public LanguageLabels Description { get; set; }
    public DomainOfInfluenceBo DomainOfInfluence { get; set; }
    public bool HasInitiativeOrCounterProposal { get; set; }
    public List<Question> Questions { get; set; }
    public bool PageBreak { get; set; }
    public int Position { get; set; }
}
