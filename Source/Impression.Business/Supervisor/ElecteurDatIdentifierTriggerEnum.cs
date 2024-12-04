namespace Impression.Business.Supervisor;

public enum ElecteurDatIdentifierTriggerEnum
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
    CryptPs,
    CryptPdf,
    Finish,
    Empty
}