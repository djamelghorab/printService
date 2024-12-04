using Impression.Business.Configuration;
using Impression.Business.Supervisor;
using Impression.Business.Utils;
using Impression.Engine;
using Impression.Engine.Commands;
using Impression.Engine.Commands.Utils;
using Impression.Engine.Data;
using Impression.Enums;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;

namespace Impression.App;

public class Engine : IEngine
{
    private readonly IServiceProvider _sp;
    private readonly IConfiguration _config;
    private readonly ISupervisor _supervisor;
    private readonly ProgressManager _progressManager;

    private event Action<string, FileStateEnum> _progress;
    private event Action<ApplicationStateEnum> _running;
    public Engine(
        IServiceProvider sp,
        IConfiguration config,
        ImpressionContextWrapper contextWrapper,
        ISupervisor supervisor,
        ProgressManager progressManager,
        Action<string, FileStateEnum> progress,
        Action<ApplicationStateEnum> running)
    {
        _sp = sp;
        _config = config;

        _supervisor = supervisor;
        _progressManager = progressManager;

        _progress = progress;
        _running = running;
    }

    public Dictionary<ItemTypeEnum, ICommand> GetCommands()
    {
        _supervisor.OnProgress += (id, state) =>
        {
            _progressManager.FileProgress(id, state);
        };

        _progressManager.Progress += (name, value) =>
        {
            _progress(name, value);
        };
        _progressManager.Running += (value) =>
        {
            _running((ApplicationStateEnum)(int)value);
        };

        bool debug = _config.Debug;
        var xslFoWatcherType = debug ? typeof(XslfoWatcherCommand) : typeof(EmptyCommand);

        var commandsType = new Dictionary<ItemTypeEnum, Type>
        {
            { ItemTypeEnum.Init, typeof(InitGravityCommand) },
            { ItemTypeEnum.FileWatcher,  xslFoWatcherType},
            { ItemTypeEnum.Notify, typeof(SupervisorNotifierCommand) },

            { ItemTypeEnum.ConfigurationGravityDir, typeof(VerifySignatureEvotingConfigCommand<Generated.EvotingConfig.V60.configuration>) },



            { ItemTypeEnum.EvotingContestVerified, typeof(ProcessInputContestCommand<Generated.EvotingConfig.V60.configuration>) },

            { ItemTypeEnum.ProcessInputConfiguration, typeof(ProcessInputConfigurationCommand) },

            { ItemTypeEnum.EvotingPrintSigned, typeof(VerifySignatureEvotingPrintCommand) },
            { ItemTypeEnum.EvotingPrintVerified, typeof(ProcessInputEvotingPrintCommand) },

            { ItemTypeEnum.InputEvotingPrintProcessed, typeof(EnsureProcessedInputDataCommand) },
            { ItemTypeEnum.EvotingConfigVerified, typeof(EnsureProcessedInputDataCommand) },
            { ItemTypeEnum.InputContestProcessed, typeof(EnsureProcessedInputDataCommand) },
            { ItemTypeEnum.InputConfigurationProcessed, typeof(EnsureProcessedInputDataCommand) },

            { ItemTypeEnum.ProcessInputVoter, typeof(ProcessInputVoterCommand<Generated.EvotingConfig.V60.configuration>) },
            { ItemTypeEnum.InputVoterProcessed, typeof(TransformDataCommand) },
            { ItemTypeEnum.DataTransformed, typeof(ProcessLayoutCommand) },
            { ItemTypeEnum.LayoutProcessed, typeof(ProcessOutputFilesCommand) },
            { ItemTypeEnum.OutputFilesProcessed, typeof(EmptyCommand) },

            { ItemTypeEnum.AllInputVoterProcessed, typeof(ProcessReportCommand) },

            { ItemTypeEnum.ReportFinished, typeof(DirectoryOpenerCommand) },
        };

        var commands = new Dictionary<ItemTypeEnum, ICommand>();

        foreach (var c in commandsType)
        {
            var command = (ICommand)_sp.GetRequiredService(c.Value);

            commands.Add(c.Key, command);
        }

        return commands;
    }

    public string ElecteurDir()
    {
        return _config.ScrutinDir;
    }

    public ISupervisor GetSupervisor()
    {
        return _supervisor;
    }
}
