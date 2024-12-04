namespace Impression.Bo.EvotingConfig.Contest
{
    public class ElectionBo
    {
        public string ElectionIdentification { get; set; }
        public TypeOfElection TypeOfElection { get; set; }
        public CenteredType CenteredType { get; set; }
        public int NombreSieges { get; set; }
        public int Cumul { get; set; }
        public LabelLanguageValueBo[] ElectionDescription { get; set; }
        public LabelLanguageValueBo[] ElectionDescriptionShort { get; set; }
        public string DomaineDInfluence { get; set; }
        public ListBo[] Listes { get; set; }
    }

}
