using LiteGL.ViewModels;
using System.Drawing;
using System.Windows.Forms;


namespace LiteGL.View
{
    public class ColorDialogPresenter : IDialogBoxPresenter<ColorBoxDialogVM>
    {
        public void Show(ColorBoxDialogVM vm)
        {
            using (ColorDialog dlg = new ColorDialog
            {
                FullOpen = true,
                SolidColorOnly = false,
                AnyColor = true,
                Color = Color.FromArgb(vm.Color.Color.A, vm.Color.Color.R, vm.Color.Color.G, vm.Color.Color.B)
            })
            {
                DialogResult result = dlg.ShowDialog();
                vm.Result = result == DialogResult.OK;
                vm.Color = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(dlg.Color.A, dlg.Color.R, dlg.Color.G, dlg.Color.B));
            }
        }
    }
}
