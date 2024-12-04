namespace Impression.Bo.EvotingConfig.Register;

public class DomainOfInfluenceBo
{
    // Pour la gestion des annexes pour les impressions de Fribourg
    // il est nécessaire d'avoir l'identifiant du domaine d'influence afin
    // de mettre dans l'enveloppe les documents relatifs.
    // Auparavant on se basait sur le TypeDomaineDInfluence mais ce n'étais
    // pas assez précis.
    public string Id { get; set; }
    public string Type { get; set; }
}
