// (c) Copyright 2025 Swiss Post Ltd.

using System;
using System.Globalization;
using System.Windows.Data;

namespace Impression.UI.Converters;

public class DontPrintZeroConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        int valueToInt = (int)value;

        return valueToInt == 0 ? string.Empty : value;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        string valueToString = (string)value;

        return string.IsNullOrEmpty(valueToString) ? 0 : value;
    }
}
