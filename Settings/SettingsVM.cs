using HLibCore.MVVM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Settings
{
    public class SettingsVM : BaseVM
    {
        public SettingsVM(bool isObserver = true) : base(isObserver)
        {
            DialogType = DialogType.Modal;
        }
    }
}
