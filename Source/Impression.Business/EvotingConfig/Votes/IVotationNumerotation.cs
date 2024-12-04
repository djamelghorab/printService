using Impression.Bo.EvotingConfig.Contest;
using System.Collections.Generic;

namespace Impression.Business.EvotingConfig.Votes;

public interface IVotationNumerotation
{
    void Renumerotation(IEnumerable<VoteBo> votations);
}
