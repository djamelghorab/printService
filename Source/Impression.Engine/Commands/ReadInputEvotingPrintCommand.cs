// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Business.EvotingPrint;
using Impression.Engine.Commands.Utils;
using Impression.Engine.Data;
using Impression.Enums;
using System.Threading;

namespace Impression.Engine.Commands;

public class ReadInputEvotingPrintCommand : ICommand
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(ReadInputEvotingPrintCommand));

    private readonly VcpsContext _vcpsContext;
    private readonly EvotingPrintReader _evotingPrintReader;
    private readonly EvotingPrintTransformer _evotingPrintTransformer;

    public ReadInputEvotingPrintCommand(
        VcpsContext vcpsContext,
        EvotingPrintReader evotingPrintReader,
        EvotingPrintTransformer evotingPrintTransformer)
    {
        _vcpsContext = vcpsContext;
        _evotingPrintReader = evotingPrintReader;
        _evotingPrintTransformer = evotingPrintTransformer;
    }

    public void Consume(ProducedData inputData, IProducer producer, CancellationToken cancellationToken)
    {
        string evotingPrintFile = (string)inputData.Data;

        Logger.Info("Read [File: {0}]", evotingPrintFile);
        var votingCardList = _evotingPrintReader.Read(evotingPrintFile);
        if (votingCardList == null)
        {
            Logger.Error(
                Error.ProcessInputEvotingPrintCommandReadReturnNull,
                "NullContent [File: {0}]", evotingPrintFile);

            return;
        }

        if (cancellationToken.IsCancellationRequested)
        {
            return;
        }

        Logger.Info("Transform [ContestIdentification: {0}]", votingCardList.contest.contestIdentification);
        var evotingPrint = _evotingPrintTransformer.Transform(votingCardList);
        if (evotingPrint.VotingCards.Count == 0)
        {
            Logger.Error(
                Error.ProcessInputEvotingPrintCommandTransformReturnEmpty,
                "Evoting-print could not be processed. No voting card found.");
            return;
        }

        if (cancellationToken.IsCancellationRequested)
        {
            return;
        }

        Logger.Info("Index [ContestIdentification: {0}]", votingCardList.contest.contestIdentification);
        var codeIndex = new CodeIndex();
        codeIndex.AddEvotingPrint(evotingPrint);
        if (codeIndex.IsEmpty())
        {
            Logger.Error(
                Error.ProcessInputEvotingPrintCommandIndexReturnEmpty,
                "Index is empty.");
            return;
        }

        Logger.Info("Assign index to global context [ContestIdentification: {0}]", votingCardList.contest.contestIdentification);
        _vcpsContext.CodeIndex = codeIndex;

        producer.Produce<SynchroniseContextCommand>(inputData);
    }
}
