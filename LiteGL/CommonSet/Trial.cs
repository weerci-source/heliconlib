using LiteGL.Data;
using LiteGL.Model;
using LiteGL.ViewModels;
using LIteGL.Core.MVVM;
using System;
using System.Collections.ObjectModel;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Windows;
using core = LIteGL.Core;
using System.Windows.Threading;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

#if TRIAL
namespace LiteGL.CommonSet
{
    public static class Trial
    {
        private static DispatcherTimer _Timer;
        public static void Check()
        {
            _Timer = new DispatcherTimer(TrialConst.Item.TimeInterval, DispatcherPriority.Background, TimerTick, Dispatcher.CurrentDispatcher);
            _Timer.Start();
        }
        #region Constructors

        private static async void TimerTick(object sender, EventArgs e)
        {
            if (await System.Threading.Tasks.Task.Run(() => IsTrialEnded()))
            {
                SaveRegKey();
                Process.GetCurrentProcess().Kill();
            }
        }

        #endregion

        #region Trial

        /// <summary>
        /// Определяет конец триального периода
        /// </summary>
        public static bool IsTrialEnded()
        {
            bool isTimeEnded = TrialConst.Item.UnixEnd() < TrialConst.Item.UnixNow();
            bool IsEventEnded = SC.Item.GetLastLogon() > TrialConst.Item.DateEnd.Ticks / TrialConst.TICK_TO_SEC;

            bool result = isTimeEnded || IsEventEnded;
            if (result)
                _Timer.Stop();

            return result;
        }

        /// <summary>
        /// Вызывает форму сохранения триального ключа
        /// </summary>
        public static void SaveDlg()
        {

            BaseVM dialog = new SaveFileDialogVM
            {
                Title = Common.Res.TrialWindow_SaveKey,
                Filter = "Keys files (*.key)|*.key|All files (*.*)|*.*",
                Multiselect = false,
                FileName = $"Key_{DateTime.Now:dd.MM.yyyy}"
            };
            if (dialog is SaveFileDialogVM dlg && dlg.Result == true)
            {
                File.WriteAllText(dlg.FileName, SC.Item.GetSHA1(SC.Item.GetHardIdLetter()));
                core.Common.UserMessage.Send(Common.Res.TrialWindow_Success, MessageBoxImage.Information);
            }
        }

        public static void SaveRegKey()
        {
            ObservableCollection<IDialogViewModel> dialogs = Common.Routing.Dialogs(App.Current.MainWindow);
            Common.Routing.GetMainVM().CreateDialog(
                new TrialVM
                {
                    Caption = Common.Res.TrialWindow_Caption,
                    OnOk = (sender) =>
                    {
                        SaveDlg();
                        sender.CloseDialog();
                    },
                    OnCancel = (sender) =>
                    {
                        sender.CloseDialog();
                    }
                });
        }

        #endregion

        #region Helper


        public static long GetLastDate()
        {
            try
            {
                using (LglCommand cmd = new LglCommand(Fb.Connect.CreateCommand()))
                {
                    cmd.CommandText = $"select pswd from setting where name = '{Settings.Item(NC.drun)}'";

                    return Convert.ToInt64(cmd.ExecuteScalar());
                }
            }
            catch
            {
                return 0;
            }
        }

        public static void SetLastDate(long tickNow)
        {
            using (LglCommand cmd = new LglCommand(Fb.Connect.CreateCommand()))
            {
                cmd.Parameters.Add("@name", DbType.String).Value = Settings.Item(NC.drun);
                cmd.Parameters.Add("@pswd", DbType.String).Value = tickNow;
                cmd.CommandText = "update setting set pswd = @pswd where name = @name;";

                cmd.ExecuteNonQuery();
            }

        }

        #endregion

    }

    public class TrialConst
    {
        #region Constructors

        private TrialConst() { }
        private static readonly object syncRoot = new Object();
        private static TrialConst _TrialConst;
        public static TrialConst Item
        {
            get
            {
                lock (syncRoot)
                {
                    if (_TrialConst == null)
                        _TrialConst = new TrialConst();
                }
                return _TrialConst;
            }
        }

        #endregion

        public static readonly long TICK_TO_SEC = 10000000; // Делитель для преобразования Tics в секунды

        /// <summary>
        /// Время окончания триального периода
        /// </summary>
        public DateTime DateEnd = new DateTime(2022, 11, 01);

        /// <summary>
        /// Частота проверки (сек)
        /// </summary>
        public TimeSpan TimeInterval { get; set; } = new TimeSpan(0, 0, 12);

        /// <summary>
        /// Возвращает дату окончания триального периода (Unix time) в секундах
        /// </summary>
        public long UnixEnd()
        {
            return (DateEnd.ToUniversalTime().Ticks - 621355968000000000) / TICK_TO_SEC;
        }

        /// <summary>
        /// Возвращет время в измерении unix timestamp
        /// </summary>
        public long UnixNow()
        {
            return (DateTime.Now.ToUniversalTime().Ticks - 621355968000000000) / TICK_TO_SEC;
        }

    }

}
#endif
