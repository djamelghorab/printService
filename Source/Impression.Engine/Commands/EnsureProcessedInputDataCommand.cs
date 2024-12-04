using Impression.Engine.Data;
using System;
using System.Threading;

namespace Impression.Engine.Commands;

public class EnsureProcessedInputDataCommand : ICommand
{
    private readonly ImpressionContext _context;

    public EnsureProcessedInputDataCommand(ImpressionContext context)
    {
        _context = context;
    }

    public void Consume(ProduceData data, Action<ItemTypeEnum, ProduceData> produce, CancellationToken cancellationToken)
    {
        if (_context.CodeIndex == null
            || _context.Contest == null
            || _context.Communes == null
            || _context.IndexRecord == null
            || _context.CarteVoteConfig == null
            || _context.EvotingConfigFilesRead == null)
        {
            return;
        }

        foreach (var voterFile in _context.EvotingConfigFilesRead)
        {
            if (!voterFile.Value)
            {
                return;
            }
        }

        foreach (var voterFilesReadyToProcess in _context.EvotingConfigFilesReadyToProcess)
        {
            if (voterFilesReadyToProcess.Value)
            {
                return;
            }

            _context.EvotingConfigFilesReadyToProcess.TryUpdate(voterFilesReadyToProcess.Key, true, false);
            var producedata = new ProduceData(voterFilesReadyToProcess.Key, null);
            produce(ItemTypeEnum.ProcessInputVoter, producedata);
        }
    }
}
