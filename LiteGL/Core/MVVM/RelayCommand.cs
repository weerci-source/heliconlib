using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;

namespace LIteGL.Core.MVVM
{
    public class AllwaysExecCommand<T> : ICommand
    {
        public event EventHandler CanExecuteChanged;

        private readonly Action<T> _execute;


        public AllwaysExecCommand(Action<T> execute)
        {
            _execute = execute;
        }

        public bool CanExecute(object parameter)
        {
            return true;
        }

        public void Execute(object parameter)
        {
            _execute((T)parameter);
        }

        public void RaiseCanExecuteChanged()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }

        public object Tag { get; set; }

    }

    public class ActionCommand<T> : FrameworkContentElement, ICommand, IDisposable, IRaise
    {

        public event EventHandler CanExecuteChanged;
        public object Tag { get; set; }

        private readonly Func<T, bool> _canExecute;
        private readonly Action<T> _execute;
        private readonly BaseVM _BaseVM;


        public ActionCommand(BaseVM baseVM, Action<T> execute, Func<T, bool> canExecute)
        {
            if (execute == null)
                return;

            _BaseVM = baseVM;
            _BaseVM.Commands.Add(this);
            Debug.WriteLine($"In {_BaseVM.GetType().Name} added action {this.GetType().Name}");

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
        }

        public void Dispose()
        {
            _BaseVM.Commands.Remove(this as ActionCommand<object>);
            Debug.WriteLine($"From {_BaseVM.GetType().Name} removed action {this.GetType().Name}");
        }

        public void RaiseCanExecuteChanged()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }

}
