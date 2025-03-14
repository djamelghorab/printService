// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Business.Supervisor;
using Impression.Business.Utils;
using Impression.CantonConfiguration;
using Impression.Engine;
using Impression.Engine.Commands;
using Impression.Engine.Commands.Utils;
using Impression.Enums;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;

namespace Impression.App;

public class Engine : IEngine
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IConfiguration _configuration;
    private readonly IStateSupervisor _stateSupervisor;
    private readonly ProgressManager _progressManager;

    private event Action<string, FileState> Progress;
    private event Action<ApplicationState> Running;
    public Engine(
        IServiceProvider serviceProvider,
        IConfiguration configuration,
        IStateSupervisor stateSupervisor,
        ProgressManager progressManager,
        Action<string, FileState> progress,
        Action<ApplicationState> running)
    {
        _serviceProvider = serviceProvider;
        _configuration = configuration;
        _stateSupervisor = stateSupervisor;
        _progressManager = progressManager;
        Progress = progress;
        Running = running;
    }

    public Dictionary<Type, ICommand> GetCommands()
    {
        _stateSupervisor.OnProgress += (id, inputFileIdentifierState) =>
        {
            _progressManager.FileProgress(id, inputFileIdentifierState);
        };

        _progressManager.Progress += (name, fileState) =>
        {
            Progress(name, fileState);
        };

        _progressManager.Running += (applicationState) =>
        {
            Running((ApplicationState)(int)applicationState);
        };

        var commands = new Dictionary<Type, ICommand>();

        void AddCommand<TCommand>() where TCommand : ICommand
        {
            commands.Add(typeof(TCommand), _serviceProvider.GetRequiredService<TCommand>());
        }

        AddCommand<InitCommand>();
        AddCommand<MonitorXslFileChangesCommand>();
        AddCommand<WaitToStartReportCommand>();
        AddCommand<VerifySignatureEvotingConfigCommand>();
        AddCommand<ReadInputEvotingConfigCommand>();
        AddCommand<ReadInputConfigurationCommand>();
        AddCommand<VerifySignatureEvotingPrintCommand>();
        AddCommand<ReadInputEvotingPrintCommand>();
        AddCommand<SynchroniseContextCommand>();
        AddCommand<ReadInputVotersCommand>();
        AddCommand<ProcessDataCommand>();
        AddCommand<GenerateVotingCardCommand>();
        AddCommand<PackageOutputFilesCommand>();
        AddCommand<GenerateReportCommand>();
        AddCommand<OpenDirectoryCommand>();

        return commands;
    }

    public string GetContestDir()
    {
        return _configuration.ContestDir;
    }

    public IStateSupervisor GetStateSupervisor()
    {
        return _stateSupervisor;
    }
}
