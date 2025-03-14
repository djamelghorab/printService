// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.EvotingConfig.Register;
using Impression.Bo.VotingCard;
using Impression.Enums;
using Impression.Generated.MunicipalitiesXml;
using System.Collections.Generic;
using System.Linq;

namespace Impression.Business.Municipalities;

public class MunicipalitySearcher
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(MunicipalitySearcher));

    public Municipality GetMunicipality(
        Dictionary<string, Municipality> municipalities,
        VotingCardLayout votingCard)
    {
        Municipality municipality;

        if (votingCard.VoterType == VoterType.SwissAbroad)
        {
            municipality = municipalities.Values.FirstOrDefault(x => x.IsSwissAbroad);

            if (municipality != null)
            {
                return municipality;
            }
        }

        bool success = municipalities.TryGetValue(
            votingCard.MunicipalityId,
            out municipality);

        if (!success)
        {
            Logger.Error(
                Error.MunicipalitySearcherGetMunicipalityNonExistentKey,
                "Key [{0}]",
                votingCard.MunicipalityId);
        }

        return municipality;
    }
}
