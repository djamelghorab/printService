using System.Collections.Generic;
using System.Threading;

namespace Impression.Business.Supervisor;

public class DebugSupervisor : ISupervisor
{
    public string ReportIdentifier => "Report";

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

    public ChangeStateEnum CryptPs(string identifier, CancellationToken? cancellationToken)
    {
        _progress(identifier, ElecteurDatIdentifierStateEnum.PsCrypted);
        return ChangeStateEnum.Ok;
    }

    public ChangeStateEnum CryptPdf(string identifier, CancellationToken? cancellationToken)
    {
        _progress(identifier, ElecteurDatIdentifierStateEnum.PdfCrypted);
        return ChangeStateEnum.Ok;
    }

    public ChangeStateEnum Empty(string identifier, CancellationToken? cancellationToken)
    {
        _progress(identifier, ElecteurDatIdentifierStateEnum.Empty);
        return ChangeStateEnum.Ok;
    }

    private bool _allfinished;
    public ChangeStateEnum Finish(string identifier, CancellationToken? cancellationToken)
    {
        _progress(identifier, ElecteurDatIdentifierStateEnum.Finished);

        if (!_allfinished)
        {
            _onAllFinished();
        }

        _allfinished = identifier == ReportIdentifier;

        return ChangeStateEnum.Ok;
    }

    public ElecteurDatIdentifierStateEnum GetState(string identifier)
    {
        return ElecteurDatIdentifierStateEnum.Empty;
    }

    public ChangeStateEnum PdfRender(string identifier, CancellationToken? cancellationToken)
    {
        _progress(identifier, ElecteurDatIdentifierStateEnum.PdfRendered);
        return ChangeStateEnum.Ok;
    }

    public ChangeStateEnum Read(string identifier, CancellationToken? cancellationToken)
    {
        _progress(identifier, ElecteurDatIdentifierStateEnum.Read);
        return ChangeStateEnum.Ok;
    }

    public ChangeStateEnum Render(string identifier, CancellationToken? cancellationToken)
    {
        _progress(identifier, ElecteurDatIdentifierStateEnum.Rendered);
        return ChangeStateEnum.Ok;
    }

    public ChangeStateEnum SignPs(string identifier, CancellationToken? cancellationToken)
    {
        _progress(identifier, ElecteurDatIdentifierStateEnum.PsSigned);
        return ChangeStateEnum.Ok;
    }

    public ChangeStateEnum SignPdf(string identifier, CancellationToken? cancellationToken)
    {
        _progress(identifier, ElecteurDatIdentifierStateEnum.PdfSigned);
        return ChangeStateEnum.Ok;
    }

    public void Start(IEnumerable<string> identifiers)
    {
        // Method intentionally left empty.
    }

    public void Start(string identifier)
    {
        // Method intentionally left empty.
    }

    public void StartFileCameFromSplit(IEnumerable<string> identifiers)
    {
        // Method intentionally left empty.
    }

    public void StartFileCameFromSplit(string identifier)
    {
        // Method intentionally left empty.
    }

    public void Stop()
    {
        // Method intentionally left empty.
    }

    public ChangeStateEnum Transform(string identifier, CancellationToken? cancellationToken)
    {
        return ChangeStateEnum.Ok;
    }

    public ChangeStateEnum ZipPs(string identifier, CancellationToken? cancellationToken)
    {
        return ChangeStateEnum.Ok;
    }

    public ChangeStateEnum ZipPdf(string identifier, CancellationToken? cancellationToken)
    {
        return ChangeStateEnum.Ok;
    }
}
