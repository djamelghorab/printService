// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Engine.Data;
using System.Collections.Concurrent;
using System.Threading;

namespace Impression.Engine.Commands.Utils;

/// <summary>
/// Command that stops the processing pipeline by completing the work queue and signaling completion.
/// </summary>
public class StopProcessingCommand : ICommand
{
    private readonly BlockingCollection<WorkItem> _workQueue;
    private readonly AutoResetEvent _finished;

    /// <summary>
    /// Initializes a new instance of the StopProcessingCommand class.
    /// </summary>
    public StopProcessingCommand(BlockingCollection<WorkItem> workQueue, AutoResetEvent finished)
    {
        _workQueue = workQueue;
        _finished = finished;
    }

    /// <summary>
    /// Completes the work queue and signals that processing has finished.
    /// </summary>
    public void Consume(ProducedData inputData, IProducer producer, CancellationToken cancellationToken)
    {
        _workQueue.CompleteAdding();
        Thread.Sleep(1000);
        _finished.Set();
    }
}
