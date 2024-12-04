using Impression.Bo.EvotingConfig.Contest;
using System.Collections.Generic;
using System.Linq;

namespace Impression.Business.EvotingConfig.Votes;

public class ReponsesProvider
{
    private readonly Dictionary<string, AnswerType> _reponses;

    public ReponsesProvider()
    {
        _reponses = new Dictionary<string, AnswerType> {
            { "contre-projet", AnswerType.Contreprojet },
            { "contre-proposition", AnswerType.Contreprojet },
            { "gegenentwurf", AnswerType.Contreprojet },
            { "Gegenvorschlag", AnswerType.Contreprojet },

            { "initiative", AnswerType.Initiative },
            { "initiative populaire", AnswerType.Initiative },
            { "Volksinitiative", AnswerType.Initiative },

            { "leer", AnswerType.Blanc },
            { "vide", AnswerType.Blanc },
            { "leerstimme", AnswerType.Blanc },
            { "vote blanc", AnswerType.Blanc },
            { "stichfrage", AnswerType.Blanc },
            { "question subsidiaire", AnswerType.Blanc },

            { "nein", AnswerType.Non },
            { "non", AnswerType.Non },
            { "no", AnswerType.Non },

            { "ja", AnswerType.Oui },
            { "oui", AnswerType.Oui },
            { "sì", AnswerType.Oui },
};

        // les clés DOIVENT être en minuscule, car elles sont comparées en minuscule.
        // On les ajoue donc en minuscule si ce n'est pas le cas.
        string[] keys = _reponses.Keys.ToArray();
        foreach (string key in keys)
        {
            string lowerkey = key.ToLower();
            if (!_reponses.ContainsKey(lowerkey))
            {
                _reponses.Add(lowerkey, _reponses[key]);
            }
        }
    }

    public bool ContainsKey(string key)
    {
        string lowerkey = key.ToLower();
        return _reponses.ContainsKey(lowerkey);
    }

    public AnswerType Get(string key)
    {
        string lowerkey = key.ToLower();

        return _reponses[lowerkey];
    }
}