// (c) Copyright 2025 Swiss Post Ltd.

using System.Collections.Generic;

namespace Impression.Bo.EvotingPrint;

public class VotingCardCodeBo
{
    public string VoterIdentification { get; set; }
    public string VotingCardId { get; set; }
    public string StartVotingKey { get; set; }
    public string BallotCastingKey { get; set; }
    public string VoteCastReturnCode { get; set; }
    public List<CodeIdentifierBo> CodeIdentifiers { get; set; }
}

