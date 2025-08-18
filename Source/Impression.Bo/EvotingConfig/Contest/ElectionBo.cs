// (c) Copyright 2025 Swiss Post Ltd.

namespace Impression.Bo.EvotingConfig.Contest
{
    public class ElectionBo
    {
        public string ElectionIdentification { get; set; }
        public TypeOfElection TypeOfElection { get; set; }
        public CenteredType CenteredType { get; set; }
        public int NumberOfMandates { get; set; }
        public int CandidateAccumulation { get; set; }
        public LabelLanguageValueBo[] ElectionDescription { get; set; }
        public LabelLanguageValueBo[] ElectionDescriptionShort { get; set; }
        public string DomainOfInfluence { get; set; }
        public ElectoralListBo[] Lists { get; set; }
        public int ElectionGroupPosition { get; set; }
    }

}
