using Impression.Business.EvotingConfig;
using Impression.Business.EvotingConfig.Contest;
using Impression.Business.EvotingConfig.Votes;
using Impression.Engine.Data;
using Impression.Generated.EvotingConfig.V60;
using System;
using System.Threading;

namespace Impression.Engine.Commands;

public class ProcessInputContestCommand<T> : ICommand
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(ProcessInputContestCommand<T>));

    private readonly EvotingConfigReader<configuration> _configurationGravityReader;
    private readonly ContestTransformer _scrutinGravityTransformer;
    private readonly IVotationNumerotation _votationNumerotation;
    private readonly BallotQuestionFormatter _ballotQuestionFormatter;
    private readonly ImpressionContext _ctx;

    public ProcessInputContestCommand(
        EvotingConfigReader<configuration> configurationGravityReader,
        ContestTransformer scrutinGravityTransformer,
        IVotationNumerotation votationNumerotation,
        BallotQuestionFormatter ballotQuestionFormatter,
        ImpressionContext ctx)
    {
        _configurationGravityReader = configurationGravityReader;
        _scrutinGravityTransformer = scrutinGravityTransformer;
        _votationNumerotation = votationNumerotation;
        _ballotQuestionFormatter = ballotQuestionFormatter;
        _ctx = ctx;
    }

    public void Consume(ProduceData data, Action<ItemTypeEnum, ProduceData> produce, CancellationToken cancellationToken)
    {
        string file = data.SourceId;

        Logger.Info("Read [{0}]", file);
        var evotingConfig = _configurationGravityReader.Read(file);

        Logger.Info("Transform [{0}]", evotingConfig.configuration.contest.contestIdentification);
        var contest = _scrutinGravityTransformer.Transform(evotingConfig.configuration);

        if (contest == null)
        {
            Logger.Info("Missing definition");
        }

        Logger.Info("Renumerotation");
        _votationNumerotation.Renumerotation(contest.Votations);

        Logger.Info("Transform");
        _ballotQuestionFormatter.Transform(contest);

        _ctx.AddOrUpdateContest(contest, (alreadyadded) =>
        {
            if (alreadyadded.Elections == null)
            {
                alreadyadded.Elections = contest.Elections;
            }

            if (alreadyadded.Votations == null)
            {
                alreadyadded.Votations = contest.Votations;
            }

            return alreadyadded;
        });

        produce(ItemTypeEnum.InputContestProcessed, new ProduceData(data.SourceId, contest));
    }
}
