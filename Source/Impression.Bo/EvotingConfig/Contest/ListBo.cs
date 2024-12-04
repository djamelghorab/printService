namespace Impression.Bo.EvotingConfig.Contest
{
    public class ListBo
    {
        public bool ListEmpty { get; set; }
        public int Ordre { get; set; }
        public bool OrdreSpecified { get; set; }
        public string CodeIdentifierKey { get; set; }
        public string NoOfficiel { get; set; }
        public LabelLanguageValueBo[] ListDescription { get; set; }
        public LabelLanguageValueBo[] ListDescriptionShort { get; set; }
        public CandidateBo[] Candidats { get; set; }
    }

}
