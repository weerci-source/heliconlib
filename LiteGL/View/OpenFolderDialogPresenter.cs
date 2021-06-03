using LiteGL.ViewModels;
using System.Windows.Forms;

namespace LiteGL.View
{
    public class OpenFolderDialogPresenter : IDialogBoxPresenter<OpenFolderDialogVM>
    {
        public void Show(OpenFolderDialogVM vm)
        {
            var dlg = new FolderBrowserDialog
            {
                Description = vm.Description,
                RootFolder = vm.RootFolder,
                SelectedPath = vm.SelectedPath,
                ShowNewFolderButton = vm.ShowNewFolderButton
            };

            var result = dlg.ShowDialog();

            vm.Result = result == DialogResult.OK;
            vm.Description = dlg.Description;
            vm.RootFolder = dlg.RootFolder;
            vm.SelectedPath = dlg.SelectedPath;
            vm.ShowNewFolderButton = dlg.ShowNewFolderButton;

        }
    }
}
