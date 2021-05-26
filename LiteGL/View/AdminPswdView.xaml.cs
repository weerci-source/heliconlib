using LiteGL.CommonSet;
using LiteGL.ViewModels;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace LiteGL.View
{
    /// <summary>
    /// Interaction logic for AlleleDialogView.xaml
    /// </summary>
    public partial class AdminPswdView : Window
    {
        public AdminPswdView(bool isConfirm)
        {
            InitializeComponent();
            this.DataContext = new AdminPswdVM(isConfirm);
        }

        private void Window_TextInput(object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            if (DataContext is AdminPswdVM apv)
                apv.CheckAdminPassword(e.Text);
        }

    }
}
