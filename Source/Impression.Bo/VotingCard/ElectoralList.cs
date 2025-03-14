// (c) Copyright 2025 Swiss Post Ltd.

using System.Collections.Generic;

namespace Impression.Bo.VotingCard;

public class ElectoralList
{
    public int OrderOfPrecedence { get; set; }
    public string IndentureNumber { get; set; }
    public LanguageLabels ListDescription { get; set; }
    public LanguageLabels ListDescriptionShort { get; set; }
    public string Code1 { get; set; }
    public string Code1OptionId { get; set; }
    public string Code2 { get; set; }
    public string Code2OptionId { get; set; }
    public bool IsListEmpty { get; set; }
    public List<Candidate> Candidates { get; set; }
}
