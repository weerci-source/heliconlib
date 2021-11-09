using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace LiteGL.Compute.Converters
{
    public class MethodToVisible : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            IComputeMethod method = (IComputeMethod)value;
            return method.Fields.Contains((ComputeFields)parameter) ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
