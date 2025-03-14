// (c) Copyright 2025 Swiss Post Ltd.

using System.Collections.Generic;

namespace Impression.Bo.VotingCard;

public class Question
{
    public string Number { get; set; }
    public int Position { get; set; }

    public string BallotQuestionFr { get; set; }
    public LanguageLabels BallotQuestionTitle { get; set; }
    public LanguageLabels BallotQuestion { get; set; }
    public List<Answer> Answers { get; set; }

    public string Yes { get; set; }
    public string YesIdentificationCode { get; set; }

    public string No { get; set; }
    public string NoIdentificationCode { get; set; }

    public string Blank { get; set; }
    public string BlankIdentificationCode { get; set; }

    public string Initiative { get; set; }
    public string InitiativeIdentificationCode { get; set; }

    public string CounterProposal { get; set; }
    public string CounterProposalIdentificationCode { get; set; }

    public bool IsGrouped { get; set; }
    public bool IsTieBreakQuestion { get; set; }
}
