namespace Impression.Enums;

public enum FileStateEnum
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
    Waiting,
}
