// (c) Copyright 2025 Swiss Post Ltd.

using System.Collections.Generic;
using System.Globalization;

namespace Impression.UI.Translation;

public interface ITranslationProvider
{
    string Translate(string key, CultureInfo cultureInfo);
    IEnumerable<CultureInfo> Languages { get; }
}
