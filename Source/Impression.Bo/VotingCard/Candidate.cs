// (c) Copyright 2025 Swiss Post Ltd.

namespace Impression.Bo.VotingCard;

public class Candidate
{
    public CandidateType CandidateType { get; set; }
    public string ReferenceOnPosition { get; set; }
    public string FamilyNameCallName { get; set; }
    public LanguageLabels CandidateText { get; set; } = new LanguageLabels();
    public LanguageLabels WriteInsText { get; set; } = new LanguageLabels();
    public string Code1 { get; set; }
    public string Code1OptionId { get; set; }
    public string Code2 { get; set; }
    public string Code2OptionId { get; set; }
    public string Code3 { get; set; }
    public string Code3OptionId { get; set; }
    public int Sort { get; set; }
}
