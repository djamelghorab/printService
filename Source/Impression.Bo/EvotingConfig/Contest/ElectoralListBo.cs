// (c) Copyright 2025 Swiss Post Ltd.

namespace Impression.Bo.EvotingConfig.Contest
{
    public class ElectoralListBo
    {
        public bool IsListEmpty { get; set; }
        public int OrderOfPrecedence { get; set; }
        public bool HasOrderOfPrecedence { get; set; }
        public string CodeIdentifierKey { get; set; }
        public string IndentureNumber { get; set; }
        public LabelLanguageValueBo[] ListDescription { get; set; }
        public LabelLanguageValueBo[] ListDescriptionShort { get; set; }
        public CandidateBo[] Candidates { get; set; }
    }

}
