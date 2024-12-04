using Impression.Bo.CarteVote;
using Impression.Bo.EvotingConfig.Register;
using Impression.Enums;
using Impression.Generated.CommunesXml;
using System.Collections.Generic;
using System.Linq;

namespace Impression.Business.Communes;

public class CommuneSearcher
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(CommuneSearcher));

    public Commune GetCommune(Dictionary<string, Commune> communes, CarteVote carteVote)
    {
        Commune commune;

        if (carteVote.TypeElecteur == VoterType.SuisseEtranger)
        {
            commune = communes.Values.FirstOrDefault(x => x.Etranger);

            if (commune != null)
            {
                return commune;
            }
        }

        bool succeeded = communes.TryGetValue(carteVote.NoOfsCommune, out commune);

        if (!succeeded)
        {
            Logger.Error(ErrorEnum.CommuneSearcherGetCommuneNonexistantKey, "Key [{0}]", carteVote.NoOfsCommune);
        }

        return commune;
    }
}
