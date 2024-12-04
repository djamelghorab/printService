using Impression.Business.Configuration;
using Impression.Business.Crypto.HashVerifier;
using Impression.Business.Messages;
using Impression.Business.Supervisor;
using Impression.Business.Utils;
using Impression.Engine;
using Impression.Engine.Data;
using Impression.Enums;
using Impression.Logging;
using System;
using System.Globalization;
using System.Threading;

namespace Impression.App;

public class ImpressionApp : IImpressionApp
{
    private ILogger Logger => Logging.Logger.GetInstance(typeof(ImpressionApp));

    private readonly IConfiguration _config;
    private Thread _thread;
    private ImpressionEngine _impressionEngine;
    private readonly IEngine _engine;
    private readonly Language _language;
    private readonly ImpressionContextWrapper _impressionContextWrapper;
    private readonly HashVerifier _hashVerifier;
    private readonly DisFileFinder _disFileFinder;
    private readonly object _lock = new();

    public string PdfDir { get; }

    public string Title
    {
        get
        {
            string canton = _config.Canton.ToString();
            var version = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;
            string versionSurTroisPositions = string.Format("{0}.{1}.{2}", version.Major, version.Minor, version.Build);
            string title = string.Format("Voting Card Print Service {0} (version {1})", canton, versionSurTroisPositions);
            return title;
        }
    }

    public CultureInfo Language => _language.GetLanguage();

    private event Action<int> _queueEvent = delegate { };
    public event Action<int> QueueEvent
    {
        add => _queueEvent += value;
        remove => _queueEvent -= value;
    }

    private event Action<string, FileStateEnum> _progress = delegate { };
    public event Action<string, FileStateEnum> Progress
    {
        add => _progress += value;
        remove => _progress -= value;
    }

    private event Action<ApplicationStateEnum> _running = delegate { };
    public event Action<ApplicationStateEnum> Running
    {
        add => _running += value;
        remove => _running -= value;
    }

    private event Action<ErrorEnum, string, string, string> _errorEvent = delegate { };
    public event Action<ErrorEnum, string, string, string> ErrorEvent
    {
        add => _errorEvent += value;
        remove => _errorEvent -= value;
    }

    private event Action<WarningEnum, string, string, string> _warningEvent = delegate { };
    public event Action<WarningEnum, string, string, string> WarningEvent
    {
        add => _warningEvent += value;
        remove => _warningEvent -= value;
    }

    private event Action<bool> _integrityValidationEvent = delegate { };
    public event Action<bool> IntegrityValidationEvent
    {
        add => _integrityValidationEvent += value;
        remove => _integrityValidationEvent -= value;
    }

    public ImpressionApp(IConfiguration configuration,
        IServiceProvider sp,
        ImpressionContextWrapper impressionContextWrapper,
        ISupervisor supervisor,
        ProgressManager progressManager,
        Language language,
        MessageTranslator messageTranslator,
        HashVerifier hashVerifier,
        DisFileFinder disFileFinder
        )
    {
        _config = configuration;
        _language = language;
        _impressionContextWrapper = impressionContextWrapper;
        _hashVerifier = hashVerifier;
        _disFileFinder = disFileFinder;
        PdfDir = _config.PdfOutputDir;

        Log4NetLogger.NotifyError += (error, detail) =>
        {
            string message = messageTranslator.TranslateMessage(error);
            string description = messageTranslator.TranslateDescription(error);
            _errorEvent(error, message, description, detail);
        };

        Log4NetLogger.NotifyWarning += (warning, detail) =>
        {
            string message = messageTranslator.TranslateMessage(warning);
            string description = messageTranslator.TranslateDescription(warning);
            _warningEvent(warning, message, description, detail);
        };

        IEngine engine = new Engine(
            sp,
            _config,
            impressionContextWrapper,
            supervisor,
            progressManager,

            (file, fileState) =>
            {
                _progress(file, fileState);
            },
            (appState) =>
            {
                _running(appState);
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
            var supervisor = _engine.GetSupervisor();

            var impressionEngine = new ImpressionEngine(commands, _impressionContextWrapper, supervisor, _config.EngineNbWorker);
            impressionEngine.OnQueueEvent += (object _, int e) =>
            {
                _queueEvent(e);
            };
            _impressionEngine = impressionEngine;
            _thread = new Thread(() =>
            {
                try
                {
                    impressionEngine.Start();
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
            if (_impressionEngine != null)
            {
                _impressionEngine.Stop();
            }

            _thread = null;
        }
    }

    public void ListElecteurFiles()
    {
        string electeurDir = _engine.ElecteurDir();
        var files = _disFileFinder.ListConfiguration(electeurDir);

        if (files == null)
        {
            return;
        }

        foreach (string file in files)
        {
            _progress(file, FileStateEnum.Waiting);
        }
    }

    public void VerifySoftwareIntegrity()
    {
        new Thread(() =>
        {
            try
            {
                var input = _hashVerifier.ReadInputFromEmbeddedRessource(HashVerifier.DefaultInputEmbeddedRessource);
                var result = _hashVerifier.VerifyDependencyHashes(input);
                _integrityValidationEvent(result);
            }
            catch (Exception e)
            {
                _integrityValidationEvent(false);
                Logger.Error(ErrorEnum.ImpressionVerifySoftwareIntegrity, e);
            }
        }).Start();
    }
}
