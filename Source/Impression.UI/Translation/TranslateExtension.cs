// (c) Copyright 2025 Swiss Post Ltd.

using System;
using System.Windows.Data;
using System.Windows.Markup;

namespace Impression.UI.Translation;

/// <summary>
/// https://www.wpftutorial.net/LocalizeMarkupExtension.html
/// </summary>
public class TranslateExtension : MarkupExtension
{
    [ConstructorArgument("key")]
    public string Key { get; set; }

    public TranslateExtension(string key)
    {
        Key = key;
    }

    public override object ProvideValue(IServiceProvider serviceProvider)
    {
        var binding = new Binding("Value")
        {
            Source = new TranslationData(Key)
        };
        return binding.ProvideValue(serviceProvider);
    }
}
