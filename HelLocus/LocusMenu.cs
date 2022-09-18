using LiteGL.CommonSet;
using LiteGL.Core.Environment;
using LiteGL.Model;
using LIteGL.Core.MVVM;
using LIteGL.Core.Win;
using System;
using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace HelLocus
{
    [Export(typeof(IHelMenu))]
    public class LocusMenu : IHelMenu
    {
        public string Name { get; } = "miAdmin";

        public  ICommand Command => new AllwaysExecCommand<object>(obj =>
        {
            BaseControl uc = new HelLocuses();
            LIteGL.Core.PlugWindow.Create(uc).ShowDialog();
        });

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
                    Header = Common.Res.MainWindow_Locuses,
                    Name = "miOpenLocuses",
                    Icon = new Image { Source = new BitmapImage(new Uri("pack://application:,,,/LiteGL;component/img/LocusesPng.png")) },
                    Command = Command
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
                image.Source = new BitmapImage(new Uri("pack://application:,,,/LiteGL;component/img/LocusesPng.png"));

                _Button = new Button
                {
                    Name = "btnLocus",
                    ToolTip = Common.Res.MainWindow_Locuses,
                    Command = Command,
                    Content = image,
                    Style = Application.Current.TryFindResource(ToolBar.ButtonStyleKey) as Style
                };

                return _Button;
            }
        }

        public int Ord => 30;

        public PlugCallback PlugCallback { get; } = new LocusPlugCallback();

    }

    public class LocusPlugCallback : PlugCallback
    {
        private DispatcherTimer _AsyncCompute = new DispatcherTimer(DispatcherPriority.Background, Dispatcher.CurrentDispatcher);

        public LocusPlugCallback()
        {
            _AsyncCompute.Interval = new TimeSpan(0, 0, 0, 0, 50);
        }

        public override double GetDouble(object obj)
        {
            if (obj is Tuple<string, Locus> t && t.Item1 == "calc_avg")
            {
                return Mutations.Locus(t.Item2.Id);
            }
            return 0;
        }

        public override object GetObject(object obj)
        {
            if (obj is Tuple<string, string> t && t.Item1 == "show_plugin")
            {
                BaseControl uc = new HelLocuses();
                LIteGL.Core.PlugWindow.Create(uc).ShowDialog();

                //_AsyncCompute.Tick += (sender, e) => {
                //    BaseControl uc = new HelLocuses();
                //    LIteGL.Core.PlugWindow.Create(uc).ShowDialog(); 
                //    _AsyncCompute.Stop(); };
                //_AsyncCompute.Start();
                return null;
            }
            return 0;
        }
    }
}
