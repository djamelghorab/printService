using Impression.Engine.Data;
using System;
using System.IO;
using System.Threading;

namespace Impression.Engine.Commands.Utils;

public class XslfoWatcherCommand : ICommand, IDisposable
{
    private readonly FileSystemWatcher _watcher = new();
    private readonly string _produceData;

    public XslfoWatcherCommand(string dir, string data)
    {
        _produceData = data;
        _watcher = new FileSystemWatcher
        {
            Path = dir,
            Filter = "*.*",
            NotifyFilter = NotifyFilters.LastWrite
        };
    }

    public void Consume(ProduceData data, Action<ItemTypeEnum, ProduceData> produce, CancellationToken cancellationToken)
    {
        var lastChanged = DateTime.Now;

        _watcher.Changed += (s, e) =>
        {
            if (DateTime.Now - lastChanged > TimeSpan.FromSeconds(5))
            {
                lastChanged = DateTime.Now;

                var producedata = new ProduceData(data.SourceId, _produceData);

                produce(ItemTypeEnum.ConfigurationGravityDir, producedata);
            }
        };

        _watcher.EnableRaisingEvents = true;
        produce(ItemTypeEnum.WaitForever, null);
    }

    public void Dispose()
    {
        _watcher?.Dispose();
    }
}