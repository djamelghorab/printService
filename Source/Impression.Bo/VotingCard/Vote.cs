// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.EvotingConfig.Register;
using System.Collections.Generic;

namespace Impression.Bo.VotingCard;

public class Vote
{
    public string Identification { get; set; }
    public LanguageLabels Description { get; set; }

    // Nous modifions la manière d'identifier les domaines d'influence
    // en utilisant directement l'objet DomaineDInfluence qui contient 
    // lui-même l'identifiant et le type de domaine d'influence.
    // On utilisera notamment le domaine d'influence pour gérer les informations
    // des annexes contenues dans le code OMR.
    public DomainOfInfluenceBo DomainOfInfluence { get; set; }
    public bool HasInitiativeOrCounterProposal { get; set; }
    public List<Question> Questions { get; set; }
    public bool PageBreak { get; set; }
}
