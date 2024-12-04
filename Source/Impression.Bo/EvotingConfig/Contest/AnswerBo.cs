namespace Impression.Bo.EvotingConfig.Contest
{
    public class AnswerBo
    {
        public string CodeIdentifierKey { get; set; }
        public AnswerType Reponse { get; set; }
        public LabelLanguageValueBo[] AnswerInfo { get; set; }
    }

}
