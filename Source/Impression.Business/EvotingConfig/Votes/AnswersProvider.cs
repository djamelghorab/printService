// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.EvotingConfig.Contest;
using System.Collections.Generic;
using System.Linq;

namespace Impression.Business.EvotingConfig.Votes;

public class AnswersProvider
{
    private readonly Dictionary<string, AnswerType> _answers;

    public AnswersProvider()
    {
        _answers = new Dictionary<string, AnswerType>
        {
            { "contre-projet", AnswerType.CounterProposal },
            { "contre-proposition", AnswerType.CounterProposal },
            { "gegenentwurf", AnswerType.CounterProposal },
            { "Gegenvorschlag", AnswerType.CounterProposal },

            { "initiative", AnswerType.Initiative },
            { "initiative populaire", AnswerType.Initiative },
            { "Volksinitiative", AnswerType.Initiative },

            { "leer", AnswerType.Empty },
            { "vide", AnswerType.Empty },
            { "leerstimme", AnswerType.Empty },
            { "vote blanc", AnswerType.Empty },
            { "stichfrage", AnswerType.Empty },
            { "question subsidiaire", AnswerType.Empty },

            { "nein", AnswerType.No },
            { "non", AnswerType.No },
            { "no", AnswerType.No },

            { "ja", AnswerType.Yes },
            { "oui", AnswerType.Yes },
            { "sì", AnswerType.Yes },
        };

        // les clés DOIVENT être en minuscule, car elles sont comparées en minuscule.
        // On les ajoue donc en minuscule si ce n'est pas le cas.
        string[] keys = _answers.Keys.ToArray();

        foreach (string key in keys)
        {
            string lowerKey = key.ToLower();
            if (!_answers.ContainsKey(lowerKey))
            {
                _answers.Add(lowerKey, _answers[key]);
            }
        }
    }

    public bool ContainsKey(string key)
    {
        string lowerKey = key.ToLower();
        return _answers.ContainsKey(lowerKey);
    }

    public AnswerType Get(string key)
    {
        string lowerKey = key.ToLower();

        return _answers[lowerKey];
    }
}