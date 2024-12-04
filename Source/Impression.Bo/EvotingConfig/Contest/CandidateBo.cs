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
    }

}
