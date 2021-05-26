using LiteGL.ViewModels;
using System.Collections.ObjectModel;

namespace LiteGL.CommonSet
{
    public class BaseDialog : BaseNotify
    {
        public ObservableCollection<IDialogViewModel> Dialogs { get; set; } = new ObservableCollection<IDialogViewModel>();

    }
}
