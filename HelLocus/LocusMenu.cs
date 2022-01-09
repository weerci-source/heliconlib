using HLibCore.MVVM;
using HLibCore.Win;
using LiteGL.CommonSet;
using LiteGL.Model;
using System;
using System.ComponentModel.Composition;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace HelLocus
{
    [Export(typeof(IHelMenu))]
    public class LocusMenu : IHelMenu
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
                    Header = Common.Res.MainWindow_Locuses,
                    Name = "miOpenLocuses",
                    Icon = new Image { Source = new BitmapImage(new Uri("pack://application:,,,/LiteGL;component/img/LocusesPng.png")) },
                    Command = new RelayCommand(obj =>
                        {
                            BaseControl uc = new HelLocuses();
                            HLibCore.PlugWindow.Create(uc).ShowDialog();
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
                image.Source = new BitmapImage(new Uri("pack://application:,,,/LiteGL;component/img/LocusesPng.png"));

                _Button = new Button
                {
                    Name = "btnLocus",
                    ToolTip = Common.Res.MainWindow_Locuses,
                    Command = new RelayCommand(obj =>
                    {
                        BaseControl uc = new HelLocuses();
                        HLibCore.PlugWindow.Create(uc).ShowDialog();
                    }),
                    Content = image,
                };

                return _Button;
            }
        }
        public int Ord => 30;

        public PlugCallback PlugCallback { get; } = new LocusPlugCallback();

    }

    public class LocusPlugCallback : PlugCallback
    {
        public override double GetDouble(object obj)
        {
            if (obj is Tuple<string, Locus> t && t.Item1 == "calc_avg")
            {
                if (t.Item2.Allelies.Count == 0)
                    return 1;

                return Mutations.Locus(t.Item2.Id);
            }
            return 0;
        }
    }
}
