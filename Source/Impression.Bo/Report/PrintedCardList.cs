using System.Collections.Generic;

namespace Impression.Bo.Report;

public class PrintedCardList
{
    public bool Debug { get; set; } = false;
    public string EnteteListe { get; set; } = string.Empty;
    public string SuisseDeLEtranger { get; set; } = string.Empty;
    public string Page { get; set; } = string.Empty;
    public string PageSur { get; set; } = string.Empty;
    public string ColonneRefElecteur { get; set; } = string.Empty;
    public string ColonneElecteur { get; set; } = string.Empty;
    public List<Electeur> Electeurs { get; set; } = new List<Electeur>();
}
