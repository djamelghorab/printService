using Impression.Business.EvotingPrint;
using Impression.Engine.Data;
using Impression.Enums;
using System;
using System.Threading;

namespace Impression.Engine.Commands;

public class ProcessInputEvotingPrintCommand : ICommand
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(ProcessInputEvotingPrintCommand));

    private readonly ImpressionContext _impressionContext;
    private readonly EvotingPrintReader _evotingPrintReader;
    private readonly EvotingPrintTransformer _evotingPrintTransformer;

    public ProcessInputEvotingPrintCommand(
        ImpressionContext impressionContext,
        EvotingPrintReader evotingPrintReader,
        EvotingPrintTransformer evotingPrintTransformer)
    {
        _impressionContext = impressionContext;
        _evotingPrintReader = evotingPrintReader;
        _evotingPrintTransformer = evotingPrintTransformer;
    }

    public void Consume(ProduceData data, Action<ItemTypeEnum, ProduceData> produce, CancellationToken cancellationToken)
    {
        string evotingPrintFile = (string)data.Data;

        Logger.Info("Read [File: {0}]", evotingPrintFile);
        var votingCardList = _evotingPrintReader.Read(evotingPrintFile);
        if (votingCardList == null)
        {
            Logger.Error(
                ErrorEnum.ProcessInputEvotingPrintCommandReadReturnNull,
                "NullContent [File: {0}]", evotingPrintFile);

            return;
        }

        Logger.Info("Transform [ContestIdentification: {0}]", votingCardList.contest.contestIdentification);
        var evotingPrint = _evotingPrintTransformer.Transform(votingCardList);
        if (evotingPrint.VotingCards.Count == 0)
        {
            Logger.Error(
                ErrorEnum.ProcessInputEvotingPrintCommandTransformReturnEmpty,
                "Evoting-print could not be processed. No voting card found.");
            return;
        }

        Logger.Info("Index [ContestIdentification: {0}]", votingCardList.contest.contestIdentification);
        var index = new CodeIndex();
        index.AddEvotingPrint(evotingPrint);
        if (index.IsEmpty())
        {
            Logger.Error(
                ErrorEnum.ProcessInputEvotingPrintCommandIndexReturnEmpty,
                "Index is empty.");
            return;
        }

        Logger.Info("Assign index to global context [ContestIdentification: {0}]", votingCardList.contest.contestIdentification);
        _impressionContext.CodeIndex = index;

        produce(ItemTypeEnum.InputEvotingPrintProcessed, data);
    }
}
