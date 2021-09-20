using LiteGL.CommonSet;
using LiteGL.Compute;
using LiteGL.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace Blend
{
    [Export(typeof(IHelMenu))]
    public class BlendMenu : IHelMenu
    {
        private readonly ResourceDictionary _Res = new ResourceDictionary();

        public BlendMenu()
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
                    Header = Common.Res.MainWindow_Mix,
                    Name = "miOpenBlend",
                    Icon = new Image { Source = new BitmapImage(new Uri("pack://application:,,,/LiteGL;component/img/MixPng.png")) }, 
                    Command = Common.Routing.GetMainVM().OpenBlendVMCommand,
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
                image.Source = new BitmapImage(new Uri("pack://application:,,,/LiteGL;component/img/MixPng.png"));

                _Button = new Button
                {
                    Name = "btnBlend",
                    ToolTip = Common.Res.MainWindow_Mix,
                    Command = Common.Routing.GetMainVM().OpenBlendVMCommand,
                    Content = image,
                };

                return _Button;
            }
        }
        public int Ord => 30;
    }
}
