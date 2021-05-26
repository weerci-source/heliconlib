using LiteGL.ViewModels;
using System.Windows;

namespace LiteGL.View
{
    public class MessageBoxView : IDialogBoxPresenter<MessageBoxVM>
    {
        public void Show(MessageBoxVM vm)
        {
            vm.Result = MessageBox.Show(vm.Message, vm.Caption, vm.Buttons, vm.Image);
        }
    }
}
