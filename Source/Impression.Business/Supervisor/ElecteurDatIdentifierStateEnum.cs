namespace Impression.Business.Supervisor;

public enum ElecteurDatIdentifierStateEnum
{
    Started = 0,
    Stopped,
    Read,
    Transformed,
    Rendered,
    PdfRendered,
    PsSigned,
    PdfSigned,
    PsZipped,
    PdfZipped,
    PsCrypted,
    PdfCrypted,
    Finished,
    Empty,
}