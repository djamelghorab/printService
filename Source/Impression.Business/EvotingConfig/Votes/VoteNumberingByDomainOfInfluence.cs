// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.EvotingConfig.Contest;
using System.Collections.Generic;
using System.Linq;

namespace Impression.Business.EvotingConfig.Votes;

public class VoteNumberingByDomainOfInfluence : IVoteNumbering
{
    private readonly bool _active;

    public VoteNumberingByDomainOfInfluence(bool active)
    {
        _active = active;
    }
    public void Renumbering(IEnumerable<QuestionBo> questions)
    {
        if (!_active)
        {
            return;
        }

        if (questions == null || !questions.Any())
        {
            return;
        }

        // Linq's GroupBy does not change the order of the collection, which is exactly what we want to preserve.
        var questionsByDomainOfInfluence = questions.GroupBy(votation => votation.DomainOfInfluence);

        foreach (var questionByDomainOfInfluence in questionsByDomainOfInfluence)
        {
            int i = 1;
            int previousPosition = questionByDomainOfInfluence.First().Position;

            foreach (var question in questionByDomainOfInfluence)
            {
                if (question.Position != previousPosition)
                {
                    previousPosition = question.Position;
                    i++;
                }

                question.Position = i;
            }
        }
    }
}
