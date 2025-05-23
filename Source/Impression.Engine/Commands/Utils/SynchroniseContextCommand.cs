// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Engine.Data;
using System.Threading;

namespace Impression.Engine.Commands.Utils;

/// <summary>
/// Command that synchronizes the application context and moves to the next processing step when ready.
/// </summary>
public class SynchroniseContextCommand : ICommand
{
    private readonly VcpsContext _vcpsContext;

    /// <summary>
    /// Initializes a new instance of the SynchroniseContextCommand class.
    /// </summary>
    public SynchroniseContextCommand(VcpsContext vcpsContext)
    {
        _vcpsContext = vcpsContext;
    }

    /// <summary>
    /// Synchronizes the application context by ensuring configuration files are ready and producing ReadInputVotersCommand for each unprocessed file.
    /// </summary>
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
