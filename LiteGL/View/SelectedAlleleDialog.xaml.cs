using LiteGL.CommonSet;
using LiteGL.Model;
using LiteGL.ViewModels;
using LIteGL.Core.MVVM;
using LIteGL.Core.Win;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace LiteGL.View
{
    /// <summary>
    /// Interaction logic for SelectedAlleleDialog.xaml
    /// </summary>
    public partial class SelectedAlleleDialog : BaseWindow
    {

        public SelectedAlleleDialog()
        {
            InitializeComponent();
        }

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is CheckBox cb && DataContext is GeneTableVM gtm)
                gtm.CheckItemCommand.Execute(cb.Tag);

        }
    }
}
