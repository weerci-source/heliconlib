using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace LiteGL.Compute.Converters
{
    public class MethodToWidth : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            IComputeMethod method = (IComputeMethod)value;
            string field = (string)parameter;
            int DEF = 150;

            switch (method.Name)
            {
                case "Blend_two_alleged_persons":
                case "b_method_known_alleged":
                    switch (field)
                    {
                        case "fldThird":
                        case "fldRevers":
                        case "fldReversFormula":
                            return 0;
                        default:
                            return DEF;
                    }
                case "b_method_alleged_unknown":
                    if (field == "fldThird" || field == "fldSecond")
                        return 0;
                    return DEF;
                case "b_method_3_alleged":
                case "b_method_known_2_alleged":
                    switch (field)
                    {
                        case "fldRevers":
                        case "fldReversFormula":
                            return 0;
                        default:
                            return DEF;
                    }
                default:
                    return DEF;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
