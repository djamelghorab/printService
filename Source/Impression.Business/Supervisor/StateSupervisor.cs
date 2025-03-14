// (c) Copyright 2025 Swiss Post Ltd.

using Impression.CantonConfiguration.Interfaces;
using Impression.Enums;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace Impression.Business.Supervisor;

public class StateSupervisor : IStateSupervisor
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(StateSupervisor));

    public string ReportIdentifier => "Report";

    private bool _hasNotifiedAllFilesFinished;

    private event OnAllFinishedHandler AllFinished = delegate { };

    public event OnAllFinishedHandler OnAllFinished
    {
        add => AllFinished += value;
        remove => AllFinished -= value;
    }

    private event ProgressEvent Progress = delegate { };

    public event ProgressEvent OnProgress
    {
        add => Progress += value;
        remove => Progress -= value;
    }

    private readonly bool _signatureEnabled;
    private readonly bool _encryptionPsExecution;
    private readonly bool _encryptionPdfExecution;

    private readonly ConcurrentDictionary<string, InputFileState> _identifiers;

    public StateSupervisor(ISupervisorConfig supervisorConfig)
    {
        _signatureEnabled = supervisorConfig.SignatureEnabled;
        _encryptionPsExecution = supervisorConfig.EncryptionPsExecution;
        _encryptionPdfExecution = supervisorConfig.EncryptionPdfExecution;
        _identifiers = new ConcurrentDictionary<string, InputFileState>();
    }

    private StateChangeResult Strategy(string identifier, InputFileIdentifierTrigger inputFileIdentifierTrigger)
    {
        StateChangeResult stateChange;

        bool success = _identifiers.TryGetValue(identifier, out var inputFile);

        if (!success)
        {
            stateChange = StateChangeResult.UnknownIdentifier;
            return stateChange;
        }

        try
        {
            inputFile.StateMachine.Fire(inputFileIdentifierTrigger);
            stateChange = StateChangeResult.Ok;
            Progress(identifier, inputFile.InputFileIdentifierState);
        }
        catch (InvalidOperationException)
        {
            stateChange = StateChangeResult.InvalidState;
        }

        return stateChange;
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
        var inputFile = new InputFileState(identifier, _signatureEnabled, _encryptionPsExecution, _encryptionPdfExecution);

        bool added = _identifiers.TryAdd(identifier, inputFile);

        if (!added)
        {
            var changeState = RestartIfStopped(identifier);

            if (changeState != StateChangeResult.Ok)
            {
                Logger.Error(Error.StateSupervisorStartDictionnaryCollision,
                    "[identifier : {0}]", identifier);
            }
        }

        Progress(identifier, inputFile.InputFileIdentifierState);
    }

    private StateChangeResult RestartIfStopped(string identifier)
    {
        var stateChangeResult = StateChangeResult.UnknownIdentifier;

        var inputFileIdentifierState = InputFileIdentifierState.Started;

        if (_identifiers.TryGetValue(identifier, out var inputFileState))
        {
            inputFileIdentifierState = inputFileState.StateMachine.State;
        }

        if (inputFileIdentifierState == InputFileIdentifierState.Stopped)
        {
            stateChangeResult = Strategy(identifier, InputFileIdentifierTrigger.Start);
        }

        return stateChangeResult;
    }

    public StateChangeResult Read(string identifier, CancellationToken cancellationToken = default)
    {
        return ChangeStateWithCheck(InputFileIdentifierTrigger.Read, identifier, cancellationToken);
    }

    public StateChangeResult Empty(string identifier, CancellationToken cancellationToken = default)
    {
        var stateChange = ChangeStateWithCheck(InputFileIdentifierTrigger.Empty, identifier, cancellationToken);
        CheckAllInputFileFinished();
        return stateChange;
    }

    public StateChangeResult Transform(string identifier, CancellationToken cancellationToken = default)
    {
        return ChangeStateWithCheck(InputFileIdentifierTrigger.Transform, identifier, cancellationToken);

    }

    public StateChangeResult Render(string identifier, CancellationToken cancellationToken = default)
    {
        return ChangeStateWithCheck(InputFileIdentifierTrigger.Render, identifier, cancellationToken);

    }

    public StateChangeResult RenderPdf(string identifier, CancellationToken cancellationToken = default)
    {
        return ChangeStateWithCheck(InputFileIdentifierTrigger.PdfRender, identifier, cancellationToken);
    }

    public StateChangeResult SignPs(string identifier, CancellationToken cancellationToken = default)
    {
        return ChangeStateWithCheck(InputFileIdentifierTrigger.SignPs, identifier, cancellationToken);
    }

    public StateChangeResult SignPdf(string identifier, CancellationToken cancellationToken = default)
    {
        return ChangeStateWithCheck(InputFileIdentifierTrigger.SignPdf, identifier, cancellationToken);
    }

    public StateChangeResult ZipPs(string identifier, CancellationToken cancellationToken = default)
    {
        return ChangeStateWithCheck(InputFileIdentifierTrigger.ZipPs, identifier, cancellationToken);
    }

    public StateChangeResult ZipPdf(string identifier, CancellationToken cancellationToken = default)
    {
        return ChangeStateWithCheck(InputFileIdentifierTrigger.ZipPdf, identifier, cancellationToken);
    }

    public StateChangeResult EncryptPs(string identifier, CancellationToken cancellationToken = default)
    {
        return ChangeStateWithCheck(InputFileIdentifierTrigger.EncryptPs, identifier, cancellationToken);
    }

    public StateChangeResult EncryptPdf(string identifier, CancellationToken cancellationToken = default)
    {
        return ChangeStateWithCheck(InputFileIdentifierTrigger.EncryptPdf, identifier, cancellationToken);
    }

    public StateChangeResult Finish(string identifier, CancellationToken cancellationToken = default)
    {
        var stateChange = ChangeStateWithCheck(InputFileIdentifierTrigger.Finish, identifier, cancellationToken);
        CheckAllInputFileFinished();
        return stateChange;
    }

    public void Stop()
    {
        var identifierKeys = _identifiers.Keys;

        foreach (string key in identifierKeys)
        {
            Strategy(key, InputFileIdentifierTrigger.Stop);
        }

        _hasNotifiedAllFilesFinished = false;
    }

    private void CheckAllInputFileFinished()
    {
        if (_hasNotifiedAllFilesFinished)
        {
            return;
        }

        var identifierKeys = _identifiers.Keys
            .Where(id => id != ReportIdentifier);

        foreach (string identifierKey in identifierKeys)
        {
            var inputFileState = _identifiers[identifierKey];

            var inputFileIdentifierState = inputFileState.InputFileIdentifierState;

            if (inputFileIdentifierState != InputFileIdentifierState.Finished
                && inputFileIdentifierState != InputFileIdentifierState.Empty)
            {
                return;
            }
        }

        _hasNotifiedAllFilesFinished = true;
        AllFinished();
    }

    public InputFileIdentifierState GetState(string identifier)
    {
        return _identifiers[identifier].InputFileIdentifierState;
    }

    private StateChangeResult ChangeStateWithCheck(InputFileIdentifierTrigger inputFileIdentifierTrigger, string identifier, CancellationToken cancellationToken = default)
    {
        if (cancellationToken != CancellationToken.None && cancellationToken.IsCancellationRequested)
        {
            return StateChangeResult.Ok;
        }

        var stateChange = Strategy(identifier, inputFileIdentifierTrigger);

        if (stateChange == StateChangeResult.Ok)
        {
            Logger.Info(
                "Supervisor {0} [ChangeState : {1}] [Identifier : {2}]",
                inputFileIdentifierTrigger,
                stateChange,
                identifier);
        }
        else
        {
            Logger.Error(
                Error.StateSupervisorChangeStateError,
                "Supervisor {0} [ChangeState : {1}] [Identifier : {2}]",
                inputFileIdentifierTrigger,
                stateChange,
                identifier);
        }

        return stateChange;
    }
}