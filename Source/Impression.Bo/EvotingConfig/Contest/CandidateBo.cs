// (c) Copyright 2025 Swiss Post Ltd.

namespace Impression.Bo.EvotingConfig.Contest
{
    public class CandidateBo
    {
        public CandidateType CandidateType { get; set; }
        public string CodeIdentifierKey { get; set; }
        public string ReferenceOnPosition { get; set; }
        public string FamilyName { get; set; }
        public string CallName { get; set; }
        public LabelLanguageValueBo[] CandidateText { get; set; }
        public LabelLanguageValueBo[] WriteInsText { get; set; }
    }
}
