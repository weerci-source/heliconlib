using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HLibCore.Observer
{
    public interface IObserverHL<in T>
    {
        void OnNext(T value);
    }

    public interface IObservableHL<out T>
    {
        IDisposable Subscribe(IObserverHL<T> observer);
    }

}
