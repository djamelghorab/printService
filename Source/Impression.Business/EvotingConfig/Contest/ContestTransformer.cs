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
    private readonly VotesTransformer _votationTransformer;
    private readonly ElectionsTransformer _electionTransformer;
    private readonly AuthorizationsTransformer _authorizationTransformer;

    public ContestTransformer(
        VotesTransformer votationTransformer,
        ElectionsTransformer electionTransformer,
        AuthorizationsTransformer authorizationTransformer)
    {
        _votationTransformer = votationTransformer;
        _electionTransformer = electionTransformer;
        _authorizationTransformer = authorizationTransformer;
    }

    public ContestBo Transform(configuration configuration)
    {
        Ensure.IsNotNull(configuration, ErrorEnum.ScrutinGravityTransformerTransformConfigurationNull);

        string scrutinDate = configuration.contest.contestDate.ToString("dd.MM.yyyy");
        string contestIdentification = configuration.contest.contestIdentification;

        var votations = _votationTransformer.Transform(contestIdentification, configuration.contest.voteInformation);
        var elections = _electionTransformer.Transform(contestIdentification, configuration.contest.electionGroupBallot);
        var authorizations = _authorizationTransformer.Transform(configuration.authorizations);

        var scrutin = new ContestBo
        {
            Date = scrutinDate,
            Numero = contestIdentification,
            Votations = votations,
            Elections = elections,
            Authorizations = authorizations
        };

        return scrutin;
    }
}
