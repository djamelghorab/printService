using System.Text.RegularExpressions;

namespace Impression.Business.Configuration.Interfaces;

public interface INombreDePageConfig
{
    string PsNombreDePageCapture1 { get; }
    string PsNombreDePageCapture2 { get; }
    string PsNombreDePageCapture3 { get; }
    Regex PsNombreDePageCapture4 { get; }
    string PsNombreDePageCapture5 { get; }
    Regex PsNombreDePageCapture6 { get; }
    string PsNombreDePageCapture7 { get; }
}