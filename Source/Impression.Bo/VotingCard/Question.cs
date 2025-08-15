// (c) Copyright 2025 Swiss Post Ltd.

using System.Collections.Generic;

namespace Impression.Bo.VotingCard;

public class Question
{
    public string Number { get; set; }
    public int Position { get; set; }
    public LanguageLabels BallotQuestionTitle { get; set; }
    public LanguageLabels BallotQuestion { get; set; }
    public List<Answer> Answers { get; set; }
    public bool IsTieBreakQuestion { get; set; }
}
