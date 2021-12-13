using HLibCore.Observer;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;

namespace HLibCore.MVVM
{
    public class BaseNotify : INotifyPropertyChanged 
    {

        public event PropertyChangedEventHandler PropertyChanged;

        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }

    }
}
