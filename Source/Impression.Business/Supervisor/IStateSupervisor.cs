// (c) Copyright 2025 Swiss Post Ltd.

using System.Collections.Generic;
using System.Threading;

namespace Impression.Business.Supervisor;

public interface IStateSupervisor
{
    string ReportIdentifier { get; }

    event OnAllFinishedHandler OnAllFinished;

    event ProgressEvent OnProgress;

    StateChangeResult EncryptPs(string identifier, CancellationToken cancellationToken = default);
    StateChangeResult EncryptPdf(string identifier, CancellationToken cancellationToken = default);
    StateChangeResult Empty(string identifier, CancellationToken cancellationToken = default);
    StateChangeResult Finish(string identifier, CancellationToken cancellationToken = default);
    InputFileIdentifierState GetState(string identifier);
    StateChangeResult RenderPdf(string identifier, CancellationToken cancellationToken = default);
    StateChangeResult Read(string identifier, CancellationToken cancellationToken = default);
    StateChangeResult Render(string identifier, CancellationToken cancellationToken = default);
    StateChangeResult SignPs(string identifier, CancellationToken cancellationToken = default);
    StateChangeResult SignPdf(string identifier, CancellationToken cancellationToken = default);
    void Start(string identifier);
    void Start(IEnumerable<string> identifiers);
    StateChangeResult Transform(string identifier, CancellationToken cancellationToken = default);
    StateChangeResult ZipPs(string identifier, CancellationToken cancellationToken = default);
    StateChangeResult ZipPdf(string identifier, CancellationToken cancellationToken = default);
    void Stop();
}

public delegate void OnAllFinishedHandler();

public delegate void ProgressEvent(string id, InputFileIdentifierState inputFileIdentifierState);