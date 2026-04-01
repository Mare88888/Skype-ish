using System;
using System.Globalization;
using System.Windows.Data;

namespace Interakcija_Clovek_Racunalnik;

public class NotNullToBooleanConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object parameter, CultureInfo culture)
    {
        return value != null;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
} 