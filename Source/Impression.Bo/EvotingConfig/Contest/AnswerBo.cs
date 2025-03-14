// (c) Copyright 2025 Swiss Post Ltd.

namespace Impression.Bo.EvotingConfig.Contest
{
    public class AnswerBo
    {
        public string CodeIdentifierKey { get; set; }
        public AnswerType StandardAnswerType { get; set; }
        public LabelLanguageValueBo[] AnswerLabel { get; set; }
    }

}
