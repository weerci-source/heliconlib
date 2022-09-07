using LIteGL.Core.Observer;
using LiteGL.CommonSet;
using System;
using System.Collections.Generic;
using System.Linq;
using LiteGL.Converters;
using System.Threading.Tasks;
using System.Windows;

namespace LIteGL.Core.MVVM
{
    public class BaseVM : BaseNotify, IObserverHL<SysMessageInfo>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="isObserver">True - если форма будет получать уведомления о событиях в системе</param>
        public BaseVM(bool isObserver = false)
        {
            if (IsObserver = isObserver)
                SysMessage.Get.Subscribe(this);

            OkCommand = new ActionCommand<BaseVM>(this, obj => OnOk?.Invoke(this), obj => IsEnabled);

            CancelCommand = new AllwaysExecCommand<BaseVM>(obj => OnCancel?.Invoke(this));
        }

        #region Properties

        private string _Caption;
        public string Caption { get => _Caption; set { _Caption = value; OnPropertyChanged("Caption"); } }

        private BaseVM _Dialog;
        /// <summary>
        /// A view model of view that are planned to be called from this window as dialogs
        /// </summary>
        public BaseVM Dialog { get => _Dialog; set { _Dialog = value; OnPropertyChanged("Dialog"); } }

        private InteractionMsg _InteractionMsg;
        /// <summary>
        /// Interaction for calling in view
        /// </summary>
        public InteractionMsg InteractionMsg { get => _InteractionMsg; set { _InteractionMsg = value; OnPropertyChanged("InteractionMsg"); } }

        private DialogType _DialogType = DialogType.Resize;
        /// <summary>
        /// Defines the dialog type
        /// </summary>
        public DialogType DialogType { get => _DialogType; set { _DialogType = value; OnPropertyChanged("DialogType"); } }

        private bool _IsChanged = false;
        /// <summary>
        /// When set to true, the trigger of the main program window displays a message window - if false, the window collapses
        /// </summary>
        public bool IsChanged { get => _IsChanged; set { _IsChanged = value; OnPropertyChanged("IsChanged"); } }

        /// <summary>
        /// Sets the availability of the Ok button
        /// </summary>
        private bool isEnabled = false;
        public bool IsEnabled
        {
            get => isEnabled;
            set
            {
                isEnabled = value;
                OnPropertyChanged("IsEnabled");
                OkCommand.RaiseCanExecuteChanged();
            }
        }

        #endregion

        #region Observer

        private bool _IsObserver;
        /// <summary>
        /// True - if the class object will subscribe to system messages
        /// </summary>
        public bool IsObserver { get => _IsObserver; set { _IsObserver = value; OnPropertyChanged("IsObserver"); } }

        /// <summary>
        /// This method is implemented by the class in response to the received Sys Message Info message
        /// </summary>
        /// <param name="value"></param>
        public virtual void OnNext(SysMessageInfo value)
        {

        }

        #endregion

        #region DialogWnd

        public Action<BaseVM> OnOk { get; set; }
        public Action<BaseVM> OnCancel { get; set; }
        public Action<BaseVM> OnCloseRequest { get; set; }
        public Action<BaseVM> OnExecute { get; set; }

        public ActionCommand<BaseVM> OkCommand { get; private set; }
        public AllwaysExecCommand<BaseVM> CancelCommand { get; private set; }

        public void CloseDialog()
        {
            Dialog = null;
        }

        public void CreateDialog(BaseVM bvm)
        {
            Dialog = bvm;
        }

        #endregion

        #region Command

        public List<IRaise> Commands = new List<IRaise>();
        public async void RefreshCommand()
        {
            foreach (IRaise item in Commands)
            {
                try
                {
                    item.RaiseCanExecuteChanged();
                }
                catch (Exception e)
                {
                    Common.UserMessage.Send(e.Message, MessageBoxImage.Error, e.StackTrace, true);
                    continue;
                }
            }
            //await Task.Run(() =>
            //{
            //    foreach (IRaise item in Commands)
            //    {
            //        try
            //        {
            //            Application.Current.Dispatcher.InvokeAsync(() =>
            //            {
            //                item.RaiseCanExecuteChanged();
            //            });
            //        }
            //        catch (Exception e)
            //        {
            //            Application.Current.Dispatcher.InvokeAsync(() =>
            //            {
            //                Common.UserMessage.Send(e.Message, MessageBoxImage.Error, e.StackTrace, true);
            //            });

            //            continue;
            //        }
            //    }
            //});
        }

        #endregion

    }

    public enum DialogType { Resize, Modal, Message }
}
