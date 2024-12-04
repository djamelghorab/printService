namespace Impression.Bo.EvotingConfig.Contest
{
    public class ContestBo
    {
        public string Numero { get; set; }
        public string Date { get; set; }
        public AuthorizationBo[] Authorizations { get; set; }
        public VoteBo[] Votations { get; set; }
        public ElectionBo[] Elections { get; set; }
    }
}
