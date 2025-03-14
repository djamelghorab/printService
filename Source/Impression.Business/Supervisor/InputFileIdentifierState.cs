// (c) Copyright 2025 Swiss Post Ltd.

namespace Impression.Business.Supervisor;

public enum InputFileIdentifierState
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
    PsEncrypted,
    PdfEncrypted,
    Finished,
    Empty,
}