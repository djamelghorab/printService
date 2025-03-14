// (c) Copyright 2025 Swiss Post Ltd.

namespace Impression.Bo.EvotingConfig.Contest
{
    public class QuestionBo
    {
        public string VoteIdentification { get; set; }
        public int Position { get; set; }
        public string Number { get; set; }
        public Complexity Complexity { get; set; }
        public string BallotQuestionFr { get; set; }
        public LabelLanguageValueBo[] BallotQuestionTitle { get; set; }
        public LabelLanguageValueBo[] BallotQuestion { get; set; }
        public AnswerBo[] Answers { get; set; }
        public string DomainOfInfluence { get; set; }
        public LabelLanguageValueBo[] VoteDescription { get; set; }
        public bool IsTieBreakQuestion { get; set; }
    }

}
