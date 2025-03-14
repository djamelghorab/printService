// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Enums;
using System.Globalization;

namespace Impression.CantonConfiguration;

public class Language
{
    private readonly LanguageUi _uiLang;

    public Language(LanguageUi uiLang)
    {
        _uiLang = uiLang;
    }

    public CultureInfo GetLanguage()
    {
        return _uiLang != LanguageUi.UserCulture ? ParseLanguageConfig(_uiLang) : GetLanguageUser();
    }

    internal CultureInfo ParseLanguageConfig(LanguageUi uiLang)
    {
        return new CultureInfo(uiLang.ToString().ToLower());
    }

    internal CultureInfo GetLanguageUser()
    {
        var cultureInfo = CultureInfo.CurrentUICulture;
        cultureInfo = cultureInfo.TwoLetterISOLanguageName switch
        {
            "fr" => new CultureInfo("fr"),
            "de" => new CultureInfo("de"),
            _ => new CultureInfo("de"),
        };
        return cultureInfo;
    }
}