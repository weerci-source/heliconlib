using System;
using System.Diagnostics;
using System.Windows.Input;

namespace HLibCore.MVVM
{
    public class RelayCommand : ICommand
    {

        public RelayCommand(Action<object> execute, Func<object, bool> canExecute = null)
        {
            if (execute == null)
                throw new ArgumentNullException("execute");

            _execute = execute;
            _canExecute = canExecute;
        }

        #region ICommand Members

        [DebuggerStepThrough]
        public bool CanExecute(object parameter)
        {
            bool result = true;

            if (_canExecute != null)
            {
                result = _canExecute(parameter);
                CommandManager.InvalidateRequerySuggested();
            }
            return result;
        }

        public event EventHandler CanExecuteChanged
        {
            add
            {
                if (_canExecute != null)
                    CommandManager.RequerySuggested += value;
            }
            remove
            {
                if (_canExecute != null)
                    CommandManager.RequerySuggested -= value;
            }
        }

        public void Execute(object parameter)
        {
            _execute(parameter);
        }

        #endregion // ICommand Members

        #region Fields

        readonly Action<object> _execute;
        readonly Func<object, bool> _canExecute;

        #endregion // Fields
    }

}
