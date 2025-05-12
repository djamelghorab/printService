// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.Report;
using System.IO;
using System.Xml.Serialization;

namespace Impression.Business.Report;

public class ReportWriter
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(ReportWriter));

    public void WriteDeliveryNote(Stream fileStream, ReportLayout report)
    {
        Logger.Debug("WriteDeliveryNote [FileName: {0}]", report.DeliveryNote.Header);
        var xmlSerializer = new XmlSerializer(typeof(DeliveryNote));
        xmlSerializer.Serialize(fileStream, report.DeliveryNote);
    }

    public void WritePrintedCardList(Stream fileStream, ReportLayout report)
    {
        Logger.Debug("WritePrintedCardList [FileName: {0}]", report.DeliveryNote.Header);
        var xmlSerializer = new XmlSerializer(typeof(PrintedCardList));
        xmlSerializer.Serialize(fileStream, report.PrintedCardList);
    }
}
