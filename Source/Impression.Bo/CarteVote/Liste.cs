using System.Collections.Generic;

namespace Impression.Bo.CarteVote;

public class Liste
{
    public int Ordre { get; set; }
    public string No { get; set; }
    public string NomPrenom { get; set; }
    public LanguageLabels ListDescription { get; set; }
    public LanguageLabels ListDescriptionShort { get; set; }
    public string Code1 { get; set; }
    public string Code1OptionId { get; set; }
    public string Code2 { get; set; }
    public string Code2OptionId { get; set; }
    public bool ListEmpty { get; set; }
    public List<Candidat> Candidats { get; set; }
}
