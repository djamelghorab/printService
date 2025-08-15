// (c) Copyright 2025 Swiss Post Ltd.

namespace Impression.Engine.Data;

public enum ReportProcessStep
{
    DeliveryNotePdfSigned,
    DeliveryNotePdfZipped,
    DeliveryNotePdfCrypted,
    PrintedCardListPdfSigned,
    PrintedCardListPdfZipped,
    PrintedCardListPdfCrypted,
}
