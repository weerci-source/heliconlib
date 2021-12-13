using HLibCore.Extensions;
using HLibCore.Win;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace HLibCore.MVVM
{
    public static class DialogBehavior
    {
        public static readonly DependencyProperty DialogViewModelsProperty = DependencyProperty.RegisterAttached(
            "DialogViewModels",
            typeof(BaseVM),
            typeof(DialogBehavior),
            new PropertyMetadata(null, OnDialogViewModelsChange));

        private static PlugWindow _DialogWnd;

        private static void CloseDialog()
        {
            if (_DialogWnd != null)
            {
                _DialogWnd.DataContext = null;
                _DialogWnd.Close();
            }
        }

        private static void OnDialogViewModelsChange(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (e.NewValue == null)
            {
                CloseDialog();
                return;
            }

            if (d is BaseControl parentControl && e.NewValue is BaseVM bvm)
            {
                var resource = parentControl.TryFindResource(bvm.GetType());
                if (resource is BaseControl childControl)
                {
                    childControl.DataContext = bvm;
                    _DialogWnd = PlugWindow.Create(childControl);
                    _DialogWnd.ShowDialog();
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

    }

}
