using Impression.Bo.CarteVote;
using Impression.Enums;


namespace Impression.Business.EvotingConfig.Contest;

public class ContestValidator
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(ContestValidator));

    //Le bool est utile surtout pour les tests unitaires
    public bool Valid(CarteVote c)
    {
        bool hasElection = c.Elections != null && c.Elections.Count > 0;

        bool hasVotation = c.GroupeVotation != null && c.GroupeVotation.Count > 0;

        if (!hasElection && !hasVotation)
        {
            Logger.Error(ErrorEnum.ScrutinValidatorValidNeitherElectionNorVotation,
                "Reference : {0}", c.Reference);

            return false;
        }

        return true;
    }
}