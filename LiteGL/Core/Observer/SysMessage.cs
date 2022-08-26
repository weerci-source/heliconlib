using LIteGL.Core.MVVM;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace LIteGL.Core.Observer
{

    /// <summary>
    /// The class is responsible for the implementation of system messages presents:
    /// 1. Members all subscribers 
    /// 2. Subscription method 
    /// 3. Unsubscribe method 
    /// 4. Initialization of the next message execution
    /// </summary>
    public class SysMessage
    {
        /// <summary>
        /// Members all subscribers 
        /// </summary>
        private readonly List<IObserverHL<SysMessageInfo>> _Observers = new List<IObserverHL<SysMessageInfo>>();

        /// <summary>
        /// Subscription method 
        /// </summary>
        /// <param name="observer"> Name of observer</param>
        /// <returns></returns>
        public IDisposable Subscribe(IObserverHL<SysMessageInfo> observer)
        {
            if (!_Observers.Contains(observer))
            {
                _Observers.Add(observer);
                Debug.WriteLine("Подписан объект класса " + observer.GetType().Name);
            }
            return new Unsubscriber<SysMessageInfo>(_Observers, observer);
        }

        /// <summary>
        /// Unsubscribe method 
        /// </summary>
        /// <param name="observer">The observer to be described</param>
        public void Dispose(IObserverHL<SysMessageInfo> observer)
        {
            if (_Observers.Contains(observer))
            {
                _Observers.Remove(observer);
                Debug.WriteLine("Отписан объект класса " + observer.GetType().Name);
            }
        }

        /// <summary>
        /// Initialization of the next message execution
        /// </summary>
        /// <param name="messageInfo">Information of message</param>
        public async void Start(SysMessageInfo messageInfo)
        {
            await Task.Run(() =>
            {
                for (int i = _Observers.Count - 1; i >= 0; i--)
                {
                    IObserverHL<SysMessageInfo> v = _Observers[i];
                    try
                    {
                        Application.Current.Dispatcher.InvokeAsync(() =>
                        {
                            v.OnNext(messageInfo);
                            if (v is BaseVM vm)
                                vm.RefreshCommand();
                        });
                    }
                    catch (Exception e)
                    {
                        Application.Current.Dispatcher.InvokeAsync(() =>
                        {
                            Common.UserMessage.Send(e.Message, MessageBoxImage.Error, e.StackTrace, true);
                        });

                        continue;
                    }
                }
            });
        }


        #region Construtors

        private static readonly SysMessage _Item = new SysMessage();
        private SysMessage() { }

        static SysMessage() { }
        public static SysMessage Get => _Item;

        #endregion
    }
}
