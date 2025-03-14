// (c) Copyright 2025 Swiss Post Ltd.

namespace Impression.Enums;

public enum FileState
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
