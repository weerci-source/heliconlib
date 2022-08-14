using LIteGL.Core.MVVM;
using LIteGL.Core.Win;
using LiteGL.CommonSet;
using LiteGL.Research;
using System;
using System.ComponentModel.Composition;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows;

namespace Settings
{
    [Export(typeof(IHelMenu))]
    public class SettingsMenu : IHelMenu
    {
        public string Name { get; } = "miAdmin";

        private Menu _Menu;
        public Menu Menu
        {
            get
            {
                if (_Menu != null)
                    return _Menu;

                _Menu = new Menu();
                int i = _Menu.Items.Add(new MenuItem
                {
                    Header = Common.Res.MainWindow_Counting,
                    Name = "miAdmin"
                });

                (_Menu.Items[i] as MenuItem).Items.Add(new MenuItem
                {
                    Header = Common.Res.MainWindow_Settings,
                    Name = "miSettings",
                    Icon = new Image { Source = new BitmapImage(new Uri("pack://application:,,,/LiteGL;component/img/SettingsPng.png")) },
                    Command = new AllwaysExecCommand<object>(obj =>
                    {
                        BaseControl uc = new Settings();
                        LIteGL.Core.PlugWindow.Create(uc).ShowDialog();
                    })
                });

                return _Menu;
            }
        }
        private Button _Button;
        public Button Button
        {
            get
            {
                if (_Button != null)
                    return _Button;

                Image image = new Image();
                image.Source = new BitmapImage(new Uri("pack://application:,,,/LiteGL;component/img/SettingsPng.png"));

                _Button = new Button
                {
                    Name = "btnSettings",
                    ToolTip = Common.Res.MainWindow_Settings,
                    Command = new AllwaysExecCommand<object>(obj =>
                    {
                        BaseControl uc = new Settings();
                        LIteGL.Core.PlugWindow.Create(uc).ShowDialog();
                    }),
                    Content = image,
                    Style = Application.Current.TryFindResource(ToolBar.ButtonStyleKey) as Style
                };

                return _Button;
            }
        }
        public int Ord => 30;

        public PlugCallback PlugCallback { get; } = new SettingsPlugCallback();
    }

    public class SettingsPlugCallback : PlugCallback
    {

        public override string GetString(object obj)
        {
            if (obj is Tuple<string, double> s && s.Item1 == "double_view")
            {
                return RtfExcelOut.DoubletoString(s.Item2);
            }

            return string.Empty;
        }
    }
}
