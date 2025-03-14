// (c) Copyright 2025 Swiss Post Ltd.

namespace Impression.Engine.Data;

public enum ReportProcessStep
{
    DeliveryNotePsSigned,
    DeliveryNotePsZipped,
    DeliveryNotePdfSigned,
    DeliveryNotePdfZipped,
    DeliveryNotePsCrypted,
    DeliveryNotePdfCrypted,
    PrintedCardListPsSigned,
    PrintedCardListPsZipped,
    PrintedCardListPdfSigned,
    PrintedCardListPdfZipped,
    PrintedCardListPsCrypted,
    PrintedCardListPdfCrypted,
}
