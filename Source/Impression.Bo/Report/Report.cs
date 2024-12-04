namespace Impression.Bo.Report;

public class Report
{
    public DeliveryNote DeliveryNote { get; set; } = new DeliveryNote();
    public PrintedCardList PrintedCardList { get; set; } = new PrintedCardList();
}
