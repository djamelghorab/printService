// (c) Copyright 2025 Swiss Post Ltd.

using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Impression.UI.Converters;

public class CapitalizeFirstCharConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value == null || string.IsNullOrEmpty(value.ToString()))
        {
            return string.Empty;
        }

        string key = value.ToString();

        return key.ToUpper()[0] + key.Substring(1);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return DependencyProperty.UnsetValue;
    }
}
