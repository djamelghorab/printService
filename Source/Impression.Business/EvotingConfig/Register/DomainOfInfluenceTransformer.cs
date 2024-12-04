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
    public string Transform(authorizationType[] authorizations, string voterAuthorization)
    {
        if (authorizations == null)
        {
            return null;
        }

        var droits = new List<string>();
        bool droitCH = false;
        bool droitFR = false;
        bool droitCO = false;

        foreach (var auth in authorizations)
        {
            if (auth != null)
            {
                if (voterAuthorization == auth.authorizationIdentification)
                {
                    if (HasDroit("CH", auth))
                    {
                        droitCH = true;
                    }
                    if (HasDroit("CT", auth))
                    {
                        droitFR = true;
                    }
                    if (HasDroit("MU", auth))
                    {
                        droitCO = true;
                    }
                }
            }
        }

        if (droitCH)
        {
            droits.Add("CH");
        }
        if (droitFR)
        {
            droits.Add("FR");
        }
        if (droitCO)
        {
            droits.Add("CO");
        }

        return string.Join(" - ", droits);
    }

    private bool HasDroit(string droit, authorizationType authorization)
    {
        if (authorization.authorizationObject == null)
        {
            return false;
        }

        foreach (var authorizationObject in authorization.authorizationObject)
        {
            if (authorizationObject != null
                && authorizationObject.domainOfInfluence != null
                && authorizationObject.domainOfInfluence.domainOfInfluenceType1.ToString().ToUpper() == droit)
            {
                return true;
            }
        }

        return false;
    }
}
