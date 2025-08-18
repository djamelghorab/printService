// (c) Copyright 2025 Swiss Post Ltd.

namespace Impression.Bo.EvotingConfig.Contest
{
    public class VoteBo
    {
        public string VoteIdentification { get; set; }
        public int VotePosition { get; set; }
        public string DomainOfInfluence { get; set; }
        public LabelLanguageValueBo[] VoteDescription { get; set; }
        public QuestionBo[] Questions { get; set; }
    }
}
