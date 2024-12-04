using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Impression.UI.Translation;

/// <summary>
/// https://www.wpftutorial.net/LocalizeMarkupExtension.html
/// </summary>
public class TranslationManager
{
    private static TranslationManager _translationManager;

    public event EventHandler LanguageChanged;

    public ITranslationProvider TranslationProvider { get; set; }

    public CultureInfo CurrentLanguage
    {
        get => CultureInfo.CurrentUICulture;
        set
        {
            if (!value.Equals(CultureInfo.CurrentUICulture))
            {
                CultureInfo.CurrentUICulture = value;
                OnLanguageChanged();
            }
        }
    }

    public IEnumerable<CultureInfo> Languages => TranslationProvider != null ? TranslationProvider.Languages : Enumerable.Empty<CultureInfo>();

    public static TranslationManager Instance
    {
        get
        {
            if (_translationManager == null)
            {
                _translationManager = new TranslationManager();
            }
            return _translationManager;
        }
    }

    private void OnLanguageChanged()
    {
        LanguageChanged?.Invoke(this, EventArgs.Empty);
    }

    public object Translate(string key)
    {
        if (TranslationProvider != null)
        {
            object translatedValue = TranslationProvider.Translate(key, CurrentLanguage);
            if (translatedValue != null)
            {
                return translatedValue;
            }
        }
        return string.Format("!{0}!", key);
    }
}
