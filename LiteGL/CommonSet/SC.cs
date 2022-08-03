using LiteGL.Data;
using LiteGL.Handlers;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Management;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Timers;
using System.Windows.Threading;

namespace LiteGL.CommonSet
{

    public class SC
    {

        #region Constructors

        private SC() { }
        private static readonly object syncRoot = new Object();
        private static SC _SC;
        public static SC Item
        {
            get
            {
                lock (syncRoot)
                {
                    if (_SC == null)
                        _SC = new SC();
                }
                return _SC;
            }
        }

        #endregion

        #region Properties

        /// <summary>
        /// Очереди, сохраняющие введенные с клавиатуры символы. Длина каждой очереди задается в базе данных
        /// </summary>
        private readonly Queue<char> _QueueAdmin = new Queue<char>(AdminPswd.Length);
        private readonly Queue<char> _QueueModerator = new Queue<char>(ModeratorPswd.Length);

        public static ScPswd AdminPswd { get; set; } = ScPswd.LoadAdmin();
        public static ScPswd ModeratorPswd { get; set; } = ScPswd.LoadModerator();
        public static ScPswd UserPswd { get; set; } = ScPswd.LoadUser();

        /// <summary>
        /// Проверяет является ли программа авторизованной на данном носителе
        /// </summary>
        public bool IsValid => GetSHA1(GetHardIdLetter()) == UserPswd.Pswd;

        /// <summary>
        /// Проверяет, является ли запуск программы - первым запуском
        /// </summary>
        /// <returns>True - если программа запускается впервые, False - в ином случае</returns>
        public bool IsFirstStart => String.IsNullOrEmpty(AdminPswd.Pswd);

        /// <summary>
        /// Возвращает True - если последователность символов введенных с клаватуры 
        /// представляет собой пароль администратора
        /// </summary>
        public bool QueueIsAdmin => GetSHA1(_QueueAdmin) == AdminPswd.Pswd;

        /// <summary>
        /// Возвращает True - если последователность символов введенных с клаватуры 
        /// представляет собой пароль модератора
        /// </summary>
        public bool QueueIsModerator => GetSHA1(_QueueModerator) == ModeratorPswd.Pswd;

        #endregion

        #region Methods

        /// <summary>
        /// Проверяет совпадение передеанной строки с паролем модератора
        /// </summary>
        /// <param name="admin">Строка с паролем</param>
        /// <returns>True - если пароли совпадают</returns>
        public bool CheckModeratorPassword(string str)
        {
            if (string.IsNullOrEmpty(str))
                return false;

            return GetSHA1(str) == ModeratorPswd.Pswd;
        }
        /// <summary>
        /// Введенный пользователем символ отправляется в очередь символов администратора и модератора
        /// </summary>
        /// <param name="chr">Введенный пользователем символ</param>
        public void SendSymbol(string str)
        {
            if (String.IsNullOrEmpty(str))
                return;

            char chr = Convert.ToChar(str);

            if (_QueueAdmin.Count() > 0 && _QueueAdmin.Count() >= AdminPswd.Length)
            {
                _QueueAdmin.Dequeue();
                _QueueAdmin.Enqueue(chr);
            }
            else
                _QueueAdmin.Enqueue(chr);

            if (_QueueModerator.Count() > 0 && _QueueModerator.Count() >= ModeratorPswd.Length)
            {
                _QueueModerator.Dequeue();
                _QueueModerator.Enqueue(chr);
            }
            else
                _QueueModerator.Enqueue(chr);

        }

        /// <summary>
        /// Сбрасывается счетчик отслеживания нажатия клавиш
        /// </summary>
        public void ClearCount()
        {
            CntDown = 0;
        }

        /// <summary>
        /// Введенный с клавиатуры очередной символ проверяется на совпадение с паролем адмнистратора
        /// и модератора
        /// </summary>
        /// <param name="str"></param>
        public bool SendAndCheckAdmin(string str)
        {
            SendSymbol(str);
            if (QueueIsAdmin)
            {
                SCHandler.Item.ActivateAdmin(true);
                return true;
            }
            return false;
        }

        public bool SendAndCheckModerator(string str)
        {
            SendSymbol(str);
            if (QueueIsModerator)
            {
                SCHandler.Item.ActivateModerator(true);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Возвращает 64-битную строку хеша для сохранения в базе данных
        /// </summary>
        /// <param name="input">Строка для шифорования</param>
        /// <returns>Зашифрованная строка</returns>
        public string GetSHA1(string input)
        {
            byte[] data = Encoding.UTF8.GetBytes(input);
            using (SHA512 shaM = new SHA512Managed())
            {
                byte[] result = shaM.ComputeHash(data);
                return Convert.ToBase64String(result);
            }
        }

        /// <summary>
        /// Получает хэш-код переданного файла
        /// </summary>
        /// <param name="fileName">Имя файла</param>
        /// <returns>Хеш-код</returns>
        public string GetHash(string fileName)
        {
            byte[] data = File.ReadAllBytes(fileName);
            using (SHA512 shaM = new SHA512Managed())
            {
                byte[] result = shaM.ComputeHash(data);
                return Convert.ToBase64String(result);
            }
        }

        /// <summary>
        /// Возвращает 64-битную строку хеша для сохранения в базе данных
        /// </summary>
        /// <param name="input">Очередь символов</param>
        /// <returns>Зашифрованная строка</returns>
        public string GetSHA1(Queue<char> input)
        {
            byte[] data = Encoding.UTF8.GetBytes(input.ToArray());
            using (SHA512 shaM = new SHA512Managed())
            {
                byte[] result = shaM.ComputeHash(data);
                return Convert.ToBase64String(result);
            }
        }

        /// <summary>
        /// Возвращает физический UID диска, с которого запущен exe-шник
        /// </summary>
        /// <returns></returns>
        public string GetHardIdLetter()
        {
            var logicalDiskId = GetDiskLetterForExe();
            var deviceId = string.Empty;

            var query = "ASSOCIATORS OF {Win32_LogicalDisk.DeviceID='" + logicalDiskId + "'} WHERE AssocClass = Win32_LogicalDiskToPartition";
            var queryResults = new ManagementObjectSearcher(query);
            var partitions = queryResults.Get();

            foreach (var partition in partitions)
            {
                query = "ASSOCIATORS OF {Win32_DiskPartition.DeviceID='" + partition["DeviceID"] + "'} WHERE AssocClass = Win32_DiskDriveToDiskPartition";
                queryResults = new ManagementObjectSearcher(query);
                var drives = queryResults.Get();

                foreach (var drive in drives)
                    deviceId = drive["PNPDeviceID"].ToString();
            }
            return deviceId;
        }

        /// <summary>
        /// Возвращает букву диска, с которого запущен exe-шник
        /// </summary>
        /// <returns>Буква диска в формате "С:"</returns>
        public string GetDiskLetterForExe()
        {
            string path = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().CodeBase);
            return path.StartsWith("file:") ? path.Substring(6, 2) : "";
        }

        /// <summary>
        /// Получает время последнего входа в систему
        /// </summary>
        /// <returns>Количество секунд последнего входа в систему</returns>

#if TRIAL
        public long GetLastLogon()
        {
            var log = new EventLog
            {
                Source = "Microsoft Windows security auditing.",
                Log = "Security"
            };
            return 
              log.Entries.Cast<EventLogEntry>()
                .Where(entry => (entry.InstanceId == 4624 || entry.InstanceId == 4672))
                .OrderByDescending(i => i.TimeWritten)
                .Select(n => n.TimeWritten.Date.Ticks/TrialConst.TICK_TO_SEC)
                .FirstOrDefault();
        }
#endif
#endregion

        #region Timer

        public static int CntDown { get; private set; } = 0;

        /// <summary>
        /// Отслеживается активность пользователя. 
        /// Функция SendSymbol перехватывает событие нажатия клавиш н сбрасывает переменную _CntDown на 0. Данная функция увеличивает эту переменную на 3 
        /// (время срабатывания таймера в секундах) и сравнивает полученное значение со временем истечения привязанных к ней событий.
        /// Если, например время закрытия функционала пользователя = 15 секунд, то через 5 обращений к функции (если пользотель не работал с клавиатурой и следовательно
        /// _CntDown не сбрасывался на 0) - функция генерирует сообщение о закрытии функционала администратора
        /// </summary>
        public static void Run()
        {
            //new DispatcherTimer(Common.Settings.TIMER_INTERVAL, DispatcherPriority.Background, TimerTick, Dispatcher.CurrentDispatcher).Start();
        }

        private static void TimerTick(object sender, EventArgs e)
        {
#if !NACCESS
            CntDown += Common.Settings.TIMER_INTERVAL.Seconds;
            // Закрытие функционала администратора
            if (Common.Settings.AdminTimeElapsed - CntDown < 0)
                SCHandler.Item.ActivateAdmin(false);

            // Закрытие функционала модератора
            if (Common.Settings.ModerTimeElapsed - CntDown < 0)
                SCHandler.Item.ActivateModerator(false);
#endif
        }


#endregion
    }

    public class ScPswd
    {
        public string Pswd { get; set; }
        public int Length { get; set; }

        /// <summary>
        /// Данные о привязке программы к носителю и пароль администратора обнуляются
        /// </summary>
        public static void Clear()
        {
            Fb.Dictionary.SaveSettingToDb(Settings.Item(NC.admin), null, null);
            Fb.Dictionary.SaveSettingToDb(Settings.Item(NC.user), null, null);

            SCHandler.Item.ClearAdminUserPswd();
        }

        /// <summary>
        /// Загружает пароль администратора
        /// </summary>
        /// <returns>Пароль администратора</returns>
        public static ScPswd LoadAdmin()
        {
            using (LglCommand cmd = new LglCommand(Fb.Connect.CreateCommand()))
            {
                cmd.CommandText = $"select pswd from setting where name = '{Settings.Item(NC.admin)}'";
                string pswd = cmd.ExecuteScalar()?.ToString();

                cmd.CommandText = $"select pswd from setting where name = '{Settings.Item(NC.pswdAdminLength)}'";
                int lengtn = Convert.ToInt32(cmd.ExecuteScalar());

                return new ScPswd { Length = lengtn, Pswd = pswd };
            }
        }

        /// <summary>
        /// Загружает пароль пользователя
        /// </summary>
        /// <returns>Пароль пользователя</returns>
        public static ScPswd LoadUser()
        {
            using (LglCommand cmd = new LglCommand(Fb.Connect.CreateCommand()))
            {
                cmd.CommandText = $"select pswd from setting where name = '{Settings.Item(NC.user)}'";
                return new ScPswd { Pswd = cmd.ExecuteScalar()?.ToString() };
            }
        }

        /// <summary>
        /// Загружает пароль модератора
        /// </summary>
        /// <returns></returns>
        public static ScPswd LoadModerator()
        {
            using (LglCommand cmd = new LglCommand(Fb.Connect.CreateCommand()))
            {
                cmd.CommandText = $"select pswd from setting where name = '{Settings.Item(NC.moderator)}'";
                string pswd = cmd.ExecuteScalar()?.ToString();

                cmd.CommandText = $"select pswd from setting where name = '{Settings.Item(NC.pswdModeratorLength)}'";
                int lengtn = Convert.ToInt32(cmd.ExecuteScalar());

                return new ScPswd { Length = lengtn, Pswd = pswd };
            }
        }

        /// <summary>
        /// Устаноавливается новый пароль для пользователя администратор и
        /// сохраняет в базе данные о диске с которого запущена программа
        /// </summary>
        /// <param name="pswd">Пароль администратора</param>
        public static void SaveAdminPswd(string pswd)
        {
            if (pswd == null)
                throw new WarningException(Common.Res.PasswordRule);
            ;

            _CheckAdminPswd(pswd);
            using (SQLiteTransaction ft = Fb.Connect.BeginTransaction())
            {
                Fb.Dictionary.SaveSettingToDb(Settings.Item(NC.pswdAdminLength), pswd.Length.ToString());

                pswd = SC.Item.GetSHA1(pswd);
                Fb.Dictionary.SaveSettingToDb(Settings.Item(NC.admin), pswd);

                ft.Commit();
            }

            SC.AdminPswd = ScPswd.LoadAdmin();
            SCHandler.Item.SetAdminPswd(pswd);
        }

        /// <summary>
        /// Устанавливается новый пароль для модератора
        /// </summary>
        /// <param name="pswd">Пароль модератора</param>
        public static void SaveModeratorPswd(string pswd)
        {
            if (pswd == null)
                return;

            _CheckModeratorPswd(pswd);
            using (SQLiteTransaction ft = Fb.Connect.BeginTransaction())
            {
                Fb.Dictionary.SaveSettingToDb(Settings.Item(NC.pswdModeratorLength), pswd.Length.ToString());

                pswd = SC.Item.GetSHA1(pswd);
                Fb.Dictionary.SaveSettingToDb(Settings.Item(NC.moderator), pswd);

                ft.Commit();
            }

            SC.ModeratorPswd = ScPswd.LoadModerator();
            SCHandler.Item.SetModeratorPswd(pswd);
        }

        /// <summary>
        /// Сохраняется привязка к железу
        /// </summary>
        public static void SaveUserPswd()
        {
            string pswd = SC.Item.GetSHA1(SC.Item.GetHardIdLetter());
            Fb.Dictionary.SaveSettingToDb(Settings.Item(NC.user), pswd);

            SC.UserPswd = ScPswd.LoadUser();
            SCHandler.Item.SetUserPswd(pswd);
        }

        /// <summary>
        /// Если пароль администратора соответствует условиям проверки, то возвращается пустая строка, если нет - причина несоответствия
        /// </summary>
        public static string CheckAdminPswd(string str)
        {
            try
            {
                _CheckAdminPswd(str);
            }
            catch (Exception e)
            {
                return e.Message;
            }

            return "";
        }

        /// <summary>
        /// Если пароль модератора соответствует условиям проверки, то возвращается пустая строка, если нет - причина несоответствия
        /// </summary>
        public static string CheckModeratorPswd(string str)
        {
            try
            {
                _CheckModeratorPswd(str);
            }
            catch (Exception e)
            {
                return e.Message;
            }

            return "";
        }

#region Helper
        private static void _CheckAdminPswd(string pswd)
        {
            if (string.IsNullOrEmpty(pswd))
                return;

            // Длина не менее Common.Settings.MIN_PSWD_LENGTH знаков
            if (pswd.Length < Common.Settings.MIN_PSWD_LENGTH)
                throw new WarningException(Common.Res.PasswordRule);

            // Должна быть цифра
            Regex regex = new Regex(@"\d");
            if (!regex.IsMatch(pswd))
                throw new WarningException(Common.Res.PasswordRule);

            // Должен быть символ
            regex = new Regex(@"\W");
            if (!regex.IsMatch(pswd))
                throw new WarningException(Common.Res.PasswordRule);

            // Должны быть заглавные буквы
            regex = new Regex(@"[A-Z]|[А-Я]");
            if (!regex.IsMatch(pswd))
                throw new WarningException(Common.Res.PasswordRule);

        }
        private static void _CheckModeratorPswd(string pswd)
        {
            if (string.IsNullOrEmpty(pswd))
                return;

            if (pswd.Length < Common.Settings.MIN_PSWD_LENGTH)
                throw new WarningException(Common.Res.ModeratorPasswordRule);
        }
#endregion

    }
}
