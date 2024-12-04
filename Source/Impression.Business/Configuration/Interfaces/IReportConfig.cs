using System.Text;

namespace Impression.Business.Configuration.Interfaces;

public interface IReportConfig
{
    string ReportOutputDir { get; }
    string ReportDeliveryNoteXsl { get; }
    string ReportDeliveryNoteXslFo { get; }
    string ReportPrintedCardListXsl { get; }
    string ReportPrintedCardListXslFo { get; }
    Encoding ReportEncoding { get; }
}
