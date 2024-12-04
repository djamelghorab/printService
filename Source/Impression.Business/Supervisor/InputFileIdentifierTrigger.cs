namespace Impression.Business.Supervisor;

public enum InputFileIdentifierTrigger
{
    Start = 0,
    Stop,
    Read,
    Transform,
    Render,
    PdfRender,
    SignPs,
    SignPdf,
    ZipPs,
    ZipPdf,
    EncryptPs,
    EncryptPdf,
    Finish,
    Empty
}