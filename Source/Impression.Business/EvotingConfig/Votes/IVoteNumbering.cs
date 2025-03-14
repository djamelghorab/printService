// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.EvotingConfig.Contest;
using System.Collections.Generic;

namespace Impression.Business.EvotingConfig.Votes;

public interface IVoteNumbering
{
    void Renumbering(IEnumerable<QuestionBo> questions);
}
