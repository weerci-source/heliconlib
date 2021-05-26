namespace LiteGL.ViewModels
{
    internal interface IDialogBoxPresenter<T> where T : IDialogViewModel
    {
        void Show(T viewModel);
    }
}
