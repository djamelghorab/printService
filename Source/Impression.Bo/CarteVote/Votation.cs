using System.Collections.Generic;

namespace Impression.Bo.CarteVote;

public class Votation
{
    public string No { get; set; }
    public int NoObjet { get; set; }

    public string Objet { get; set; }
    public LanguageLabels BallotQuestionTitle { get; set; }
    public LanguageLabels BallotQuestion { get; set; }
    public List<Answer> Answers { get; set; }

    public string Oui { get; set; }
    public string OuiOptionId { get; set; }

    public string Non { get; set; }
    public string NonOptionId { get; set; }

    public string Blanc { get; set; }
    public string BlancOptionId { get; set; }

    public string Initiative { get; set; }
    public string InitiativeOptionId { get; set; }

    public string ContreProjet { get; set; }
    public string ContreProjetOptionId { get; set; }

    public bool Grouped { get; set; }
    public bool IsTieBreakQuestion { get; set; }
}
