using LIteGL.Core.MVVM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiteGL.ViewModels
{
    public class OpenFolderDialogVM : BaseVM, IDialogViewModel
    {
        public bool ShowNewFolderButton { get; set; }
        public string SelectedPath { get; set; }
        public Environment.SpecialFolder RootFolder { get; set; }
        public string Description { get; set; }
        public bool Result { get; set; }

        public bool Show(BaseVM dialog)
        {
            if (dialog == null)
                return false;

            dialog = this;
            return this.Result;
        }
    }
}
