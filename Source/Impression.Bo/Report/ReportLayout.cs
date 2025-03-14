// (c) Copyright 2025 Swiss Post Ltd.

namespace Impression.Bo.Report;

public class ReportLayout
{
    public DeliveryNote DeliveryNote { get; set; } = new DeliveryNote();
    public PrintedCardList PrintedCardList { get; set; } = new PrintedCardList();
}
