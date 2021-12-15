using HLibCore;
using HLibCore.Extensions;
using HLibCore.Mef;
using HLibCore.MVVM;
using HLibCore.Ordinary;
using HLibCore.Win;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace HelLocus
{
    [Export(typeof(IPlugger))]
    public class LocusMenu : IPlugger
    {
        private Menu _Menu = new Menu();
        public LocusMenu()
        {
            int i = _Menu.Items.Add(new MenuItem
            {
                Header = Res.menu_admin
            });

            (_Menu.Items[i] as MenuItem).Items.Add(new MenuItem
            {
                Header = Res.locus_name,
                Command =
                    new RelayCommand(obj =>
                    {
                        BaseControl uc = new HelLocuses();
                        PlugWindow.Create(uc).ShowDialog();
                    })
            });
        }

        public string PluggerName => Res.locus_name;

        public Control PluggerControl => this._Menu;

        public PluggerType PluggerType => PluggerType.Menu;

        public double PluggerOrd => 12;
    }
}
