// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Business.Supervisor;
using Impression.Engine.Commands;
using Impression.Engine.Commands.Utils;
using Impression.Engine.Data;
using Impression.Enums;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Impression.Engine;

public class VcpsEngine : IProducer
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(VcpsEngine));

    private readonly BlockingCollection<WorkItem> _workQueue = [];
    private readonly ConcurrentDictionary<Type, ICommand> _commands = new();
    private readonly AutoResetEvent _finished = new(false);
    private readonly CancellationTokenSource _cancellationTokenSource = new();
    private int _counter;
    private readonly VcpsContextWrapper _vcpsContextWrapper;
    private readonly IStateSupervisor _stateSupervisor;
    private readonly int _numberOfWorkers;

    private event EventHandler<int> QueueEvent = delegate { };
    public event EventHandler<int> OnQueueEvent
    {
        add => QueueEvent += value;
        remove => QueueEvent -= value;
    }

    public VcpsEngine(
        Dictionary<Type, ICommand> commands,
        VcpsContextWrapper vcpsContextWrapper,
        IStateSupervisor stateSupervisor,
        int numberOfWorkers)
    {
        _vcpsContextWrapper = vcpsContextWrapper;
        _stateSupervisor = stateSupervisor;
        _numberOfWorkers = numberOfWorkers;
        AddAndCheckDuplicateCommand(commands);
    }

    private void AddAndCheckDuplicateCommand(Dictionary<Type, ICommand> commands)
    {
        commands.TryAdd(typeof(StopProcessingCommand), new StopProcessingCommand(_workQueue, _finished));

        foreach (var entry in commands)
        {
            var commandType = entry.Key;
            var command = entry.Value;

            Logger.Debug("AddAndCheckDuplicateCommand [commandType: {0}]", commandType);

            if (!_commands.TryAdd(commandType, command))
            {
                Logger.Error(Error.VcpsEngineAddCommandDuplicateConsumer, "[commandType: {0}]", commandType);
            }
        }
    }

    public void Start()
    {
        Logger.Info("Start VCPS Engine");

        InitThreadPool();

        // Launch first command
        Produce<InitCommand>(null, _cancellationTokenSource.Token);

        _finished.WaitOne();
    }

    public void Stop()
    {
        Logger.Info("Stop VCPS Engine");

        _vcpsContextWrapper.ResetInstance();
        _stateSupervisor.Stop();

        if (!_cancellationTokenSource.IsCancellationRequested)
        {
            _cancellationTokenSource.Cancel();
        }

        _workQueue.CompleteAdding();

        while (_workQueue.Count > 0)
        {
            _workQueue.TryTake(out _);
            QueueEvent(this, _workQueue.Count);
        }

    }

    private void InitThreadPool()
    {
        Logger.Info("InitThreadPool [Number of worker: {0}]", _numberOfWorkers);
        var tasks = new List<Task>();

        for (int i = 0; i < _numberOfWorkers; i++)
        {
            var task = Task.Factory.StartNew(() =>
            {
                int threadId = Environment.CurrentManagedThreadId;

                foreach (var value in _workQueue.GetConsumingEnumerable())
                {
                    Consume(threadId, value, _cancellationTokenSource.Token);
                    int count = Interlocked.Decrement(ref _counter);

                    if (count == 0)
                    {
                        _finished.Set();
                        Logger.Debug("Thread [Counter: {0}]", count);
                    }

                    QueueEvent(this, _workQueue.Count);
                }
            }, _cancellationTokenSource.Token);

            tasks.Add(task);
        }

        Task.Factory.StartNew(() =>
        {
            Task.WaitAll(tasks.ToArray());
            _cancellationTokenSource.Dispose();
        });
    }


    private void Consume(int threadId, WorkItem workItem, CancellationToken cancellationToken)
    {
        Logger.Debug("Consume [ThreadId: {0}]", threadId);
        Logger.Debug("Consume [Counter: {0}]", _counter);

        if (!_commands.TryGetValue(workItem.CommandType, out var command))
        {
            Logger.Error(Error.VcpsEngineConsumeUnknownConsumer, "Consume [Type: {0}]", workItem.CommandType);
            return;
        }

        try
        {

            command.Consume(workItem.Data, this, cancellationToken);
        }
        catch (Exception e)
        {
            Logger.Error(
                Error.VcpsEngineConsumeException,
                "CommandType : [{0}]",
                workItem.CommandType.ToString());
            Logger.Error(Error.VcpsEngineConsumeException, e);
        }
    }

    public void Produce<TCommand>(string sourceId, object data) where TCommand : ICommand
    {
        Produce<TCommand>(new ProducedData(sourceId, data));
    }

    public void Produce<TCommand>(ProducedData data) where TCommand : ICommand
    {
        int counter = Interlocked.Increment(ref _counter);

        Logger.Debug("Produce [Type: {0}]", typeof(TCommand).ToString());
        Logger.Debug("Consume [Counter: {0}]", counter);

        var workItem = new WorkItem
        {
            CommandType = typeof(TCommand),
            Data = data
        };

        if (_workQueue.IsAddingCompleted)
        {
            Logger.Debug("Produce [IsAddingCompleted: {0}]", _workQueue.IsAddingCompleted);
            return;
        }

        _workQueue.Add(workItem, _cancellationTokenSource.Token);
    }
}

