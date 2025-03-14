// (c) Copyright 2025 Swiss Post Ltd.

using Impression.CantonConfiguration.Interfaces;
using Impression.Engine.Data;
using System;
using System.IO;
using System.Threading;

namespace Impression.Engine.Commands.Utils;

public class MonitorXslFileChangesCommand : ICommand
{
    private readonly FileSystemWatcher _xslLayoutWatcher;
    private readonly FileSystemWatcher _xslWidgetWatcher;
    private readonly IApplicationConfig _applicationConfig;
    private readonly VcpsContext _vcpsContext;
    private readonly string _contestDir;
    private DateTime _lastChange;
    private readonly int _minimumTimeBetweenChanges = 5;

    public MonitorXslFileChangesCommand(
        IApplicationConfig applicationConfig,
        IDirectoryConfig directoryConfig,
        VcpsContext vcpsContext)
    {
        _applicationConfig = applicationConfig;

        if (!_applicationConfig.Debug)
        {
            return;
        }

        _vcpsContext = vcpsContext;
        _contestDir = directoryConfig.ContestDir;
        _xslLayoutWatcher = new FileSystemWatcher
        {
            Path = directoryConfig.XslDir,
            Filter = "*.*",
            NotifyFilter = NotifyFilters.LastWrite
        };
        _xslWidgetWatcher = new FileSystemWatcher
        {
            Path = directoryConfig.XslWidgetDir,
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

        _lastChange = DateTime.UtcNow;

        _xslLayoutWatcher.Changed += (s, e) =>
        {
            AutomaticallyRelaunchDataset(inputData, producer);
        };

        _xslWidgetWatcher.Changed += (s, e) =>
        {
            AutomaticallyRelaunchDataset(inputData, producer);
        };

        _xslLayoutWatcher.EnableRaisingEvents = true;
        _xslWidgetWatcher.EnableRaisingEvents = true;
    }

    private void AutomaticallyRelaunchDataset(ProducedData inputData, IProducer producer)
    {
        if (DateTime.UtcNow - _lastChange > TimeSpan.FromSeconds(_minimumTimeBetweenChanges))
        {
            _lastChange = DateTime.UtcNow;

            foreach (var entry in _vcpsContext.EvotingConfigFilesReadyToProcess)
            {
                _vcpsContext.EvotingConfigFilesReadyToProcess.TryUpdate(entry.Key, false, true);
            }

            var outputData = new ProducedData(inputData.SourceId, _contestDir);
            producer.Produce<VerifySignatureEvotingConfigCommand>(outputData);
        }
    }
}