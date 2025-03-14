// (c) Copyright 2025 Swiss Post Ltd.

namespace Impression.Engine.Data;

public class OutputFilePathHolder
{
    public string OutputDirPath { get; set; }

    public string PsPath { get; set; }
    public string PdfPath { get; set; }
    public string PsSignedPath { get; set; }
    public string PdfSignedPath { get; set; }
    public string PsZippedPath { get; set; }
    public string PdfZippedPath { get; set; }
    public string PsCryptedPath { get; set; }
    public string PdfCryptedPath { get; set; }

    public string DeliveryNotePsPath { get; set; }
    public string DeliveryNotePdfPath { get; set; }
    public string DeliveryNotePsSignedPath { get; set; }
    public string DeliveryNotePdfSignedPath { get; set; }
    public string DeliveryNotePsZippedPath { get; set; }
    public string DeliveryNotePdfZippedPath { get; set; }
    public string DeliveryNotePsCryptedPath { get; set; }
    public string DeliveryNotePdfCryptedPath { get; set; }

    public string PrintedCardListPsPath { get; set; }
    public string PrintedCardListPdfPath { get; set; }
    public string PrintedCardListPsSignedPath { get; set; }
    public string PrintedCardListPdfSignedPath { get; set; }
    public string PrintedCardListPsZippedPath { get; set; }
    public string PrintedCardListPdfZippedPath { get; set; }
    public string PrintedCardListPsCryptedPath { get; set; }
    public string PrintedCardListPdfCryptedPath { get; set; }
}
