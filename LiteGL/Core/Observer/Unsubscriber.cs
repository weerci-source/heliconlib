using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LIteGL.Core.Observer
{
    internal class Unsubscriber<SysMessageInfo> : IDisposable
    {
        private readonly List<IObserverHL<SysMessageInfo>> observers;
        private readonly IObserverHL<SysMessageInfo> observer;

        public Unsubscriber(List<IObserverHL<SysMessageInfo>> observers, IObserverHL<SysMessageInfo> observer)
        {
            this.observers = observers;
            this.observer = observer;
        }

        public void Dispose()
        {
            if (observers.Contains(observer))
                observers.Remove(observer);
        }
    }
}
