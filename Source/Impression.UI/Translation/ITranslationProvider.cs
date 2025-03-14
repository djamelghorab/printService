// (c) Copyright 2025 Swiss Post Ltd.

using System.Collections.Generic;
using System.Globalization;

namespace Impression.UI.Translation;

/// <summary>
/// https://www.wpftutorial.net/LocalizeMarkupExtension.html
/// </summary>
public interface ITranslationProvider
{
    object Translate(string key, CultureInfo cultureInfo);

    IEnumerable<CultureInfo> Languages { get; }
}
