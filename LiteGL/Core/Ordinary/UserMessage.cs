using LIteGL.Core.MVVM;
using LIteGL.Core.Win;
using System;
using System.Linq;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using LiteGL.CommonSet;
using System.Threading.Tasks;
using LIteGL.Core.Observer;
using System.Security.Cryptography;

namespace LIteGL.Core.Ordinary
{
    /// <summary>
    /// The class displays messages for the user and handles application errors by writing them to the log
    /// </summary>
    public class UserMessage : BaseNotify
    {
        private readonly DispatcherTimer _DispatcherTimer = new DispatcherTimer(DispatcherPriority.Background, Dispatcher.CurrentDispatcher);

        #region Properties

        private List<UserSysMessageInfo> _Msgs = new List<UserSysMessageInfo>();
        /// <summary>
        /// List of all messages
        /// </summary>
        public List<UserSysMessageInfo> Msgs { get => _Msgs; private set { _Msgs = value; OnPropertyChanged("Msgs"); } }

        /// <summary>
        /// Messaage for user
        /// </summary>
        private string _Text = "";
        public string Text { get => _Text; private set { _Text = value; OnPropertyChanged("Text"); } }

        /// <summary>
        /// Sets the icon that is displayed in the message window.
        /// </summary>
        public MessageBoxImage MessageImage { get; set; } = MessageBoxImage.Information;

        /// <summary>
        /// Name of current message or error dialog's window
        /// </summary>
        public string Caption { get; set; } = $"{Path.GetFileNameWithoutExtension(Application.ResourceAssembly?.Location)} - {PluggersRes.win_error_wnd_caption}";

        /// <summary>
        /// Count's of errors
        /// </summary>
        public int Count => this.Msgs.Count();

        #endregion


        /// <summary>
        /// Show window with users messages
        /// </summary>
        public void ShowAllMessages(string text, MessageBoxImage messageType)
        {
            foreach (Window item in Application.Current?.Windows)
                if (item is BaseWindow bs)
                {
                    if (Application.Current?.Windows.Count == 1)
                        bs.ShowHlMessage(text, messageType);

                    else if (bs.IsActive)
                        bs.ShowHlMessage(text, messageType);
                }
        }

        public void ShowCurrentMessages()
        {
            MessageBox.Show(Common.UserMessage.Text, Common.UserMessage.Caption, MessageBoxButton.OK, Common.UserMessage.MessageImage);
        }

        public void CloseCurrentMessage()
        {
            int iHandle = FindWindow(null, Common.UserMessage.Caption);
            SendMessage(iHandle, WM_SYSCOMMAND, SC_CLOSE, 0);
        }

        /// <summary>
        /// Сообщение отображается и ожидает действия пользователя
        /// </summary>
        /// <param name="text"></param>
        /// <param name="messageImage"></param>
        public MessageBoxResult SendAndWait(string text)
        {
            return MessageBox.Show(text, Routine.AppName, MessageBoxButton.OKCancel, MessageBoxImage.Warning);
        }

        /// <summary>
        /// Сообщение вызывается не перекрывая поток приложения
        /// </summary>
        /// <param name="text">Text of message</param>
        /// <param name="image">Icon for message</param>
        /// <param name="InLoc">If true, the message is written in log</param>
        /// <param name="desc">Detailed description of the error</param>
        /// <param name="inLoc"></param>
        public async void SendAsync(string text, MessageBoxImage messageType, string desc = "", bool inLoc = false)
        {
            await Task.Run(() =>
            {
                try
                {
                    Application.Current.Dispatcher.InvokeAsync(() =>
                    {
                        Send(text, messageType, desc, inLoc);
                    });
                }
                catch (Exception e)
                {
                    Application.Current.Dispatcher.InvokeAsync(() =>
                    {
                        Common.UserMessage.Send(e.Message, MessageBoxImage.Error, e.StackTrace, true);
                    });
                }
            });
        }

        /// <summary>
        /// Generates a message
        /// </summary>
        /// <param name="text">Text of message</param>
        /// <param name="image">Icon for message</param>
        /// <param name="InLoc">If true, the message is written in log</param>
        /// <param name="desc">Detailed description of the error</param>
        public void Send(string text, MessageBoxImage messageType, string desc = "", bool inLoc = false)
        {
            Text = text;
            MessageImage = messageType;
            Msgs.Insert(0, new UserSysMessageInfo
            {
                Text = text,
                Stack = desc,
                TypeMessage = messageType,
                InLog = inLoc
            });

            if (inLoc)
                File.AppendAllText("LiteGL.log", $"{DateTime.Now.ToString("G")} {text}\r\n{desc}\r\n\r\n");

            _DispatcherTimer.Interval = LiteGL.CommonSet.Common.Settings.TIME_CLOSE_MESSAGE;
            _DispatcherTimer.Tick += (sender, e) => Clear();
            _DispatcherTimer.Start();

            Application.Current?.MainWindow.SetValue(MessageBehavior.MessageReceivedProperty, true);
        }

        /// <summary>
        /// Отображается предупреждение не сохраняемое ни в лог, ни в пул сообщений
        /// </summary>
        /// <param name="text"></param>
        public void SendSilence(string text)
        {
            Text = text;
            MessageImage = MessageBoxImage.Warning;
            new UserSysMessageInfo
            {
                Text = text,
                TypeMessage = MessageBoxImage.Warning
            };
            
            _DispatcherTimer.Interval = LiteGL.CommonSet.Common.Settings.TIME_CLOSE_MESSAGE;
            _DispatcherTimer.Tick += (sender, e) => Clear();
            _DispatcherTimer.Start();

            Application.Current?.MainWindow.SetValue(MessageBehavior.MessageReceivedProperty, true);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="v"></param>
        public bool LastErrContains(string partOfMessage)
        {
            UserSysMessageInfo u = this.Msgs.Last();
            return u.Text.Contains(partOfMessage) &&
                (u.TimeOccur >= DateTime.Now.AddMinutes(-1) && u.TimeOccur <= DateTime.Now);
        }

        /// <summary>
        /// Closes the message window
        /// </summary>
        public void Clear()
        {
            _DispatcherTimer.Stop();
            Application.Current?.MainWindow.SetValue(MessageBehavior.MessageReceivedProperty, false);
        }

        #region WinApi

        public const int SC_CLOSE = 0xF060;
        public const int WM_SYSCOMMAND = 0x0112;
        [DllImport("user32.dll")]
        public static extern int FindWindow(
            string lpClassName, // class name 
            string lpWindowName // window name 
        );

        [DllImport("user32.dll")]
        public static extern int SendMessage(
            int hWnd, // handle to destination window 
            uint Msg, // message 
            int wParam, // first message parameter 
            int lParam // second message parameter 
        );


        #endregion

        #region Construtors

        private static readonly UserMessage _Item = new UserMessage();
        private UserMessage() { }

        static UserMessage() { }
        public static UserMessage Get => _Item;

        #endregion
    }

    /// <summary>
    /// The class contains information about an error or a message
    /// </summary>
    public class UserSysMessageInfo
    {
        /// <summary>
        /// Time when the error occurred
        /// </summary>
        public DateTime TimeOccur { get; } = DateTime.Now;

        /// <summary>
        /// The error type is determined by the MessageBoxImage enum
        /// </summary>
        public MessageBoxImage TypeMessage { get; set; }

        /// <summary>
        /// Text of error
        /// </summary>
        public string Text { get; set; } = String.Empty;

        /// <summary>
        /// Stack of error
        /// </summary>
        public string Stack { get; set; } = String.Empty;

        /// <summary>
        /// True - if the error was saved in the log
        /// </summary>
        public bool InLog { get; set; }
    }

}
