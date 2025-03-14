// (c) Copyright 2025 Swiss Post Ltd.

using System.Text;

namespace Impression.CantonConfiguration.Interfaces;

public interface IReportConfig
{
    string ReportOutputDir { get; }
    string ReportDeliveryNoteXsl { get; }
    string ReportDeliveryNoteXslFo { get; }
    string ReportPrintedCardListXsl { get; }
    string ReportPrintedCardListXslFo { get; }
    Encoding ReportEncoding { get; }
}
