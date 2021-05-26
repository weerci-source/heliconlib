using LiteGL.CommonSet;
using System;
using System.Collections.Generic;

namespace LiteGL.Handlers
{
    internal class Unsubscriber<LocusInfo> : IDisposable
    {
        private readonly List<IObserverLg<LocusInfo>> observers;
        private readonly IObserverLg<LocusInfo> observer;

        public Unsubscriber(List<IObserverLg<LocusInfo>> observers, IObserverLg<LocusInfo> observer)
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