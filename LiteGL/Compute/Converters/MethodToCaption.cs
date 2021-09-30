using LiteGL.CommonSet;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
                case "prmFirstName":
                    return method.Profiles[1].Caption;
                case "prmSecondName":
                    return method.Profiles[2].Caption;
                case "prmThirdName":
                    return method.Count > 3 ? method.Profiles[3].Caption : string.Empty;
                case "fldReversFormula":
                    return Common.Res.CompareWindow_ReverseF;
                case "fldRevers":
                    return Common.Res.CompareWindow_ResultR_1;
                case "fldResult":
                    switch (method.Name)
                    {
                        case "Blend_two_alleged_persons":
                        case "b_method_known_alleged":
                        case "b_method_known_2_alleged":
                        case "b_method_3_alleged":
                            return Common.Res.CompareWindow_Result;
                        default:
                            return Common.Res.CompareWindow_ResultD_1;
                    }
                case "fldFormula":
                    switch (method.Name)
                    {
                        case "Blend_two_alleged_persons":
                        case "b_method_known_alleged":
                        case "b_method_known_2_alleged":
                        case "b_method_3_alleged":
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
