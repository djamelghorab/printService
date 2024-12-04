using Impression.Generated.EvotingConfig.V60;
using System.Collections.Generic;

namespace Impression.Business.EvotingConfig.Votes;

public static class SortHelper
{
    private static readonly Dictionary<languageType, int> LanguageOrder;

    static SortHelper()
    {
        LanguageOrder = new Dictionary<languageType, int> {
            { languageType.fr, 1 },
            { languageType.de, 2 },
            { languageType.it, 3 },
            { languageType.rm, 4 },
        };
    }

    public static int Compare(answerInformationType x, answerInformationType y)
    {
        return Compare(x.language, y.language);
    }

    internal static int Compare(languageType x, languageType y)
    {
        return LanguageOrder[x].CompareTo(LanguageOrder[y]);
    }
}
