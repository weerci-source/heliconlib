using LiteGL.CommonSet;
using LIteGL.Core.MVVM;
using System;
using System.Windows;
using System.Windows.Input;

namespace LiteGL.ViewModels
{
    public class AdminPswdVM : BaseVM
    {
        public AdminPswdVM(bool isConfirm)
        {
            _IsConfirm = isConfirm;
            IsEnabled = _IsConfirm;

            ButtonsPanel = PasswordPanel = _IsConfirm ? Visibility.Collapsed : Visibility.Visible;
            AdminInput = _IsConfirm ? Visibility.Visible : Visibility.Collapsed;

            OnOk = (sender) => { Ok(); };
            OnCancel = (sender) => { Cancel(); }; 
        }


        #region Properties

        private readonly bool _IsConfirm;

        private Visibility _ButtonsPanel;
        /// <summary>
        /// Определяет видимость панели кнопок
        /// </summary>
        public Visibility ButtonsPanel { get => _ButtonsPanel; set { _ButtonsPanel = value; OnPropertyChanged("ButtonsPanel"); } }

        private Visibility _PasswordPanel;
        /// <summary>
        /// Определяет видимость панели для ввода паролей
        /// </summary>
        public Visibility PasswordPanel { get => _PasswordPanel; set { _PasswordPanel = value; OnPropertyChanged("PasswordPanel"); } }

        private Visibility _AdminInput;
        /// <summary>
        /// Определяет видимость панели для ввода паролей
        /// </summary>
        public Visibility AdminInput { get => _AdminInput; set { _AdminInput = value; OnPropertyChanged("AdminInput"); } }

        private string _AdminPassowrd = "";
        public string AdminPassowrd { get => _AdminPassowrd; set { _AdminPassowrd = value; IsEnabled = AllowSave; OnPropertyChanged("AdminPassowrd"); } }

        private string _AdminConfirm = "";
        public string AdminConfirm { get => _AdminConfirm; set { _AdminConfirm = value; IsEnabled = AllowSave; OnPropertyChanged("AdminConfirm"); } }

        private string _ModeratorPassowrd = "";
        public string ModeratorPassowrd { get => _ModeratorPassowrd; set { _ModeratorPassowrd = value; IsEnabled = AllowSave; OnPropertyChanged("ModeratorPassowrd"); } }

        private string _ModeratorConfirm = "";
        public string ModeratorConfirm { get => _ModeratorConfirm; set { _ModeratorConfirm = value; IsEnabled = AllowSave; OnPropertyChanged("ModeratorConfirm"); } }

        /// <summary>
        /// Задает доступность кнопки Ok
        /// </summary>
        private bool isEnabled;
        public bool IsEnabled { get => isEnabled; set { isEnabled = value; OnPropertyChanged("IsEnabled"); } }

        #endregion

        private void Ok()
        {
            Mouse.OverrideCursor = Cursors.Wait;
            try
            {
                if (_IsConfirm)
                {
                    if (SC.Item.GetSHA1(AdminPassowrd) == SC.AdminPswd.Pswd)
                    {
                        ScPswd.SaveUserPswd();
                        LoginSuccessful(this, null);
                    }
                    else
                        MessageBox.Show(Common.Res.MessageErrorAuthorization, Common.Res.AdminPswd_Title, MessageBoxButton.OK);
                }
                else
                {
                    ScPswd.SaveAdminPswd(AdminPassowrd);
                    if (!String.IsNullOrEmpty(ModeratorPassowrd))
                        ScPswd.SaveModeratorPswd(ModeratorPassowrd);
                    ScPswd.SaveUserPswd();
                    LoginSuccessful(this, null);
                }
            }
            finally
            {
                Mouse.OverrideCursor = Cursors.Arrow;
            }
        }

        public void CheckAdminPassword(string password)
        {
            if (SC.Item.SendAndCheckAdmin(password))
            {
                ScPswd.SaveUserPswd();
                LoginSuccessful(this, null);
            }
        }

        private void Cancel()
        {
            App.Current.MainWindow.Close();
        }

        #region Helper

        internal event EventHandler LoginSuccessful;

        private bool AllowSave
        {
            get
            {
                bool b1 = _IsConfirm;
                bool b2 = string.IsNullOrEmpty(ModeratorPassowrd);
                bool b3 = ModeratorPassowrd == ModeratorConfirm;
                bool b4 = AdminPassowrd == AdminConfirm;

                if (!b1 && b2 && (AdminPassowrd.Length + AdminConfirm.Length >= Common.Settings.MIN_PSWD_LENGTH * 2))
                    return b4;
                else if (!b1 && !b2 && (AdminPassowrd.Length + AdminConfirm.Length >= Common.Settings.MIN_PSWD_LENGTH * 2)
                    && (ModeratorPassowrd.Length + ModeratorConfirm.Length >= Common.Settings.MIN_PSWD_LENGTH * 2)
                    )
                    return b4 && b3;

                return false;
            }
        }

        #endregion


    }
}
