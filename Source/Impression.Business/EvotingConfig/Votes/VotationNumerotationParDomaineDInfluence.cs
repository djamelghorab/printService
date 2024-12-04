using Impression.Bo.EvotingConfig.Contest;
using System.Collections.Generic;
using System.Linq;

namespace Impression.Business.EvotingConfig.Votes;

public class VotationNumerotationParDomaineDInfluence : IVotationNumerotation
{
    private readonly bool _active;

    public VotationNumerotationParDomaineDInfluence(bool active)
    {
        _active = active;
    }
    public void Renumerotation(IEnumerable<VoteBo> votations)
    {
        if (!_active)
        {
            return;
        }

        if (votations == null || !votations.Any())
        {
            return;
        }

        //Le GroupBy de Linq ne modifie pas l'ordre de la collection, ce que l'on souhaite justement éviter.
        var votationsByDomaineDInfluences = votations.GroupBy(votation => votation.DomaineDInfluence);

        foreach (var votationsByDomaineDInfluence in votationsByDomaineDInfluences)
        {
            int i = 1;
            int oldI = votationsByDomaineDInfluence.First().NoObjet;

            foreach (var votation in votationsByDomaineDInfluence)
            {
                if (votation.NoObjet != oldI)
                {
                    oldI = votation.NoObjet;
                    i++;
                }

                votation.NoObjet = i;
            }
        }
    }
}
