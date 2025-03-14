// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Business.EvotingConfig;
using Impression.Business.EvotingConfig.Contest;
using Impression.Business.EvotingConfig.Votes;
using Impression.Engine.Commands.Utils;
using Impression.Engine.Data;
using Impression.Enums;
using Impression.Generated.EvotingConfig.V60;
using System.Threading;

namespace Impression.Engine.Commands;

public class ReadInputEvotingConfigCommand : ICommand
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(ReadInputEvotingConfigCommand));

    private readonly EvotingConfigReader<configuration> _evotingConfigReader;
    private readonly ContestTransformer _contestTransformer;
    private readonly IVoteNumbering _voteNumbering;
    private readonly BallotQuestionFormatter _ballotQuestionFormatter;
    private readonly VcpsContext _vcpsContext;

    public ReadInputEvotingConfigCommand(
        EvotingConfigReader<configuration> evotingConfigReader,
        ContestTransformer contestTransformer,
        IVoteNumbering voteNumbering,
        BallotQuestionFormatter ballotQuestionFormatter,
        VcpsContext vcpsContext)
    {
        _evotingConfigReader = evotingConfigReader;
        _contestTransformer = contestTransformer;
        _voteNumbering = voteNumbering;
        _ballotQuestionFormatter = ballotQuestionFormatter;
        _vcpsContext = vcpsContext;
    }

    public void Consume(ProducedData inputData, IProducer producer, CancellationToken cancellationToken)
    {
        string file = inputData.SourceId;

        Logger.Info("Read [{0}]", file);
        var evotingConfig = _evotingConfigReader.Read(file);

        if (cancellationToken.IsCancellationRequested)
        {
            return;
        }

        Logger.Info("Transform [{0}]", evotingConfig.Configuration.contest.contestIdentification);
        var contest = _contestTransformer.Transform(evotingConfig.Configuration);

        if (contest == null)
        {
            Logger.Error(Error.ReadInputContestCommandContestIsNull, "Missing definition");
        }

        Logger.Info("Renumbering");
        _voteNumbering.Renumbering(contest.Questions);

        Logger.Info("Transform");
        _ballotQuestionFormatter.Transform(contest);

        if (cancellationToken.IsCancellationRequested)
        {
            return;
        }

        _vcpsContext.AddOrUpdateContest(contest, (alreadyAdded) =>
        {
            alreadyAdded.Elections ??= contest.Elections;
            alreadyAdded.Questions ??= contest.Questions;
            return alreadyAdded;
        });

        var outputData = new ProducedData(inputData.SourceId, contest);
        producer.Produce<SynchroniseContextCommand>(outputData);
    }
}
