using Impression.Bo.EvotingConfig.Register;
using System.Collections.Generic;

namespace Impression.Bo.CarteVote;

public class GroupeVotation
{
    public string VoteIdentification { get; set; }
    public LanguageLabels VoteDescription { get; set; }

    // Nous modifions la manière d'identifier les domaines d'influence
    // en utilisant directement l'objet DomaineDInfluence qui contient 
    // lui-même l'identifiant et le type de domaine d'influence.
    // On utilisera notamment le domaine d'influence pour gérer les informations
    // des annexes contenues dans le code OMR.
    public DomainOfInfluenceBo DomaineDInfluence { get; set; }
    public bool InitiativeContreProjet { get; set; }
    public List<Votation> Votation { get; set; }
    public bool PageBreak { get; set; }
}
