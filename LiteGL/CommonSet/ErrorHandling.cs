using LIteGL.Core.Ordinary;
using System;
using System.Data.SQLite;
using System.IO;
using System.Text;
using System.Windows;

namespace LiteGL.CommonSet
{
    public static class ErrorHandling
    {
        public static void Handle(Exception e)
        {
            switch (e.GetType().Name)
            {
                case "EmptyException":
                    break;
                case "SQLiteException":
                    FSQLiteExceptionMessage(e as SQLiteException);
                    break;
                case "LoadProfileException":
                    LoadProfileExceptionMessage(e as LoadProfileException);
                    break;
                case "ReportException":
                    ReportExceptionMessage(e as ReportException);
                    break;
                case "WarningException":
                    WarningExceptionMessage(e as WarningException);
                    break;
                default:
                    UserMessage.Get.Send(e.Message,  MessageBoxImage.Warning, e.StackTrace, true);
                    //MessageBox.Show(e.Message, application_error, MessageBoxButton.OK, MessageBoxImage.Error);
                    //ToLog(e);
                    break;
            }
        }

        /// <summary>
        /// Запись ошибки в лог программы
        /// </summary>
        /// <param name="e"></param>
        public static void ToLog(Exception e)
        {
            try
            {
                using (FileStream fileStream = new FileStream(
                        Common.Routing.CheckDomainBase(AppDomain.CurrentDomain.BaseDirectory) + "LiteGL.log",
                        FileMode.Append,
                        FileAccess.Write,
                        FileShare.None))
                {
                    using (StreamWriter streamWriter = new StreamWriter(fileStream))
                    {
                        StringBuilder strBuild = new StringBuilder("");
                        strBuild.Append(DateTime.Now.ToString() + "\t");
                        if (e is MegaCException me)
                            strBuild.Append(me.Text + "\t");

                        strBuild.Append(e.Message + "\r\n");

                        if (e.InnerException != null)
                            strBuild.Append(e.InnerException.Message + "\r\n");
                        strBuild.Append(e.StackTrace + "\r\n");

                        streamWriter.WriteLine(strBuild.ToString());
                    }
                }
            }
            catch
            {
                return;
            }
        }

        private static void FSQLiteExceptionMessage(SQLiteException e)
        {
            StringBuilder sb = new StringBuilder();
            switch (e.ErrorCode)
            {
                case 19:
                    if (e.Message.Contains("UNIQUE constraint failed: allele.name, allele.locus_Id")
                        || e.Message.Contains("UNIQUE constraint failed: temp_allele.name, temp_allele.locus_Id"))  
                        sb.Append(unique_allele_name);
                    else if (e.Message.Contains("UNIQUE constraint failed: locus.name"))
                        sb.Append(unique_locus_name);
                    else if (e.Message.Contains("NOT NULL constraint failed: Locus.Name") ||
                            (e.Message.Contains("CHECK constraint failed: Locus")))
                        sb.Append(not_null_locus_name);
                    else
                        sb.Append(e.Message);
                    //MessageBox.Show(sb.ToString(), Common.Res.ExceptionBaseWarrning, MessageBoxButton.OK, MessageBoxImage.Warning);
                    UserMessage.Get.Send(sb.ToString(), MessageBoxImage.Warning);
                    break;
                default:
                    //MessageBox.Show(e.Message, Common.Res.ExceptionBaseWarrning, MessageBoxButton.OK, MessageBoxImage.Warning);
                    UserMessage.Get.Send(e.Message, MessageBoxImage.Error, e.StackTrace, true);
                    break;
            }
            ToLog(e);
        }

        private static void WarningExceptionMessage(WarningException e)
        {
            UserMessage.Get.Send($"{e.Text}\r\n{e.Message}", MessageBoxImage.Warning);
            //MessageBox.Show($"{e.Text}\r\n{e.Message}", application_error, MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private static void LoadProfileExceptionMessage(LoadProfileException e)
        {
            UserMessage.Get.Send($"{LoadProfileException.error_load_profile_file}\r\n{e.Message}", MessageBoxImage.Warning);
            //MessageBox.Show($"{LoadProfileException.error_load_profile_file}\r\n{e.Message}", application_error, MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        private static void ReportExceptionMessage(ReportException e)
        {
            UserMessage.Get.Send($"{e.Text}\r\n{e.Message}", MessageBoxImage.Warning, e.StackTrace, true);
            //MessageBox.Show($"{e.Text}\r\n{e.Message}", application_error, MessageBoxButton.OK, MessageBoxImage.Warning);
            //ToLog(e);
        }

        private static readonly string unique_locus_name = Common.Res.ExceptionUniqueLocusName;
        private static readonly string unique_allele_name = Common.Res.ExceptionUniqueAlleleName;
        private static readonly string not_null_locus_name = Common.Res.ExceptionNullLocusName;
        private static readonly string application_error = Common.Res.ExceptionApplication;
    }

    /// <summary>
    /// Класс обработки ошибок возникающих при загрузке профиля
    /// </summary>
    [Serializable]
    public sealed class LoadProfileException : MegaCException
    {
        public LoadProfileException(Exception e) : base(e) { }
        public LoadProfileException(Exception e, string message) : base(e, message) { }

        public static string extension_file_error = Common.Res.ExceptionFileExError;
        public static string not_find_locus_allele_error = Common.Res.ExceptionLocusFileFound;
        public static string error_load_profile_file = PluggersRes.error_load_profile_file;
    }

    [Serializable]
    public sealed class ReportException : MegaCException
    {
        public ReportException(Exception e) : base(e) { }
        public ReportException(Exception e, string message) : base(e, message) { }

        public static string not_find_excel_error = Common.Res.ExceptionInstallExcel;
        public static string not_find_allele_in_locus_error = Common.Res.ExceptionExistsAlleleForLocus;
        public static string not_find_word_error = Common.Res.ExceptionInstallWord;
    }

    [Serializable]
    public class MegaCException : Exception
    {
        private readonly Exception e;

        public MegaCException(Exception e)
        {
            this.e = e;
        }
        public MegaCException(Exception e, string message) : this(e)
        {
            Text = message;
        }

        public new Exception InnerException => e.InnerException;
        public override string StackTrace => e.StackTrace;
        public override string Message => e.Message;
        public string Text { get; }
    }

    [Serializable]
    public class WarningException : Exception
    {
        private Exception _Exception;

        public WarningException(string message)
        {
            _Exception = new Exception(message);
        }

        public WarningException(Exception e)
        {
            _Exception = e;
        }
        public WarningException(Exception e, string message) : this(e)
        {
            Text = message;
        }

        public new Exception InnerException => _Exception.InnerException;
        public override string StackTrace => _Exception.StackTrace;
        public override string Message => _Exception.Message;
        public string Text { get; }
    }

    public class EmptyException : Exception { }
}
