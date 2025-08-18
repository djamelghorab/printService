// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Business.Crypto.HashVerifier;
using Impression.Business.Messages;
using Impression.Business.Supervisor;
using Impression.Business.Utils;
using Impression.Configuration;
using Impression.Engine;
using Impression.Engine.Data;
using Impression.Enums;
using Impression.Logging;
using System;
using System.Globalization;
using System.Threading;

namespace Impression.App;

public class VcpsApp : IVcpsApp
{
    private static ILogger Logger => Logging.Logger.GetInstance(typeof(VcpsApp));

    private readonly IConfiguration _configuration;
    private Thread _thread;
    private VcpsEngine _vcpsEngine;
    private readonly IEngine _engine;
    private readonly Language _language;
    private readonly VcpsContextWrapper _vcpsContextWrapper;
    private readonly HashVerifier _hashVerifier;
    private readonly DisFileFinder _disFileFinder;
    private readonly object _lock = new();

    public string PdfDir { get; }
    public string Title
    {
        get
        {
            string canton = _configuration.Canton.ToString();
            var version = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;
            string versionFormatted = string.Format("{0}.{1}.{2}.{3}", version.Major, version.Minor, version.Build, version.Revision);
            return string.Format("Voting Card Print Service {0} (version {1})", canton, versionFormatted);
        }
    }
    public CultureInfo Language => _language.GetLanguage();
    public LayoutType LayoutType { get; }
    public Canton Canton { get; }


    public event Action<int> QueueEvent = delegate { };
    public event Action<string, FileState> Progress = delegate { };
    public event Action<ApplicationState> Running = delegate { };
    public event Action<Error, string, string, string> ErrorEvent = delegate { };
    public event Action<Warning, string, string, string> WarningEvent = delegate { };
    public event Action<bool, bool> IntegrityValidationEvent = delegate { };

    public VcpsApp(
        IConfiguration configuration,
        IServiceProvider serviceProvider,
        VcpsContextWrapper vcpsContextWrapper,
        IStateSupervisor stateSupervisor,
        ProgressManager progressManager,
        Language language,
        MessageTranslator messageTranslator,
        HashVerifier hashVerifier,
        DisFileFinder disFileFinder
        )
    {
        _configuration = configuration;
        _language = language;
        _vcpsContextWrapper = vcpsContextWrapper;
        _hashVerifier = hashVerifier;
        _disFileFinder = disFileFinder;
        PdfDir = _configuration.PdfOutputDir;
        LayoutType = _configuration.LayoutType;
        Canton = _configuration.Canton;

        Log4NetLogger.NotifyError += (error, detail) =>
        {
            string message = messageTranslator.TranslateMessage(error);
            string description = messageTranslator.TranslateDescription(error);
            ErrorEvent(error, message, description, detail);
        };

        Log4NetLogger.NotifyWarning += (warning, detail) =>
        {
            string message = messageTranslator.TranslateMessage(warning);
            string description = messageTranslator.TranslateDescription(warning);
            WarningEvent(warning, message, description, detail);
        };

        IEngine engine = new Engine(
            serviceProvider,
            _configuration,
            stateSupervisor,
            progressManager,
            (file, fileState) =>
            {
                Progress(file, fileState);
            },
            (applicationState) =>
            {
                Running(applicationState);
            }
        );

        _engine = engine;

        VerifySoftwareIntegrity();
    }

    public void Start()
    {
        if (_thread != null)
        {
            return;
        }

        lock (_lock)
        {
            if (_thread != null)
            {
                return;
            }

            var commands = _engine.GetCommands();
            var supervisor = _engine.GetStateSupervisor();

            var vcpsEngine = new VcpsEngine(commands, _vcpsContextWrapper, supervisor, _configuration.EngineNbWorker);
            vcpsEngine.OnQueueEvent += (object _, int e) =>
            {
                QueueEvent(e);
            };
            _vcpsEngine = vcpsEngine;
            _thread = new Thread(() =>
            {
                try
                {
                    vcpsEngine.Start();
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.ToString());
                }
            });

            _thread.Start();
        }
    }

    public void Stop()
    {
        lock (_lock)
        {
            _vcpsEngine?.Stop();
            _thread = null;
        }
    }

    public void ListEvotingConfigFiles()
    {
        string contestDir = _engine.GetContestDir();
        var files = _disFileFinder.FindEvotingConfig(contestDir);

        if (files == null)
        {
            return;
        }

        foreach (string file in files)
        {
            Progress(file, FileState.Waiting);
        }
    }

    public void VerifySoftwareIntegrity()
    {
        new Thread(() =>
        {
            try
            {
                var input = _hashVerifier.ReadInputFromEmbeddedRessource(HashVerifier.DefaultInputEmbeddedRessource);
                bool result = _hashVerifier.VerifyDependencyHashes(input);
                IntegrityValidationEvent(result, _configuration.IgnoreDependencyIntegrity);
            }
            catch (Exception e)
            {
                IntegrityValidationEvent(false, _configuration.IgnoreDependencyIntegrity);
                Logger.Error(Error.VcpsVerifySoftwareIntegrity, e);
            }
        }).Start();
    }
}
