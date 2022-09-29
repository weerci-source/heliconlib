using LiteGL.CommonSet;
using LiteGL.Compute;
using LiteGL.Model;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace LiteGL.Converters
{

    public static class Converters
    {
        public static ProfileNameWithCountPersonConverter ProfileNameWithCountPersonConverter { get; } = new ProfileNameWithCountPersonConverter();

        public static ProfileNameNotSaved ProfileNameNotSaved { get; } = new ProfileNameNotSaved();

        public static ConvertMutantIsReadOnly ConvertMutantIsReadOnly { get; } = new ConvertMutantIsReadOnly();

        /// <summary>
        /// Converts bool to visible, if bool, then visible, otherwise collapsed
        /// </summary>
        public static ConvertBoolToVisible ConvertBoolToVisible { get; } = new ConvertBoolToVisible();

        /// <summary>
        /// Converts string to bool, if string is empty or null, then return false, otherwise true
        /// </summary>
        public static ConvertEmptyStringToBool ConvertEmptyStringToBool { get; } = new ConvertEmptyStringToBool();

        /// <summary>
        /// Converts null to bool, if value is null, then return false, otherwise true
        /// </summary>
        public static ConvertNullToBool ConvertNullToBool { get; } = new ConvertNullToBool();

        /// <summary>
        /// Converts string to Visiable, if string is empty or null, then return Collapsed, otherwise Visiable
        /// </summary>
        public static ConvertListStringToVisible ConvertListStringToVisible { get; } = new ConvertListStringToVisible();

        public static ConvertOutFormatToValue ConvertOutFormatToValue { get; } = new ConvertOutFormatToValue();

        public static ConvertMethodToTotalWidth ConvertMethodToTotalWidth { get; } = new ConvertMethodToTotalWidth();

        public static AccessLevelToVisibilityConverter AccessLevelToVisibilityConverter { get; } = new AccessLevelToVisibilityConverter();

        public static MainTitleToProjectNameConverter MainTitleToProjectName { get; } = new MainTitleToProjectNameConverter();
    }

    public class ProfileNameNotSaved : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Profile profile)
                return profile.TypeId == 0 ? profile.Name + PluggersRes.profile_not_saved_profile : profile.Name;

            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();

            
        }
    }

    public class MainTitleToProjectNameConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
                return PluggersRes.main_menu_new_project;
            else
                return $"{PluggersRes.project_title}: '{Path.GetFileNameWithoutExtension(value.ToString())}'";

        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    public class ConvertMutantIsReadOnly : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (int)value != 5;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    public class ConvertBoolToVisible : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (bool)value ? Visibility.Visible : Visibility.Collapsed;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    public class ConvertEmptyStringToBool : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (string)value != string.Empty;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    public class ConvertListStringToVisible : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is List<string> ls)
            {
                return ls.Count() > 0 ? Visibility.Visible : Visibility.Collapsed;
            }
            return Visibility.Collapsed;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    public class ConvertNullToBool : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value != null;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    public class ConvertOutFormatToValue : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string method = (string)value;
            string field = (string)parameter;

            switch (method)
            {
                case "Blend_two_alleged_persons":
                    switch (field)
                    {
                        case "fldResult":
                            return Common.Res.CompareWindow_Result;
                        case "fldFormula":
                            return Common.Res.CompareWindow_Formula;
                        default:
                            return string.Empty;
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

    public class ConvertMethodToTotalWidth : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            ListView lv = (ListView)value;
            GridView gv = lv.View as GridView;
            return gv.Columns.Select(n => n.Width).Aggregate((n, next) => n + next);
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    public class AccessLevelToVisibilityConverter : IMultiValueConverter
    {
        //<MultiBinding Converter = "{x:Static cnv:Converters.AccessLevelToVisibilityConverter}" >
        //    <Binding RelativeSource="{RelativeSource Mode=FindAncestor, AncestorType=ListView}"/>
        //    <Binding RelativeSource = "{RelativeSource Mode=FindAncestor, AncestorType=ListViewItem}" />
        //</ MultiBinding >
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            return values.All(v => (v is bool && (bool)v))
                ? Visibility.Visible
                : Visibility.Hidden;
        }

        public object[] ConvertBack(
            object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}

public class ProfileNameWithCountPersonConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (parameter != null && parameter.ToString() == "EN")
            return ((DateTime)value).ToString("MM-dd-yyyy");

        return ((DateTime)value).ToString("dd.MM.yyyy");
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return DependencyProperty.UnsetValue;
    }

}

