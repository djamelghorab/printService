// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Business.EvotingConfig;
using Impression.Business.EvotingConfig.Register;
using Impression.Business.Supervisor;
using Impression.Engine.Data;
using Impression.Generated.EvotingConfig.V60;
using System.Threading;

namespace Impression.Engine.Commands;

public class ReadInputVotersCommand : ICommand
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(ReadInputVotersCommand));

    private readonly EvotingConfigReader<configuration> _evotingConfigReader;
    private readonly VotersTransformer _votersTransformer;
    private readonly VcpsContext _vcpsContext;
    private readonly IStateSupervisor _stateSupervisor;
    private readonly object _lock = new();

    public ReadInputVotersCommand(
        EvotingConfigReader<configuration> evotingConfigReader,
        VotersTransformer votersTransformer,
        VcpsContext vcpsContext,
        IStateSupervisor stateSupervisor)
    {
        _evotingConfigReader = evotingConfigReader;
        _votersTransformer = votersTransformer;
        _vcpsContext = vcpsContext;
        _stateSupervisor = stateSupervisor;
    }

    public void Consume(ProducedData inputData, IProducer producer, CancellationToken cancellationToken)
    {
        string file = inputData.SourceId;

        Logger.Info("Read [{0}]", file);
        var evotingConfigFile = _evotingConfigReader.Read(file);

        if (cancellationToken.IsCancellationRequested)
        {
            return;
        }

        Logger.Info("Transform [Filename: {0}]", evotingConfigFile.FileName);
        var voters = _votersTransformer.Transform(evotingConfigFile);
        Logger.Info("Transform [Count: {0}]", voters.Count);

        if (voters.Count > 0)
        {
            lock (_lock)
            {
                _vcpsContext.EvotingConfigFileCounter++;
            }
        }

        _stateSupervisor.Read(file, cancellationToken);

        foreach (var voter in voters)
        {
            if (cancellationToken.IsCancellationRequested)
            {
                return;
            }

            Logger.Info("Add [Voter id: {0}]", voter.VoterIdentification);
            _vcpsContext.Voters.Add(voter);

            var outputData = new ProducedData(inputData.SourceId, voter);
            producer.Produce<ProcessDataCommand>(outputData);
        }
    }
}
