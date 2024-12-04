namespace Impression.Bo.EvotingConfig.Contest
{
    public class VoteBo
    {
        public string VoteIdentification { get; set; }
        public int ContestIdentifier { get; set; }
        public int NoCommune { get; set; }
        public bool NoCommuneSpecified { get; set; }
        public int NoObjet { get; set; }
        public string CodeObjet { get; set; }
        public Complexity Complexite { get; set; }
        public string Libelle { get; set; }
        public LabelLanguageValueBo[] BallotQuestionTitle { get; set; }
        public LabelLanguageValueBo[] BallotQuestion { get; set; }
        public AnswerBo[] Reponses { get; set; }
        public string DomaineDInfluence { get; set; }
        public LabelLanguageValueBo[] VoteDescription { get; set; }
        public bool IsTieBreakQuestion { get; set; }
    }

}
