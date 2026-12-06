using System.Globalization;
using System.Windows.Data;
using Chipher.Helpers;

namespace Chipher.Converters;

public class BytesToImageConverter : IValueConverter
{
    public object? Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is byte[] bytes)
            return ImageHelper.BytesToImage(bytes);
        
        return null;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}