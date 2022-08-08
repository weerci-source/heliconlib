using LiteGL.CommonSet;
using LiteGL.ViewModels;
using LIteGL.Core.Win;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace LiteGL.View
{
    /// <summary>
    /// Interaction logic for ProfileView.xaml
    /// </summary>
    public partial class ProfileView : BaseWindow
    {
        private readonly FixList _ProfileFixList;

        public ProfileView()
        {
            InitializeComponent();
            _ProfileFixList = new FixList(lvProfiles, lvProfiles.SelectedItem, Dispatcher);
        }

        private void HandleDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (this.DataContext is ProfileVM pvm)
                pvm.EditProfileCommand.Execute(null);
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is ProfileVM pvm)
                pvm.DeleteProfileCommand.Execute(lvProfiles.SelectedItems);
        }

        private void lvProfiles_KeyUp(object sender, KeyEventArgs e)
        {
            if (sender is Control ctrl && DataContext is ProfileVM lvm && e.Key == Key.Delete)
            {
                switch (ctrl.Name)
                {
                    case "lvProfiles":
                        lvm.DeleteProfileCommand.Execute(lvProfiles.SelectedItems);
                        _ProfileFixList.ReBound(lvProfiles.SelectedItem);
                        break;
                    default:
                        break;
                }
            }
        }
    }
}
