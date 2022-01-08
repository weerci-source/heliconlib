using LiteGL.CommonSet;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace Relative
{
    [Export(typeof(IHelMenu))]
    public class RelativeMenu : IHelMenu
    {
        private readonly ResourceDictionary _Res = new ResourceDictionary();

        public RelativeMenu()
        {
            //_Res.Source = new Uri("pack://application:,,,/LiteGL;component/App.xaml", UriKind.Absolute);
        }

        public string Name { get; } = "miCalculate";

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
                    Name = "miCalculate"
                });

                (_Menu.Items[i] as MenuItem).Items.Add(new MenuItem
                {
                    Header = Common.Res.MainWindow_Cognation,
                    Name = "miOpenCognation",
                    Icon = new Image { Source = new BitmapImage(new Uri("pack://application:,,,/LiteGL;component/img/CognationPng.png")) },
                    Command = Common.Routing.GetMainVM().OpenRelativeVMCommand,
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
                image.Source = new BitmapImage(new Uri("pack://application:,,,/LiteGL;component/img/CognationPng.png"));

                _Button = new Button
                {
                    Name = "btnCognation",
                    ToolTip = Common.Res.MainWindow_Cognation,
                    Command = Common.Routing.GetMainVM().OpenRelativeVMCommand,
                    Content = image,
                };

                return _Button;
            }
        }
        public int Ord => 30;

        public PlugCallback PlugCallback => throw new NotImplementedException();
    }

}
