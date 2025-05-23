// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Configuration.Interfaces;
using Impression.Engine.Data;
using System;
using System.IO;
using System.Threading;

namespace Impression.Engine.Commands.Utils;

/// <summary>
/// Command that monitors XSL layout and widget files for any changes during debug mode.
/// If changes are detected, it automatically triggers the re-verification of e-voting configuration files.
/// </summary>
public class MonitorXslFileChangesCommand : ICommand
{
    private readonly FileSystemWatcher _xslLayoutWatcher;
    private readonly FileSystemWatcher _xslWidgetWatcher;
    private readonly IApplicationConfig _applicationConfig;
    private readonly VcpsContext _vcpsContext;
    private readonly string _contestDir;
    private DateTime _lastChange;
    private readonly int _minimumTimeBetweenChanges = 5;

    /// <summary>
    /// Initializes a new instance of the MonitorXslFileChangesCommand class.
    /// Sets up file watchers on XSL layout and widget directories if application is in Debug mode.
    /// </summary>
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

    /// <summary>
    /// Starts the monitoring process by subscribing to file change events.
    /// If changes occur, triggers a dataset relaunch by verifying the e-voting configuration files.
    /// </summary>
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

    /// <summary>
    /// Relaunches the dataset verification process if a change is detected,
    /// but only if a minimum interval has passed since the last detected change.
    /// </summary>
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