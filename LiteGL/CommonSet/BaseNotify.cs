using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;

namespace LiteGL.CommonSet
{
    public class BaseNotify : DependencyObject, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}
