// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Engine.Data;
using System.Collections.Concurrent;
using System.Threading;

namespace Impression.Engine.Commands.Utils;

public class StopProcessingCommand : ICommand
{
    private readonly BlockingCollection<WorkItem> _workQueue;
    private readonly AutoResetEvent _finished;

    public StopProcessingCommand(BlockingCollection<WorkItem> workQueue, AutoResetEvent finished)
    {
        _workQueue = workQueue;
        _finished = finished;
    }

    public void Consume(ProducedData inputData, IProducer producer, CancellationToken cancellationToken)
    {
        _workQueue.CompleteAdding();
        Thread.Sleep(1000);
        _finished.Set();
    }
}
