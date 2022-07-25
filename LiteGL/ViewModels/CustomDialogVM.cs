using LIteGL.Core.MVVM;
using LiteGL.CommonSet;
using LiteGL.Core;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;

namespace LiteGL.ViewModels
{
    public class CustomDialogVM : BaseDialog, IUserDialogViewModel
    {
        #region IUserDialogViewModel Implementation

        public bool IsModal { get; protected set; }
        public virtual void RequestClose()
        {
            if (OnCloseRequest != null)
                OnCloseRequest(this);
            else
                Close();
        }
        public event EventHandler DialogClosing;


        #endregion IUserDialogViewModel Implementation

        #region Commands

        public ICommand OkCommand { get { return new RelayCommand(Ok); } }
        protected virtual void Ok(object obj)
        {
            if (this.OnOk != null)
                this.OnOk(this);
            else
                Close();
        }

        public ICommand CancelCommand { get { return new RelayCommand(Cancel); } }
        protected virtual void Cancel(object obj)
        {
            if (this.OnCancel != null)
                this.OnCancel(this);
            else
                Close();
        }

        #endregion Commands

        /// <summary>
        /// Interaction for calling in view
        /// </summary>
        private InteractionMsg _InteractionMsg;
        public InteractionMsg InteractionMsg { get => _InteractionMsg; set { _InteractionMsg = value; OnPropertyChanged("InteractionMsg"); } }

        public MessageBoxResult Result { get; set; }


        private string _Message;
        public string Message
        {
            get { return _Message; }
            set
            {
                _Message = value;
                OnPropertyChanged("Message");
            }
        }

        private string _Caption;
        public string Caption
        {
            get { return _Caption; }
            set
            {
                _Caption = value;
                OnPropertyChanged("Caption");
            }
        }

        public Action<CustomDialogVM> OnOk { get; set; }
        public Action<CustomDialogVM> OnCancel { get; set; }
        public Action<CustomDialogVM> OnCloseRequest { get; set; }

        public CustomDialogVM(bool isModal = true)
        {
            this.IsModal = isModal;
        }

        public void Close()
        {
            this.DialogClosing?.Invoke(this, new EventArgs());
        }

        public MessageBoxResult Show(IList<IDialogViewModel> collection)
        {
            collection.Add(this);
            return Result;
        }

    }
}
