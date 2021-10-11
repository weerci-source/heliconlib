using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Data;
using System.Windows.Controls;

namespace LiteGL.Compute.Converters
{
    public class MethodToWidth : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Вычисляем ширину по всем столбцам
            if (parameter == null)
            {
                if (value is ListView lv)
                    if (lv.View is GridView gv)
                        return gv.Columns.Select(n=>n.Width).Aggregate((n, next) => n + next);
                return 0;
            }

            IComputeMethod method = (IComputeMethod)value;
            string field = (string)parameter;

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
                            return fieldWidth[field];
                    }
                case ComputeType.b_known_alleged_unknown:
                case ComputeType.b_alleged_alleged_unknown:
                    if (field == "fldThird")
                        return 0;
                    return fieldWidth[field];
                case ComputeType.b_alleged_unknown:
                case ComputeType.b_alleged_unknown_unknown:
                    if (field == "fldThird" || field == "fldSecond")
                        return 0;
                    return fieldWidth[field];
                case ComputeType.b_alleged_alleged_alleged:
                case ComputeType.b_known_alleged_alleged:
                    switch (field)
                    {
                        case "fldRevers":
                        case "fldReversFormula":
                            return 0;
                        default:
                            return fieldWidth[field];
                    }
                case ComputeType.r_direct:
                    switch (field)
                    {
                        case "fldSecond":
                        case "fldThird":
                        case "fldFourth":
                            return 0;
                        default:
                            break;
                    }
                    switch (ComputeCommon.SelectedOptions(method))
                    {
                        case ComputeOptionType.p:
                            switch (field)
                            {
                                case "fldRevers":
                                case "fldReversFormula":
                                    return 0;
                                default:
                                    return fieldWidth[field];
                            }
                        default:
                            return fieldWidth[field];
                    }
                    break;
                default:
                    return fieldWidth[field];
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }

        private Dictionary<string, int> fieldWidth = new Dictionary<string, int>
        {
            { "fldLocuses", 100 },
            { "fldBlend", 110 },
            { "fldFirst", 105 },
            { "fldSecond", 105 },
            { "fldThird", 105 },
            { "fldFourth", 105 },
            { "fldFreq", 150 },
            { "fldFormula", 210 },
            { "fldReversFormula", 210 },
            { "fldResult", 110 },
            { "fldRevers", 210 },
        };
    }
}
