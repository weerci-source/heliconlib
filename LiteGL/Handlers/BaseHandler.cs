using LIteGL.Core.Observer;
using LiteGL.CommonSet;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using LIteGL.Core.MVVM;

namespace LiteGL.Handlers
{
    public class BaseHandler : IObservableLg<MessageInfo>
    {
        protected BaseHandler()
        {
            _Observers = new List<IObserverLg<MessageInfo>>();
        }
        /// <summary>
        /// Список подписанных наблюдателей
        /// </summary>
        private readonly List<IObserverLg<MessageInfo>> _Observers;
        public IDisposable Subscribe(IObserverLg<MessageInfo> observer)
        {
            if (!_Observers.Contains(observer))
            {
                _Observers.Add(observer);
            }
            return new Unsubscriber<MessageInfo>(_Observers, observer);
        }
        public void Dispose(IObserverLg<MessageInfo> observer)
        {
            if (_Observers.Contains(observer))
                _Observers.Remove(observer);
        }

        protected void Start(MessageInfo messageInfo)
        {
            for (int i = _Observers.Count - 1; i >= 0; i--)
            {
                try
                {
                    _Observers[i].OnNext(messageInfo);
                    if (_Observers[i] is BaseVM vm)
                        vm.RefreshCommand();
                }
#pragma warning disable CS0168 // Переменная объявлена, но не используется
                catch (Exception e)
#pragma warning restore CS0168 // Переменная объявлена, но не используется
                {
                    //Debug.WriteLine(e.Message);
                    continue;
                }
            }
        }
    }
}
