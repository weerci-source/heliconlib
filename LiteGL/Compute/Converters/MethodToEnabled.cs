using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace LiteGL.Compute.Converters
{
    public class MethodToEnabled : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            IComputeMethod method = (IComputeMethod)value;
            string field = (string)parameter;

            switch (method.Name)
            {
                case "b_method_alleged_unknown":
                    switch (field)
                    {
                        case "prmSecondCmbx":
                            return false;
                        default:
                            return true;
                    }
                case "b_method_2_alleged_unknown":
                case "b_method_known_alleged_unknown":
                    switch (field)
                    {
                        case "prmThirdCmbx":
                            return false;
                        default:
                            return true;
                    }
                default:
                    return true;
            }

        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
