using Impression.Engine.Data;
using System;
using System.Collections.Concurrent;
using System.Threading;

namespace Impression.Engine.Commands.Utils;

public class StopProcessingCommand : ICommand
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(StopProcessingCommand));

    private readonly BlockingCollection<WorkItem> _workQueue;
    private readonly AutoResetEvent _finished;

    public StopProcessingCommand(BlockingCollection<WorkItem> workQueue, AutoResetEvent finished)
    {
        _workQueue = workQueue;
        _finished = finished;
    }

    public void Consume(ProduceData data, Action<ItemTypeEnum, ProduceData> produce, CancellationToken cancellationToken)
    {
        Logger.Info("StopProcessing");
        _workQueue.CompleteAdding();
        Thread.Sleep(1000);
        _finished.Set();
    }
}
