using LiteGL.CommonSet;
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace LiteGL.Compute.Converters
{
    public class ComputeTableToTotal : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            ComputeRows method = (ComputeRows)value;
            string field = (string)parameter;

            switch (field)
            {
                case "totalCaption":
                    {
                        if (method.obj2 is string s && s == "First")
                            return Common.Res.CompareWindow_Total;
                        else
                        {
                            if (ComputeCommon.SelectedOptions(method.Parent.ComputeMethod) == ComputeOptionType.lr)
                                return Common.Res.CompareWindow_ResultLR_1;
                            else
                                return Common.Res.CompareWindow_Inverse;
                        }
                    }
                case "totalFirstResult":
                    {
                        if (method.obj2 is string s && s == "First")
                            return method.Parent.Direct.ToString("E3");
                        else
                        {
                            if (ComputeCommon.SelectedOptions(method.Parent.ComputeMethod) == ComputeOptionType.lr)
                                return string.Empty;
                            else
                                return method.Parent.InvertDirect.ToString("E3");
                        }
                    }
                case "totalSecondResult":
                    {
                        if (method.obj2 is string s && s == "First")
                            return method.Parent.Reverse.ToString("E3");
                        else
                            return method.Parent.LR.ToString("E3");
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
