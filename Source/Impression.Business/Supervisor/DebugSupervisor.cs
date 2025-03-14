// (c) Copyright 2025 Swiss Post Ltd.

using System.Collections.Generic;
using System.Threading;

namespace Impression.Business.Supervisor;

public class DebugSupervisor : IStateSupervisor
{
    public string ReportIdentifier => "Report";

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

    public StateChangeResult EncryptPs(string identifier, CancellationToken cancellationToken = default)
    {
        Progress(identifier, InputFileIdentifierState.PsEncrypted);
        return StateChangeResult.Ok;
    }

    public StateChangeResult EncryptPdf(string identifier, CancellationToken cancellationToken = default)
    {
        Progress(identifier, InputFileIdentifierState.PdfEncrypted);
        return StateChangeResult.Ok;
    }

    public StateChangeResult Empty(string identifier, CancellationToken cancellationToken = default)
    {
        Progress(identifier, InputFileIdentifierState.Empty);
        return StateChangeResult.Ok;
    }

    private bool _isAllFinished;

    public StateChangeResult Finish(string identifier, CancellationToken cancellationToken = default)
    {
        Progress(identifier, InputFileIdentifierState.Finished);

        if (!_isAllFinished)
        {
            AllFinished();
        }

        _isAllFinished = identifier == ReportIdentifier;

        return StateChangeResult.Ok;
    }

    public InputFileIdentifierState GetState(string identifier)
    {
        return InputFileIdentifierState.Empty;
    }

    public StateChangeResult RenderPdf(string identifier, CancellationToken cancellationToken = default)
    {
        Progress(identifier, InputFileIdentifierState.PdfRendered);
        return StateChangeResult.Ok;
    }

    public StateChangeResult Read(string identifier, CancellationToken cancellationToken = default)
    {
        Progress(identifier, InputFileIdentifierState.Read);
        return StateChangeResult.Ok;
    }

    public StateChangeResult Render(string identifier, CancellationToken cancellationToken = default)
    {
        Progress(identifier, InputFileIdentifierState.Rendered);
        return StateChangeResult.Ok;
    }

    public StateChangeResult SignPs(string identifier, CancellationToken cancellationToken = default)
    {
        Progress(identifier, InputFileIdentifierState.PsSigned);
        return StateChangeResult.Ok;
    }

    public StateChangeResult SignPdf(string identifier, CancellationToken cancellationToken = default)
    {
        Progress(identifier, InputFileIdentifierState.PdfSigned);
        return StateChangeResult.Ok;
    }

    public void Start(IEnumerable<string> identifiers)
    {
        // Method intentionally left empty.
    }

    public void Start(string identifier)
    {
        // Method intentionally left empty.
    }

    public void Stop()
    {
        // Method intentionally left empty.
    }

    public StateChangeResult Transform(string identifier, CancellationToken cancellationToken = default)
    {
        return StateChangeResult.Ok;
    }

    public StateChangeResult ZipPs(string identifier, CancellationToken cancellationToken = default)
    {
        return StateChangeResult.Ok;
    }

    public StateChangeResult ZipPdf(string identifier, CancellationToken cancellationToken = default)
    {
        return StateChangeResult.Ok;
    }
}
