using Impression.CantonConfiguration.Interfaces;
using Impression.Engine.Data;
using System;
using System.IO;
using System.Threading;

namespace Impression.Engine.Commands.Utils;

public class MonitorXslFileChangesCommand : ICommand
{
    private readonly FileSystemWatcher _fileSystemWatcher = new();
    private readonly IApplicationConfig _applicationConfig;
    private readonly VcpsContext _vcpsContext;
    private readonly string _contestDir;

    public MonitorXslFileChangesCommand(IApplicationConfig applicationConfig, IDirectoryConfig directoryConfig, VcpsContext vcpsContext)
    {
        _applicationConfig = applicationConfig;

        if (!_applicationConfig.Debug)
        {
            return;
        }

        _vcpsContext = vcpsContext;
        _contestDir = directoryConfig.ContestDir;
        _fileSystemWatcher = new FileSystemWatcher
        {
            Path = applicationConfig.EngineWatchDir,
            Filter = "*.*",
            NotifyFilter = NotifyFilters.LastWrite
        };
    }

    public void Consume(ProducedData inputData, IProducer producer, CancellationToken cancellationToken)
    {
        if (!_applicationConfig.Debug)
        {
            return;
        }

        var lastChanged = DateTime.UtcNow;

        _fileSystemWatcher.Changed += (s, e) =>
        {
            if (DateTime.UtcNow - lastChanged > TimeSpan.FromSeconds(5))
            {
                lastChanged = DateTime.UtcNow;

                foreach (var entry in _vcpsContext.EvotingConfigFilesReadyToProcess)
                {
                    _vcpsContext.EvotingConfigFilesReadyToProcess.TryUpdate(entry.Key, false, true);
                }

                var outputData = new ProducedData(inputData.SourceId, _contestDir);
                producer.Produce<VerifySignatureEvotingConfigCommand>(outputData);
            }
        };

        _fileSystemWatcher.EnableRaisingEvents = true;
    }
}