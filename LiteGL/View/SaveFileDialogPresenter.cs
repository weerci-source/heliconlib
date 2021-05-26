using LiteGL.ViewModels;
using Microsoft.Win32;

namespace LiteGL.View
{
    public class SaveFileDialogPresenter : IDialogBoxPresenter<SaveFileDialogVM>
    {
        public void Show(SaveFileDialogVM vm)
        {
            var dlg = new SaveFileDialog
            {
                FileName = vm.FileName,
                Filter = vm.Filter,
                InitialDirectory = vm.InitialDirectory,
                RestoreDirectory = vm.RestoreDirectory,
                Title = vm.Title,
                ValidateNames = vm.ValidateNames
            };

            var result = dlg.ShowDialog();

            vm.Result = (result != null) && result.Value;

            vm.FileName = dlg.FileName;
            vm.FileNames = dlg.FileNames;
            vm.Filter = dlg.Filter;
            vm.InitialDirectory = dlg.InitialDirectory;
            vm.RestoreDirectory = dlg.RestoreDirectory;
            vm.SafeFileName = dlg.SafeFileName;
            vm.SafeFileNames = dlg.SafeFileNames;
            vm.Title = dlg.Title;
            vm.ValidateNames = dlg.ValidateNames;
            vm.FilterIndex = dlg.FilterIndex;
        }
    }
}
