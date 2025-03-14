// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Generated.EvotingConfig.V60;
using System.Collections.Generic;

namespace Impression.Business.EvotingConfig.Votes;

public static class SortHelper
{
    private static readonly Dictionary<languageType, int> LanguageOrder = new()
    {
        { languageType.fr, 1 },
        { languageType.de, 2 },
        { languageType.it, 3 },
        { languageType.rm, 4 },
    };

    public static int Compare(
        answerInformationType standard,
        answerInformationType basis)
    {
        return Compare(standard.language, basis.language);
    }

    internal static int Compare(
        languageType standard,
        languageType basis)
    {
        return LanguageOrder[standard].CompareTo(LanguageOrder[basis]);
    }
}
