using LIteGL.Core.MVVM;
using System.Collections.Generic;
using System.Windows.Media;

namespace LiteGL.ViewModels
{
    public class ColorBoxDialogVM : BaseVM, IDialogViewModel
    {
        public bool Multiselect { get; set; }
        public bool ReadOnlyChecked { get; set; }
        public bool ShowReadOnly { get; set; }
        public string FileName { get; set; }
        public string[] FileNames { get; set; }
        public string Filter { get; set; }
        public int FilterIndex { get; set; }
        public string InitialDirectory { get; set; }
        public bool RestoreDirectory { get; set; }
        public string SafeFileName { get; set; }
        public string[] SafeFileNames { get; set; }
        public string Title { get; set; }
        public SolidColorBrush Color { get; set; }
        public bool ValidateNames { get; set; }
        public bool Result { get; set; }

        public bool Show(BaseVM dialog)
        {
            Dialog = dialog;
            return Result;
        }
    }

}
