using LiteGL.CommonSet;
using LiteGL.Handlers;
using LiteGL.ViewModels;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace LiteGL
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly FixList profileFl;

        public MainWindow()
        {
            //System.Threading.Thread.CurrentThread.CurrentUICulture = System.Globalization.CultureInfo.GetCultureInfo("en-US");
            InitializeComponent();
            this.DataContext = new MainVM(mdiPanel);
            profileFl = new FixList(lvProjectProfileView, lvProjectProfileView.SelectedItem, Dispatcher);
        }

        private void HandleProfileDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (this.DataContext is MainVM mvm && sender is ListViewItem lv)
                mvm.OpenProjectProfileForm.Execute(lv);
        }

        private void HandleProfileFFDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (this.DataContext is MainVM mvm && sender is ListViewItem lv)
                mvm.OpenProfileForm.Execute(lv);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var cm = ContextMenuService.GetContextMenu(sender as DependencyObject);
            if (cm == null)
            {
                return;
            }
            cm.Placement = PlacementMode.Bottom;
            cm.PlacementTarget = sender as UIElement;
            cm.IsOpen = true;
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            base.OnClosing(e);
            if (this.DataContext is MainVM mvm)
            {
                e.Cancel = mvm.CancelCloseProject();
            }
            if (!e.Cancel)
                SCHandler.Item.Dispose(this.DataContext as MainVM);
        }

        private void Image_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (this.DataContext is MainVM mvm)
            {
                Mouse.OverrideCursor = Cursors.Wait;

                try
                {
                    mvm.OpenEqualProfileCommand.Execute(lvProjectProfileView.SelectedItem);
                }
                finally
                {
                    Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
                }
            }
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainVM mvm)
            {
                mvm.DeleteProfileCommand.Execute(lvProjectProfileView.SelectedItems);
                profileFl.ReBound(lvProjectProfileView.SelectedItem);
            }
        }

        private void lvProjectProfileView_KeyUp(object sender, KeyEventArgs e)
        {
            if (sender is Control ctrl && DataContext is MainVM mvm && e.Key == Key.Delete)
            {
                switch (ctrl.Name)
                {
                    case "lvProjectProfileView":
                        mvm.DeleteProfileCommand.Execute(lvProjectProfileView.SelectedItems);
                        profileFl.ReBound(lvProjectProfileView.SelectedItem);
                        break;
                    default:
                        break;
                }
            }

        }

    }
}
