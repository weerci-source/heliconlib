using LiteGL.CommonSet;
using LiteGL.Compute;
using LiteGL.Handlers;
using LiteGL.ViewModels;
using LIteGL.Core.Win;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.ComponentModel.Composition.Hosting;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace LiteGL
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : BaseWindow
    {
        private readonly FixList profileFl;
        private CompositionContainer _container;

        [ImportMany(typeof(IComputeMethod))]
        private IEnumerable<IComputeMethod> _ComputeMethods;

        [ImportMany(typeof(IHelMenu))]
        private IEnumerable<IHelMenu> _HelMenu;


        public MainWindow()
        {
            //System.Threading.Thread.CurrentThread.CurrentUICulture = System.Globalization.CultureInfo.GetCultureInfo("en-US");
            InitializeComponent();
            this.DataContext = new MainVM(mdiPanel);
            profileFl = new FixList(lvProjectProfileView, lvProjectProfileView.SelectedItem, Dispatcher);
        }

        public void LoadPluggers()
        {
            try
            {
                if (!Directory.Exists("plugs"))
                    return;

#if DEBUG
                string[] connectors = Directory.GetDirectories("plugs");
                AggregateCatalog catalog = new AggregateCatalog();
                connectors.ToList().ForEach(connect => catalog.Catalogs.Add(new DirectoryCatalog(connect)));
#else
                var catalog = new AggregateCatalog();
                if (Directory.Exists("plugs"))
                {
                    catalog.Catalogs.Add(new DirectoryCatalog("plugs"));
                }
#endif
                _container = new CompositionContainer(catalog);
                _container.ComposeParts(this);

                if (DataContext is MainVM mv)
                {
                    foreach (IComputeMethod plug in _ComputeMethods)
                    { 
                        Pluggers.ComputeMethods.Add(plug);
                        if (ComputeCommon.IsBlend(plug))
                            mv.BlendPluggs.Add(plug);
                        else
                            mv.RelativePlugs.Add(plug);
                    }

                    foreach (IHelMenu plug in _HelMenu)
                    {
                        Pluggers.HelMenus.Add(plug);
                        //MenuBuilder.MixMenu(mainMenu, plug);
                        //MenuBuilder.MixButton(dpActions, plug);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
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

        private void lv_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DataContext is MainVM mvm)
            {
                mvm.RefreshCommand();
            }
        }
    }
}
