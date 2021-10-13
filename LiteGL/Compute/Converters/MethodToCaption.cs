using LiteGL.CommonSet;
using System;
using System.Globalization;
using System.Windows.Data;

namespace LiteGL.Compute.Converters
{
    public class MethodToCaption : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            IComputeMethod method = (IComputeMethod)value;
            return method.FieldCaption((string)parameter);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
