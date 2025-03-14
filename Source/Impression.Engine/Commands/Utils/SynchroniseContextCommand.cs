// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Engine.Data;
using System.Threading;

namespace Impression.Engine.Commands.Utils;

public class SynchroniseContextCommand : ICommand
{
    private readonly VcpsContext _vcpsContext;

    public SynchroniseContextCommand(VcpsContext vcpsContext)
    {
        _vcpsContext = vcpsContext;
    }

    public void Consume(ProducedData inputData, IProducer producer, CancellationToken cancellationToken)
    {
        if (_vcpsContext.CodeIndex == null
            || _vcpsContext.Contest == null
            || _vcpsContext.Municipalities == null
            || _vcpsContext.IndexRecord == null
            || _vcpsContext.VotingCardConfig == null
            || _vcpsContext.EvotingConfigFilesRead == null)
        {
            return;
        }

        foreach (var evotingConfigFile in _vcpsContext.EvotingConfigFilesRead)
        {
            if (!evotingConfigFile.Value)
            {
                return;
            }
        }

        foreach (var evotingConfigFileReadyToProcess in _vcpsContext.EvotingConfigFilesReadyToProcess)
        {
            if (evotingConfigFileReadyToProcess.Value)
            {
                return;
            }

            _vcpsContext.EvotingConfigFilesReadyToProcess.TryUpdate(evotingConfigFileReadyToProcess.Key, true, false);
            var outputData = new ProducedData(evotingConfigFileReadyToProcess.Key, null);
            producer.Produce<ReadInputVotersCommand>(outputData);
        }
    }
}
