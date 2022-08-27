using LiteGL.CommonSet;
using LiteGL.Data;
using LiteGL.Handlers;
using LiteGL.View;
using LiteGL.ViewModels;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;

namespace LiteGL
{

    /// <summary>
    /// Interaction logic for App.xaml
    /// 4nX-zKG-rmR-DQa
    /// </summary>
    public partial class App : Application
    {
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            // Загружаются ресурсы
            try
            {
                Hooks.SetHook();
                Common.Res.Load();
                PluggersRes.LoadResoruces();
                Fb.UpdateDb();
                SC.Run();
            }
            catch (System.Exception err)
            {
                ErrorHandling.ToLog(err);
                MessageBox.Show(err.Message, "LiteGL", MessageBoxButton.OK, MessageBoxImage.Error);
                Process.GetCurrentProcess().Kill();
            }

#if TRIAL
            MainWindow main = new MainWindow();
            main.LoadPluggers();
            main.Show();
            SCHandler.Item.ActivateAdmin(false);
            SCHandler.Item.ActivateModerator(false);

            Trial.Check();


#elif NACCESS
            MainWindow main = new MainWindow();
            main.LoadPluggers();
            main.Show();
            SCHandler.Item.ActivateAdmin(true);
            SCHandler.Item.ActivateModerator(true);
#else
            Current.ShutdownMode = ShutdownMode.OnMainWindowClose;

            bool b1 = SC.Item.IsFirstStart;
            bool b2 = SC.Item.IsValid;

            if (!b1 && b2)
            {
                MainWindow main = new MainWindow();
                Current.MainWindow = main;
                main.LoadPluggers();
                main.Show();
            }
            else
            {
                AdminPswdView login = new AdminPswdView(!b1 && !b2);
                Current.MainWindow = login;
                if (login.DataContext is AdminPswdVM adm)
                    adm.LoginSuccessful += Login_LoginSuccessful;
                login.Show();
            }
#endif
        }

        private void Application_Exit(object sender, ExitEventArgs e)
        {
            Hooks.UnhookWindowsHookEx(Hooks.HookID);
        }

        private void Login_LoginSuccessful(object sender, System.EventArgs e)
        {
            MainWindow main = new MainWindow();
            Current.MainWindow = main;
            main.LoadPluggers();
            main.Show();
            App.Current.Windows[0].Close();
        }

        private void Application_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            ErrorHandling.Handle(e.Exception);
            e.Handled = true;
        }

        private void Split_V_MousEnter(object sender, System.Windows.Input.MouseEventArgs e)
        {
            if (App.Current.MainWindow.Cursor != Cursors.Wait)
                Mouse.OverrideCursor = Cursors.SizeWE;
        }

        private void Split_H_MousEnter(object sender, System.Windows.Input.MouseEventArgs e)
        {
            if (App.Current.MainWindow.Cursor != Cursors.Wait)
                Mouse.OverrideCursor = Cursors.SizeNS;
        }

        private void Split_MouseLeave(object sender, MouseEventArgs e)
        {
            if (App.Current.MainWindow.Cursor != Cursors.Wait)
                Mouse.OverrideCursor = Cursors.Arrow;
        }

        private void HelpButton_Click(object sender, RoutedEventArgs e)
        {
            System.Windows.Forms.Help.ShowHelp(null, Common.Help.File, System.Windows.Forms.HelpNavigator.Topic, Common.Help.ProfileWork);
        }
    }
}
