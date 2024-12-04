using Impression.Enums;
using System.Globalization;

namespace Impression.Business.Configuration;

public class Language
{
    private readonly LangueUiEnum _uiLang;

    public Language(LangueUiEnum uiLang)
    {
        _uiLang = uiLang;
    }

    public CultureInfo GetLanguage()
    {
        return _uiLang != LangueUiEnum.UserCulture ? ParseLanguageConfig(_uiLang) : GetLanguageUser();
    }

    internal CultureInfo ParseLanguageConfig(LangueUiEnum uiLang)
    {
        return new CultureInfo(uiLang.ToString().ToLower());
    }

    internal CultureInfo GetLanguageUser()
    {
        var cultureInfo = CultureInfo.CurrentUICulture;
        switch (cultureInfo.TwoLetterISOLanguageName)
        {
            case "fr":
                cultureInfo = new CultureInfo("fr");
                break;
            case "de":
                cultureInfo = new CultureInfo("de");
                break;
            default:
                cultureInfo = new CultureInfo("de");
                break;
        }

        return cultureInfo;
    }
}