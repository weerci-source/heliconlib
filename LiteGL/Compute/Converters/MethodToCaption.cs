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
            string field = (string)parameter;

            switch (field)
            {
                case "prmZeroName":
                    return method.Profiles[0].Caption;
                case "prmFirstName":
                    return method.Count > 1 ? method.Profiles[1].Caption: string.Empty;
                case "prmSecondName":
                    return method.Count > 2 ? method.Profiles[2].Caption : string.Empty;
                case "prmThirdName":
                    return method.Count > 3 ? method.Profiles[3].Caption : string.Empty;
                case "prmFourthName":
                    return method.Count > 4 ? method.Profiles[4].Caption : string.Empty;
                case "fldReversFormula":
                    return Common.Res.CompareWindow_ReverseF;
                case "fldRevers":
                    return Common.Res.CompareWindow_ResultR_1;
                case "fldResult":
                    switch (method.Type)
                    {
                        case ComputeType.b_allaged_alleged:
                        case ComputeType.b_known_alleged:
                        case ComputeType.b_alleged_alleged_alleged:
                        case ComputeType.b_known_alleged_alleged:
                            return Common.Res.CompareWindow_Result;
                        default:
                            return Common.Res.CompareWindow_ResultD_1;
                    }
                case "fldFormula":
                    switch (method.Type)
                    {
                        case ComputeType.b_allaged_alleged:
                        case ComputeType.b_known_alleged:
                        case ComputeType.b_alleged_alleged_alleged:
                        case ComputeType.b_known_alleged_alleged:
                            return Common.Res.CompareWindow_Formula;
                        default:
                            return Common.Res.CompareWindow_DirectF;
                    }
                default:
                    return string.Empty;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
