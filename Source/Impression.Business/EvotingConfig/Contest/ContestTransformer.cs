// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.EvotingConfig.Contest;
using Impression.Business.EvotingConfig.Authorizations;
using Impression.Business.EvotingConfig.Elections;
using Impression.Business.EvotingConfig.Votes;
using Impression.Contract;
using Impression.Enums;
using Impression.Generated.EvotingConfig.V60;

namespace Impression.Business.EvotingConfig.Contest;

public class ContestTransformer
{
    private readonly VotesTransformer _votesTransformer;
    private readonly ElectionsTransformer _electionsTransformer;
    private readonly AuthorizationsTransformer _authorizationsTransformer;

    public ContestTransformer(
        VotesTransformer votesTransformer,
        ElectionsTransformer electionsTransformer,
        AuthorizationsTransformer authorizationsTransformer)
    {
        _votesTransformer = votesTransformer;
        _electionsTransformer = electionsTransformer;
        _authorizationsTransformer = authorizationsTransformer;
    }

    public ContestBo Transform(configuration configuration)
    {
        Ensure.IsNotNull(configuration, Error.ContestDisTransformerTransformConfigurationNull);

        var contestDate = configuration.contest.contestDate;
        string contestIdentification = configuration.contest.contestIdentification;

        var questions = _votesTransformer.Transform(contestIdentification, configuration.contest.voteInformation);
        var elections = _electionsTransformer.Transform(contestIdentification, configuration.contest.electionGroupBallot);
        var authorizations = _authorizationsTransformer.Transform(configuration.authorizations);

        var contest = new ContestBo
        {
            Date = contestDate,
            ContestIdentification = contestIdentification,
            Questions = questions,
            Elections = elections,
            Authorizations = authorizations
        };

        return contest;
    }
}
