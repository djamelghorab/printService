using System.Collections.Generic;
using System.Threading;

namespace Impression.Business.Supervisor;

public interface ISupervisor
{
    string ReportIdentifier { get; }

    event OnAllFinishedHandler AllElecteurDatFileFinished;

    event ProgressEvent OnProgress;

    ChangeStateEnum CryptPs(string identifier, CancellationToken? cancellationToken);
    ChangeStateEnum CryptPdf(string identifier, CancellationToken? cancellationToken);
    ChangeStateEnum Empty(string identifier, CancellationToken? cancellationToken);
    ChangeStateEnum Finish(string identifier, CancellationToken? cancellationToken);
    ElecteurDatIdentifierStateEnum GetState(string identifier);
    ChangeStateEnum PdfRender(string identifier, CancellationToken? cancellationToken);
    ChangeStateEnum Read(string identifier, CancellationToken? cancellationToken);
    ChangeStateEnum Render(string identifier, CancellationToken? cancellationToken);
    ChangeStateEnum SignPs(string identifier, CancellationToken? cancellationToken);
    ChangeStateEnum SignPdf(string identifier, CancellationToken? cancellationToken);
    void Start(string identifier);
    void Start(IEnumerable<string> identifiers);
    ChangeStateEnum Transform(string identifier, CancellationToken? cancellationToken);
    ChangeStateEnum ZipPs(string identifier, CancellationToken? cancellationToken);
    ChangeStateEnum ZipPdf(string identifier, CancellationToken? cancellationToken);
    void Stop();
}

public delegate void OnAllFinishedHandler();

public delegate void ProgressEvent(string id, ElecteurDatIdentifierStateEnum state);