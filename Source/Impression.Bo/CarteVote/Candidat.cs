namespace Impression.Bo.CarteVote;

public class Candidat
{
    public CandidatTypeEnum CandidatType { get; set; }
    public string No { get; set; }
    public string NomPrenom { get; set; }
    public LanguageLabels CandidateText { get; set; }
    public string Code1 { get; set; }
    public string Code1OptionId { get; set; }
    public string Code2 { get; set; }
    public string Code2OptionId { get; set; }
    public string Code3 { get; set; }
    public string Code3OptionId { get; set; }
    public int Sort { get; set; }
}
