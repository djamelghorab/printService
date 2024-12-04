using Impression.Generated.EvotingConfig.V60;
using System.Collections.Generic;

namespace Impression.Business.EvotingConfig.Register;

public class DomainOfInfluenceTransformer
{
    // 20160628
    // Selon les nouvelles spécifications, on ne veut citer uniquement les
    // domaines d'influences des niveau fédéral, cantonal et communal.
    // Et plutôt que d'avoir la valeur 
    // CT (Canton) on veut FR (Fribourg)
    // Mu (Commune) on veut CO (Commune)
    // Les autres domaines d'influences tel que BZ (Bezirk soit District) et
    // autres ne doivent plus apparaîtres.
    public string Transform(authorizationType[] authorizationTypes, string voterAuthorization)
    {
        if (authorizationTypes == null)
        {
            return null;
        }

        var authorizations = new List<string>();
        bool authorizationCH = false;
        bool authorizationFR = false;
        bool authorizationCO = false;

        foreach (var authorizationType in authorizationTypes)
        {
            CheckAuthorizationType(
                authorizationType,
                voterAuthorization,
                ref authorizationCH,
                ref authorizationFR,
                ref authorizationCO);
        }

        if (authorizationCH)
        {
            authorizations.Add("CH");
        }
        if (authorizationFR)
        {
            authorizations.Add("FR");
        }
        if (authorizationCO)
        {
            authorizations.Add("CO");
        }

        return string.Join(" - ", authorizations);
    }

    private void CheckAuthorizationType(
        authorizationType authorizationType,
        string voterAuthorization,
        ref bool authorizationCH,
        ref bool authorizationFR,
        ref bool authorizationCO)
    {
        if (authorizationType != null && voterAuthorization == authorizationType.authorizationIdentification)
        {
            if (HasAuthorization("CH", authorizationType))
            {
                authorizationCH = true;
            }
            if (HasAuthorization("CT", authorizationType))
            {
                authorizationFR = true;
            }
            if (HasAuthorization("MU", authorizationType))
            {
                authorizationCO = true;
            }
        }
    }

    private bool HasAuthorization(string authorization, authorizationType authorizationType)
    {
        if (authorizationType.authorizationObject == null)
        {
            return false;
        }

        foreach (var authorizationObject in authorizationType.authorizationObject)
        {
            if (authorizationObject != null
                && authorizationObject.domainOfInfluence != null
                && authorizationObject.domainOfInfluence.domainOfInfluenceType1.ToString().Equals(authorization, System.StringComparison.CurrentCultureIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }
}
