using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;
using System.Windows.Interop;
using System.Runtime.InteropServices;
using System.Windows.Media;
using System.Collections;
using LIteGL.Core;
using LIteGL.Core.Ordinary;
using LIteGL.Core.Win;
using LiteGL;
using LiteGL.Model;
using LiteGL.Core.Extensions;

namespace HelWidowStyle.CustomizedWindow
{
    internal static class LocalExtensions
    {
        public static void ForWindowFromTemplate(this object templateFrameworkElement, Action<Window> action)
        {
            Window window = ((FrameworkElement)templateFrameworkElement).TemplatedParent as Window;
            if (window != null) action(window);
        }

        public static IntPtr GetWindowHandle(this Window window)
        {
            WindowInteropHelper helper = new WindowInteropHelper(window);
            return helper.Handle;
        }

        public static Window GetWindow(this object templateFrameworkElement)
        {
            return ((FrameworkElement)templateFrameworkElement).TemplatedParent as Window;
        }
    }

    public partial class HelWindowStyle
    {
        void HelpClick(object sender, RoutedEventArgs e)
        {
            if (sender.GetWindow() is BaseWindow bw)
            {
                Routine.HelpCommand.Execute(bw.Help);
            }
        }

        void UserMessageClick(object sender, RoutedEventArgs e)
        {
            Routine.UserMessagesShowCommand.Execute(null);
        }

        void CloseButtonClick(object sender, RoutedEventArgs e)
        {
            sender.ForWindowFromTemplate(w => SystemCommands.CloseWindow(w));
        }

        void MinButtonClick(object sender, RoutedEventArgs e)
        {
            sender.ForWindowFromTemplate(w => SystemCommands.MinimizeWindow(w));
        }

        void MaxButtonClick(object sender, RoutedEventArgs e)
        {
            sender.ForWindowFromTemplate(w =>
            {
                if (w.WindowState == WindowState.Maximized) SystemCommands.RestoreWindow(w);
                else SystemCommands.MaximizeWindow(w);
            });
        }

        void IconMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount > 1)
                sender.ForWindowFromTemplate(w => SystemCommands.CloseWindow(w));
        }

        void IconMouseUp(object sender, MouseButtonEventArgs e)
        {
            var element = sender as FrameworkElement;
            var point = element.PointToScreen(new Point(element.ActualWidth / 2, element.ActualHeight));
            sender.ForWindowFromTemplate(w => SystemCommands.ShowSystemMenu(w, point));
        }

        void WindowLoaded(object sender, RoutedEventArgs e)
        {
            ((Window)sender).StateChanged += WindowStateChanged;
        }

        void WindowStateChanged(object sender, EventArgs e)
        {
            var w = ((Window)sender);
            var handle = w.GetWindowHandle();
            var containerBorder = (Border)w.Template.FindName("PART_Container", w);

            if (w.WindowState == WindowState.Maximized)
            {
                // Make sure window doesn't overlap with the taskbar.
                var screen = System.Windows.Forms.Screen.FromHandle(handle);
                if (screen.Primary)
                {
                    containerBorder.Padding = new Thickness(
                        SystemParameters.WorkArea.Left + 7,
                        SystemParameters.WorkArea.Top + 7,
                        (SystemParameters.PrimaryScreenWidth - SystemParameters.WorkArea.Right) + 7,
                        (SystemParameters.PrimaryScreenHeight - SystemParameters.WorkArea.Bottom) + 5);
                }
            }
            else
            {
                containerBorder.Padding = new Thickness(7, 7, 7, 5);
            }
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

        private void PopVisibleChange(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (sender is TextBox tbx && (bool)e.NewValue)
            {
                tbx.Focus();
                tbx.SelectAll();
            }
        }

        private void PopKeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (sender is TextBox tbx && tbx.Tag is Population pop)
            {
                switch (e.Key)
                {
                    case System.Windows.Input.Key.Escape:
                        pop.SetValue(WpfExtensions.IsEditItemProperty, false);
                        tbx.Text = pop.Name;
                        break;
                    case System.Windows.Input.Key.Enter:
                        pop.Name = tbx.Text;
                        pop.SetValue(WpfExtensions.IsEditItemProperty, false);
                        break;
                    default:
                        break;
                }
                
            }
        }


        private void PopFocusLost(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox tbx && tbx.Tag is Population pop)
            {
                pop.SetValue(WpfExtensions.IsEditItemProperty, false);
                tbx.Text = pop.Name;
            }
        }
    }
}