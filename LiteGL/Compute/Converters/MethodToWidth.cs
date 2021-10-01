using System;
using System.Globalization;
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

            switch (method.Type)
            {
                case ComputeType.b_allaged_alleged:
                case ComputeType.b_known_alleged:
                    switch (field)
                    {
                        case "fldThird":
                        case "fldRevers":
                        case "fldReversFormula":
                            return 0;
                        default:
                            return DEF;
                    }
                case ComputeType.b_known_alleged_unknown:
                case ComputeType.b_alleged_alleged_unknown:
                    if (field == "fldThird")
                        return 0;
                    return DEF;
                case ComputeType.b_alleged_unknown:
                case ComputeType.b_alleged_unknown_unknown:
                    if (field == "fldThird" || field == "fldSecond")
                        return 0;
                    return DEF;
                case ComputeType.b_alleged_alleged_alleged:
                case ComputeType.b_known_alleged_alleged:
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
