using Impression.Business.EvotingConfig;
using Impression.Business.EvotingConfig.Register;
using Impression.Business.Supervisor;
using Impression.Engine.Data;
using Impression.Generated.EvotingConfig.V60;
using System;
using System.Threading;

namespace Impression.Engine.Commands;

public class ProcessInputVoterCommand<T> : ICommand
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(ProcessInputVoterCommand<T>));

    private readonly EvotingConfigReader<configuration> _configurationGravityReader;
    private readonly VotersTransformer _electeurGravityTransformerCommand;
    private readonly ImpressionContext _ctx;
    private readonly ISupervisor _supervisor;

    public ProcessInputVoterCommand(
        EvotingConfigReader<configuration> configurationGravityReader,
        VotersTransformer electeurGravityTransformerCommand,
        ImpressionContext ctx,
        ISupervisor supervisor)
    {
        _configurationGravityReader = configurationGravityReader;
        _electeurGravityTransformerCommand = electeurGravityTransformerCommand;
        _ctx = ctx;
        _supervisor = supervisor;
    }

    public void Consume(ProduceData data, Action<ItemTypeEnum, ProduceData> produce, CancellationToken cancellationToken)
    {
        string file = data.SourceId;

        Logger.Info("Read [{0}]", file);
        var evotingConfigFile = _configurationGravityReader.Read(file);
        var configurationFile = evotingConfigFile;

        Logger.Info("Transform [Filename: {0}]", configurationFile.FileName);
        var electFile = _electeurGravityTransformerCommand.Transform(configurationFile);
        Logger.Info("Transform [Count: {0}]", electFile.Count);

        if (electFile.Count > 0)
        {
            Interlocked.Increment(ref _ctx.EvotingConfigFileCounter);
        }

        _supervisor.Read(file, cancellationToken);

        foreach (var voter in electFile)
        {
            Logger.Info("Add [Voter id: {0}]", voter.VoterIdentification);
            _ctx.Voters.Add(voter);

            var producedata = new ProduceData(data.SourceId, voter);
            produce(ItemTypeEnum.InputVoterProcessed, producedata);
        }
    }
}
