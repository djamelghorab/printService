using System.IO;
using System.Xml.Serialization;

namespace Impression.Business.Report;

public class ReportWriter
{

    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(ReportWriter));

    public void WriteDeliveryNote(Stream file, Bo.Report.Report report)
    {
        Logger.Debug("WriteDeliveryNote [Filename: {0}]", report.DeliveryNote.Titre);

        var writer = new XmlSerializer(typeof(Bo.Report.DeliveryNote));
        writer.Serialize(file, report.DeliveryNote);
    }

    public void WritePrintedCardList(Stream file, Bo.Report.Report report)
    {
        Logger.Debug("WritePrintedCardList [Filename: {0}]", report.DeliveryNote.Titre);

        var writer = new XmlSerializer(typeof(Bo.Report.PrintedCardList));
        writer.Serialize(file, report.PrintedCardList);
    }
}
