using LiteGL.ViewModels;
using LIteGL.Core.Win;
using System;
using System.Windows;
using System.Windows.Controls;

namespace LIteGL.Core.MVVM
{
    public static class DialogBehavior
    {
        public static readonly DependencyProperty DialogViewModelsProperty = DependencyProperty.RegisterAttached(
            "DialogViewModels",
            typeof(BaseVM),
            typeof(DialogBehavior),
            new PropertyMetadata(null, OnDialogViewModelsChange));

        private static PlugWindow _DialogWnd;
        private static Window _DialogWindow;

        private static void CloseDialog()
        {
            if (_DialogWnd != null)
            {
                _DialogWnd.DataContext = null;
                _DialogWnd.Close();
                return;
            }

            if (_DialogWindow != null)
            {
                _DialogWindow.DataContext = null;
                _DialogWindow.Close();
                return;
            }

        }

        private static void OnDialogViewModelsChange(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (e.NewValue == null)
            {
                CloseDialog();
                return;
            }

            if (d is Window parentControl0 && e.NewValue is IDialogViewModel dm)
            {
                var resource = Application.Current.TryFindResource(dm.GetType());
                if (resource == null)
                    return;

                if (IsAssignableToGenericType(resource.GetType(), typeof(IDialogBoxPresenter<>)))
                {
                    resource.GetType().GetMethod("Show").Invoke(resource, new object[] { dm });
                    return;
                }
            }

            if (d is Window parentWindow && e.NewValue is BaseVM bvmWin)
            {
                var resource = parentWindow.TryFindResource(bvmWin.GetType());
                if (resource is Window childWin)
                {
                    childWin.DataContext = bvmWin;
                    childWin.Owner = parentWindow;
                    childWin.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                    _DialogWindow = childWin;
                    _DialogWindow.ShowDialog();
                    return;
                }
            }

            if (d is BaseControl parentControl && e.NewValue is BaseVM bvmCtrl)
            {
                var resource = parentControl.TryFindResource(bvmCtrl.GetType());
                if (resource is BaseControl childControl)
                {
                    childControl.DataContext = bvmCtrl;
                    _DialogWnd = PlugWindow.Create(childControl);
                    _DialogWnd.ShowDialog();
                    return;
                }
            }

        }

        public static void SetDialogViewModels(DependencyObject source, BaseVM value)
        {
            source.SetValue(DialogViewModelsProperty, value);
        }

        public static BaseVM GetDialogViewModels(DependencyObject source)
        {
            return (BaseVM)source.GetValue(DialogViewModelsProperty);
        }

        // courtesy James Fraumeni/StackOverflow: http://stackoverflow.com/questions/74616/how-to-detect-if-type-is-another-generic-type/1075059#1075059
        private static bool IsAssignableToGenericType(Type givenType, Type genericType)
        {
            var interfaceTypes = givenType.GetInterfaces();

            foreach (var it in interfaceTypes)
            {
                if (it.IsGenericType && it.GetGenericTypeDefinition() == genericType)
                    return true;
            }

            if (givenType.IsGenericType && givenType.GetGenericTypeDefinition() == genericType)
                return true;

            Type baseType = givenType.BaseType;
            if (baseType == null) return false;

            return IsAssignableToGenericType(baseType, genericType);
        }
    }

}
