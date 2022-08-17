using LiteGL.CommonSet;
using LiteGL.ViewModels;
using LIteGL.Core.Ordinary;
using LIteGL.Core.Win;
using System;
using System.Collections.Generic;
using System.Linq;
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

        private static List<Window> _Windows = new List<Window>();

        public static void RemoveDialog()
        {
            if (_Windows.Count > 0)
                _Windows.Remove(_Windows.Last());
        }

        private static void OnDialogViewModelsChange(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (e.NewValue == null)
            {
                _Windows.Last().Close();
                return;
            }

            // Условие для стандратных диалогов Windows (OpenFile, OpenFolder и т.д.)
            if (e.NewValue is IDialogViewModel dm)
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

            // Условие для mdi окон, которые являются фреймами
            if (d is FrameControl frameControl && e.NewValue is BaseVM bvmF)
            {
                var resource = frameControl.TryFindResource(bvmF.GetType());
                if (resource is Window childWin)
                {
                    childWin.DataContext = bvmF;
                    childWin.Owner = CommonRouting.Get.GetMainWindow();
                    childWin.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                    _Windows.Add(childWin);
                    childWin.ShowDialog();
                    return;
                }
            }

            // Условие для пользовательских интерфейсов, которые являются плагинами и должны встраивать свой интерфейс в окно, 
            // проедоставляемое основным приложением (хостом) для плагина
            if (d is BaseControl parentControl && e.NewValue is BaseVM bvmCtrl)
            {
                var resource = parentControl.TryFindResource(bvmCtrl.GetType());
                if (resource is BaseControl childControl)
                {
                    childControl.DataContext = bvmCtrl;
                    _Windows.Add(PlugWindow.Create(childControl));
                    _Windows.Last().ShowDialog();
                    return;
                }
                if (resource is BaseWindow childWin)
                {
                    childWin.DataContext = bvmCtrl;
                    childWin.Owner = CommonRouting.Get.GetMainWindow();
                    childWin.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                    _Windows.Add(childWin);
                    childWin.ShowDialog();
                    return;
                }
            }


            if (d is Window parentWindow && e.NewValue is BaseVM bvmWin)
            {
                var resource = parentWindow.TryFindResource(bvmWin.GetType());
                if (resource is Window childWin )
                {
                    childWin.DataContext = bvmWin;
                    childWin.Owner = parentWindow;
                    childWin.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                    _Windows.Add(childWin);
                    childWin.ShowDialog();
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
