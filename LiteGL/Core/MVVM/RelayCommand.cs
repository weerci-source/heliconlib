using System;
using System.Diagnostics;
using System.Windows.Input;

namespace LIteGL.Core.MVVM
{
    public class AllwaysExecCommand<T> : ICommand, IRaise
    {
        public event EventHandler CanExecuteChanged;

        private readonly Action<T> _execute;
        private readonly BaseVM _BaseVM;

        public AllwaysExecCommand(Action<T> execute, BaseVM baseVM = null)
        {
            if (execute == null)
                return;

            if (baseVM != null)
            {
                _BaseVM = baseVM;
                _BaseVM.Commands.Add(this);
                Debug.WriteLine($"Added action {execute.GetType().Name}");
            }

            _execute = execute;
        }

        public bool CanExecute(object parameter)
        {
            return true;
        }

        public void Execute(object parameter)
        {
            _execute((T)parameter);
            if (_BaseVM != null)
                _BaseVM.RefreshCommand();
        }

        public void RaiseCanExecuteChanged()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }

        public object Tag { get; set; }

    }

    public class ActionCommand<T> : ICommand, IRaise
    {

        public event EventHandler CanExecuteChanged;
        public object Tag { get; set; }

        private readonly Func<T, bool> _canExecute;
        private readonly Action<T> _execute;
        private readonly BaseVM _BaseVM;


        public ActionCommand(BaseVM baseVM, Action<T> execute = null, Func<T, bool> canExecute = null)
        {
            if (execute == null)
                return;

            if (baseVM != null)
            {
                _BaseVM = baseVM;
                _BaseVM.Commands.Add(this);
                Debug.WriteLine($"Added action {execute.GetType().Name}");
            }

            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter)
        {
            return _canExecute((T)parameter);
        }

        public void Execute(object parameter)
        {
            _execute((T)parameter);
            if (_BaseVM != null)
                _BaseVM.RefreshCommand();
        }

        public void RaiseCanExecuteChanged()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }

}
