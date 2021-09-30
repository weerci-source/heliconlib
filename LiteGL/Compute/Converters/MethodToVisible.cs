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
            string field = (string)parameter;

            switch (method.Type)
            {
                case ComputeType.b_allaged_alleged:
                case ComputeType.b_known_alleged:
                case ComputeType.b_alleged_unknown:
                    switch (field)
                    {
                        case "prmThirdCmbx":
                            return Visibility.Collapsed;
                        default:
                            return Visibility.Visible;
                    }
                default:
                    return Visibility.Visible;
            }

        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
