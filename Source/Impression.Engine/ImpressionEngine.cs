using Impression.Business.Supervisor;
using Impression.Engine.Commands.Utils;
using Impression.Engine.Data;
using Impression.Enums;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Impression.Engine;

public class ImpressionEngine
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(ImpressionEngine));

    private readonly BlockingCollection<WorkItem> _workQueue = new();
    private readonly ConcurrentDictionary<ItemTypeEnum, ICommand> _commands = new();
    private readonly AutoResetEvent _finished = new(false);
    private readonly CancellationTokenSource _cancellationTokenSource = new();
    private int _counter;
    private readonly ImpressionContextWrapper _contextWrapper;
    private readonly ISupervisor _supervisor;
    private readonly int _numberOfWorker;

    private event EventHandler<int> _queueEvent = delegate { };
    public event EventHandler<int> OnQueueEvent
    {
        add => _queueEvent += value;
        remove => _queueEvent -= value;
    }

    public ImpressionEngine(
        Dictionary<ItemTypeEnum, ICommand> commands,
        ImpressionContextWrapper contextWrapper,
        ISupervisor supervisor,
        int numberOfWorker)
    {
        foreach (var item in commands)
        {
            AddCommand(item.Key, item.Value);
        }

        _contextWrapper = contextWrapper;
        _supervisor = supervisor;
        _numberOfWorker = numberOfWorker;
    }

    private void AddCommand(ItemTypeEnum consume, ICommand command)
    {
        Logger.Debug("AddCommand [Consume: {0}]", consume);

        if (!_commands.TryAdd(consume, command))
        {
            string type1 = command.GetType().ToString();
            string type2 = _commands[consume].GetType().ToString();
            Logger.Error(ErrorEnum.ImpressionEngineAddCommandDuplicateConsumer, "Ctor [Consume: {0}, Type1: {1}, Type2: {2}]", consume, type1, type2);
        }
    }

    public void Start()
    {
        Logger.Info("Start Impression Engine");

        AddCommand(ItemTypeEnum.StopProcessing, new StopProcessingCommand(_workQueue, _finished));

        CheckIfCommandIsMissing();

        InitThreadPool();

        // Launch first command
        Produce(ItemTypeEnum.Init, _cancellationTokenSource.Token, null);

        _finished.WaitOne();
    }

    public void Stop()
    {
        Logger.Info("Stop Impression Engine");

        _contextWrapper.ResetInstance();
        _supervisor.Stop();
        if (!_cancellationTokenSource.IsCancellationRequested)
        {
            _cancellationTokenSource.Cancel();
        }
        _workQueue.CompleteAdding();
        while (_workQueue.Count > 0)
        {
            _workQueue.TryTake(out _);
            _queueEvent(this, _workQueue.Count);
        }

    }

    private void CheckIfCommandIsMissing()
    {
        var es = Enum.GetValues(typeof(ItemTypeEnum));
        foreach (ItemTypeEnum e in es)
        {
            // WaitForever don't have an associated command
            if (!_commands.ContainsKey(e) && e != ItemTypeEnum.WaitForever)
            {
                Logger.Error(ErrorEnum.ImpressionEngineAddCommandMissingConsumer, "Command missing [Consume: {0}]", e);
            }
        }
    }

    private void InitThreadPool()
    {
        Logger.Info("InitThreadPool [Number of worker: {0}]", _numberOfWorker);
        var tasks = new List<Task>();

        for (int i = 0; i < _numberOfWorker; i++)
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

                    _queueEvent(this, _workQueue.Count);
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

        if (!_commands.TryGetValue(workItem.ItemTypeEnum, out var command))
        {
            if (workItem.ItemTypeEnum != ItemTypeEnum.WaitForever)
            {
                Logger.Error(ErrorEnum.ImpressionEngineConsumeUnknownConsumer, "Consume [Type: {0}]", workItem.ItemTypeEnum);
            }
            return;
        }

        try
        {


            command.Consume(
                workItem.Value,
                (result, e) =>
                {

                    Produce(result, cancellationToken, e);
                },
                cancellationToken);
        }
        catch (Exception e)
        {
            Logger.Error(
                ErrorEnum.ImpressionEngineConsumeException,
                "ItemType : [{0}]",
                workItem.ItemTypeEnum.ToString());
            Logger.Error(ErrorEnum.ImpressionEngineConsumeException, e);
        }
    }

    private void Produce(ItemTypeEnum itemType, CancellationToken cancellationToken, ProduceData value)
    {
        int counter = Interlocked.Increment(ref _counter);

        Logger.Debug("Produce [Type: {0}]", itemType);
        Logger.Debug("Consume [Counter: {0}]", counter);

        var workItem = new WorkItem
        {
            ItemTypeEnum = itemType,
            Value = value
        };

        if (_workQueue.IsAddingCompleted)
        {
            Logger.Debug("Produce [IsAddingCompleted: {0}]", _workQueue.IsAddingCompleted);
            return;
        }

        _workQueue.Add(workItem, cancellationToken);
    }
}

