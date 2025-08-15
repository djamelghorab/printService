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
    PdfSigned,
    PdfZipped,
    PdfCrypted,
    Finished,
    Empty,
    Waiting,
}
