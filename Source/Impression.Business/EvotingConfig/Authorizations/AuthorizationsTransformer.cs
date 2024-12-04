using Impression.Bo.EvotingConfig.Contest;
using Impression.Generated.EvotingConfig.V60;
using System.Collections.Generic;

namespace Impression.Business.EvotingConfig.Authorizations;

public class AuthorizationsTransformer
{
    public AuthorizationBo[] Transform(authorizationType[] authorizationsInformation)
    {
        var authorizations = new List<AuthorizationBo>();

        if (authorizationsInformation == null)
        {
            return authorizations.ToArray();
        }

        foreach (var authorizationInformation in authorizationsInformation)
        {
            var authorization = Authorization(authorizationInformation);

            authorizations.Add(authorization);
        }

        return authorizations.ToArray();
    }

    private AuthorizationBo Authorization(authorizationType authorizationInformation)
    {
        var authorization = new AuthorizationBo
        {
            authorizationIdentification = authorizationInformation.authorizationIdentification,
            authorizationFromDate = authorizationInformation.authorizationFromDate,
            authorizationToDate = authorizationInformation.authorizationToDate
        };

        return authorization;
    }
}
