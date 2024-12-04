namespace Impression.Bo.EvotingConfig.Contest
{
    public class CandidateBo
    {
        public CandidateType CandidatType { get; set; }
        public string CodeIdentifierKey { get; set; }
        public string NoOfficiel { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public LabelLanguageValueBo[] CandidateText { get; set; }
    }

}
