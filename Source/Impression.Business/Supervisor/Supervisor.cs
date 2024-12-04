using Impression.Business.Configuration.Interfaces;
using Impression.Enums;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace Impression.Business.Supervisor;

public class Supervisor : ISupervisor
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(Supervisor));

    public string ReportIdentifier => "Report";

    private bool _notifiedAllElecteurDatFilesFinished;

    private event OnAllFinishedHandler _onAllFinished = delegate { };

    public event OnAllFinishedHandler AllElecteurDatFileFinished
    {
        add => _onAllFinished += value;
        remove => _onAllFinished -= value;
    }

    private event ProgressEvent _progress = delegate { };

    public event ProgressEvent OnProgress
    {
        add => _progress += value;
        remove => _progress -= value;
    }

    private readonly bool _sign;
    private readonly bool _cryptPs;
    private readonly bool _cryptPdf;

    private readonly ConcurrentDictionary<string, FileElecteurDat> _identifiers;

    public Supervisor(ISupervisorConfig supervisorConfig)
    {
        _sign = supervisorConfig.SignatureEnabled;
        _cryptPs = supervisorConfig.EncryptionPsExecution;
        _cryptPdf = supervisorConfig.EncryptionPdfExecution;

        _identifiers = new ConcurrentDictionary<string, FileElecteurDat>();
    }

    private ChangeStateEnum Strategy(string identifier, ElecteurDatIdentifierTriggerEnum trigger)
    {
        ChangeStateEnum changeStateEnum;

        bool succeed = _identifiers.TryGetValue(identifier, out var fileElecteurDat);

        if (!succeed)
        {
            changeStateEnum = ChangeStateEnum.UnknownIdentifier;
            return changeStateEnum;
        }

        try
        {
            fileElecteurDat.StateMachine.Fire(trigger);
            changeStateEnum = ChangeStateEnum.Ok;
            _progress(identifier, fileElecteurDat.ElecteurDatIdentifierStateEnum);
        }
        catch (InvalidOperationException)
        {
            changeStateEnum = ChangeStateEnum.InvalidState;
        }

        return changeStateEnum;
    }

    public void Start(IEnumerable<string> identifiers)
    {
        foreach (string identifier in identifiers)
        {
            Start(identifier);
        }
    }

    public void Start(string identifier)
    {
        var fileElecteurDat = new FileElecteurDat(identifier, _sign, _cryptPs, _cryptPdf);

        bool added = _identifiers.TryAdd(identifier, fileElecteurDat);

        if (!added)
        {
            var changeState = RestartIfStopped(identifier);

            if (changeState != ChangeStateEnum.Ok)
            {
                Logger.Error(ErrorEnum.SupervisorStartDictionnaryCollision,
                    "[identifier : {0}]", identifier);
            }
        }

        _progress(identifier, fileElecteurDat.ElecteurDatIdentifierStateEnum);
    }

    private ChangeStateEnum RestartIfStopped(string identifier)
    {
        var result = ChangeStateEnum.UnknownIdentifier;

        var state = ElecteurDatIdentifierStateEnum.Started;

        if (_identifiers.TryGetValue(identifier, out var fed))
        {
            state = fed.StateMachine.State;
        }

        if (state == ElecteurDatIdentifierStateEnum.Stopped)
        {
            result = Strategy(identifier, ElecteurDatIdentifierTriggerEnum.Start);
        }

        return result;
    }

    public ChangeStateEnum Read(string identifier, CancellationToken? cancellationToken)
    {
        return ChangeStateWithCheck(ElecteurDatIdentifierTriggerEnum.Read, identifier, cancellationToken);
    }

    public ChangeStateEnum Empty(string identifier, CancellationToken? cancellationToken)
    {
        var changeState = ChangeStateWithCheck(ElecteurDatIdentifierTriggerEnum.Empty, identifier, cancellationToken);
        CheckAllAlecteurDatFileFinished();
        return changeState;
    }

    public ChangeStateEnum Transform(string identifier, CancellationToken? cancellationToken)
    {
        return ChangeStateWithCheck(ElecteurDatIdentifierTriggerEnum.Transform, identifier, cancellationToken);

    }

    public ChangeStateEnum Render(string identifier, CancellationToken? cancellationToken)
    {
        return ChangeStateWithCheck(ElecteurDatIdentifierTriggerEnum.Render, identifier, cancellationToken);

    }

    public ChangeStateEnum PdfRender(string identifier, CancellationToken? cancellationToken)
    {
        return ChangeStateWithCheck(ElecteurDatIdentifierTriggerEnum.PdfRender, identifier, cancellationToken);
    }

    public ChangeStateEnum SignPs(string identifier, CancellationToken? cancellationToken)
    {
        return ChangeStateWithCheck(ElecteurDatIdentifierTriggerEnum.SignPs, identifier, cancellationToken);
    }

    public ChangeStateEnum SignPdf(string identifier, CancellationToken? cancellationToken)
    {
        return ChangeStateWithCheck(ElecteurDatIdentifierTriggerEnum.SignPdf, identifier, cancellationToken);
    }

    public ChangeStateEnum ZipPs(string identifier, CancellationToken? cancellationToken)
    {
        return ChangeStateWithCheck(ElecteurDatIdentifierTriggerEnum.ZipPs, identifier, cancellationToken);
    }

    public ChangeStateEnum ZipPdf(string identifier, CancellationToken? cancellationToken)
    {
        return ChangeStateWithCheck(ElecteurDatIdentifierTriggerEnum.ZipPdf, identifier, cancellationToken);
    }

    public ChangeStateEnum CryptPs(string identifier, CancellationToken? cancellationToken)
    {
        return ChangeStateWithCheck(ElecteurDatIdentifierTriggerEnum.CryptPs, identifier, cancellationToken);
    }

    public ChangeStateEnum CryptPdf(string identifier, CancellationToken? cancellationToken)
    {
        return ChangeStateWithCheck(ElecteurDatIdentifierTriggerEnum.CryptPdf, identifier, cancellationToken);
    }

    public ChangeStateEnum Finish(string identifier, CancellationToken? cancellationToken)
    {
        var stateChange = ChangeStateWithCheck(ElecteurDatIdentifierTriggerEnum.Finish, identifier, cancellationToken);
        CheckAllAlecteurDatFileFinished();
        return stateChange;
    }

    public void Stop()
    {
        var identifierKeys = _identifiers.Keys;

        foreach (string key in identifierKeys)
        {
            Strategy(key, ElecteurDatIdentifierTriggerEnum.Stop);
        }
        _notifiedAllElecteurDatFilesFinished = false;
    }

    private void CheckAllAlecteurDatFileFinished()
    {
        if (_notifiedAllElecteurDatFilesFinished)
        {
            return;
        }
        var allelecteurdatfiles = _identifiers.Keys
            .Where(id => id != ReportIdentifier);

        foreach (string identifier in allelecteurdatfiles)
        {
            var fed = _identifiers[identifier];

            var state = fed.ElecteurDatIdentifierStateEnum;

            if (state != ElecteurDatIdentifierStateEnum.Finished
                && state != ElecteurDatIdentifierStateEnum.Empty)
            {
                return;
            }
        }

        _notifiedAllElecteurDatFilesFinished = true;
        _onAllFinished();
    }

    public ElecteurDatIdentifierStateEnum GetState(string identifier)
    {
        var fed = _identifiers[identifier];

        return fed.ElecteurDatIdentifierStateEnum;
    }

    private ChangeStateEnum ChangeStateWithCheck(ElecteurDatIdentifierTriggerEnum trigger, string identifier, CancellationToken? cancellationToken)
    {
        if (cancellationToken.HasValue && cancellationToken.Value.IsCancellationRequested)
        {
            return ChangeStateEnum.Ok;
        }

        var changeState = Strategy(identifier, trigger);

        if (changeState == ChangeStateEnum.Ok)
        {
            Logger.Info(
                "Supervisor {0} [ChangeState : {1}] [Identifier : {2}]",
                trigger,
                changeState,
                identifier);
        }
        else
        {
            Logger.Error(
                ErrorEnum.SupervisorChangeStateError,
                "Supervisor {0} [ChangeState : {1}] [Identifier : {2}]",
                trigger,
                changeState,
                identifier);
        }

        return changeState;
    }
}