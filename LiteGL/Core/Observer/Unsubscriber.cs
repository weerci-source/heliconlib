using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LIteGL.Core.Observer
{
    internal class Unsubscriber<MessageInfo> : IDisposable
    {
        private readonly List<IObserverHL<MessageInfo>> observers;
        private readonly IObserverHL<MessageInfo> observer;

        public Unsubscriber(List<IObserverHL<MessageInfo>> observers, IObserverHL<MessageInfo> observer)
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
