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
                switch (Common.Settings.CalcAvg)
                {
                    case 1: // Average
                        return t.Item2.Allelies.Average(n => n.Freq);
                    case 2: // Median
                        IOrderedEnumerable<Allele> allelies = t.Item2.Allelies.OrderBy(n => n.Freq);
                        int cnt = allelies.Count();
                        
                        if (cnt == 1)
                            return allelies.ElementAt(0).Freq;
                        if (cnt == 2)
                            return allelies.Average((n) => n.Freq);
                        if (cnt % 2 == 0)
                            return (allelies.ElementAt(cnt / 2 - 1).Freq + allelies.ElementAt(cnt / 2).Freq) / 2;
                        else
                            return allelies.ElementAt(cnt / 2 + 1).Freq;
                            default:
                        return 1;
                }
            }
            return 1;
        }
    }
}
