using System;
using System.Data.SQLite;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace LGBuild
{
    public class Common
    {
        /// <summary>
        /// Версия программы
        /// </summary>
        public static string Version { get; set; }

        /// <summary>
        /// Запуск компиляции проекта
        /// </summary>
        /// <param name="file">Имя запускаемого bat-файла</param>
        /// <param name="res">Имя файла с результатом работы bat-файла</param>
        public static void CompileExec(string file, string res)
        {
            Process myProcess = new Process();
            myProcess.StartInfo.FileName = "cmd.exe";
            myProcess.StartInfo.Arguments = $@"/C cd {Path.GetDirectoryName(file)}  & {Path.GetFileName(file)} > {Ini.Get.ProjectDir}\{res}";
            myProcess.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
            myProcess.StartInfo.CreateNoWindow = true;
            myProcess.Start();
            myProcess.WaitForExit();
        }

        public static void DotExec(string file, string res)
        {
            Process myProcess = new Process();
            myProcess.StartInfo.FileName = "cmd.exe";
            myProcess.StartInfo.Arguments = $@"/C cd {Path.GetDirectoryName(file)}  & {Path.GetFileName(file)} > {res}";
            myProcess.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
            myProcess.StartInfo.CreateNoWindow = true;
            myProcess.Start();
            myProcess.WaitForExit();
        }

        /// <summary>
        /// Из каталога удаляются все файлы
        /// </summary>
        /// <param name="path"></param>
        public static void ClearDirectory(string path) => new DirectoryInfo(path).GetFiles().ToList().ForEach(x => x.Delete());

        /// <summary>
        /// Устанавливается очередная версия сборки.
        /// Считывается текущая версия и последнее значение увеличивается на единицу
        /// </summary>
        public static void SetVersion()
        {

            string[] strs = File.ReadAllLines($@"{Ini.Get.ProjectDir}\Properties\AssemblyInfo.cs");
            for (int i = 0; i < strs.Length; i++)
            {
                if (strs[i].StartsWith("[assembly: AssemblyVersion") || strs[i].StartsWith("[assembly: AssemblyFileVersion("))
                {
                    Regex regex = new Regex(@"\d+\.\d+\.\d+\.\d+");

                    string[] ver = regex.Match(strs[i]).Value.Split('.');
                    ver[3] = (Convert.ToInt32(ver[3]) + 1).ToString();
                    Version = ver.Aggregate((n, next) => n + '.' + next);
                    strs[i] = regex.Replace(strs[i], Version);
                }
            }
            File.WriteAllLines($@"{Ini.Get.ProjectDir}\Properties\AssemblyInfo.cs", strs);
        }

        /// <summary>
        /// Устанавливается дата окончания триального периода в формате: 2021, 11, 12
        /// </summary>
        public static void SetTrialDate(string dt)
        {

            string[] strs = File.ReadAllLines($@"{Ini.Get.ProjectDir}\CommonSet\Trial.cs");
            for (int i = 0; i < strs.Length; i++)
            {
                if (strs[i].Contains("public DateTime DateEnd"))
                    strs[i] = $"        public DateTime DateEnd = new DateTime({dt});";
            }
            File.WriteAllLines($@"{Ini.Get.ProjectDir}\CommonSet\Trial.cs", strs);
        }

        /// <summary>
        /// Скомпилированные файлы копируются в итоговую директорию
        /// </summary>
        public static void CopyProjectFile()
        {

            File.Copy($@"{Ini.Get.ProjectDir}\bin\TRIAL\LiteGL.exe", $@"{Ini.OutDirTrial}\LiteGL.exe");
            File.Copy($@"{Ini.Get.ProjectDir}\bin\Release\LiteGL.exe", $@"{Ini.OutDirRelease}\LiteGL.exe");

            File.Copy($@"{Ini.Get.ProjectDir}\bin\TRIAL\ld", $@"{Ini.OutDirTrial}\ld");
            File.Copy($@"{Ini.Get.ProjectDir}\bin\Release\ld", $@"{Ini.OutDirRelease}\ld");

            File.Copy($@"{Ini.Get.ProjectDir}\bin\TRIAL\LiteGLH.chm", $@"{Ini.OutDirTrial}\LiteGLH.chm");
            File.Copy($@"{Ini.Get.ProjectDir}\bin\Release\LiteGLH.chm", $@"{Ini.OutDirRelease}\LiteGLH.chm");

            File.Copy($@"{Ini.Get.ProjectDir}\bin\TRIAL\System.Data.SQLite.dll", $@"{Ini.OutDirTrial}\System.Data.SQLite.dll");
            File.Copy($@"{Ini.Get.ProjectDir}\bin\Release\System.Data.SQLite.dll", $@"{Ini.OutDirRelease}\System.Data.SQLite.dll");

            File.Copy($@"{Ini.Get.ProjectDir}\bin\TRIAL\Xceed.Wpf.Toolkit.dll", $@"{Ini.OutDirTrial}\Xceed.Wpf.Toolkit.dll");
            File.Copy($@"{Ini.Get.ProjectDir}\bin\Release\Xceed.Wpf.Toolkit.dll", $@"{Ini.OutDirRelease}\Xceed.Wpf.Toolkit.dll");

            File.Copy($@"{Ini.Get.ProjectDir}\bin\TRIAL\x86\SQLite.Interop.dll", $@"{Ini.OutDirTrial}\SQLite.Interop.dll");
            File.Copy($@"{Ini.Get.ProjectDir}\bin\Release\x86\SQLite.Interop.dll", $@"{Ini.OutDirRelease}\SQLite.Interop.dll");

        }

        /// <summary>
        /// Шифруется база данных
        /// </summary>
        public static void EncryptDbAndCrc()
        {

            //using (SQLiteConnection connect = new SQLiteConnection(@$"Data Source={Ini.OutDirTrial}\ld;"))
            //{
            //    connect.Open();
            //    string hash = GetHash($@"{Ini.OutDirTrial}\LiteGL.exe");
            //    SQLiteCommand command = new SQLiteCommand($"update db set crc = '{hash}' where id = 1", connect);
            //    command.ExecuteNonQuery();
            //    command.CommandText ="PRAGMA rekey = 'ErnscSt8dfgRwesdxcjk00097s5efd';";
            //    command.ExecuteNonQuery();

            //    command.Dispose();
            //    connect.Dispose();
            //}

            using (SQLiteConnection connect = new SQLiteConnection(@$"Data Source=C:\temp\helicon\out\build\ld;"))
            {
                connect.Open();
                string hash = GetHash(@"C:\temp\helicon\out\build\LiteGL.exe");
                SQLiteCommand command = new SQLiteCommand($"update db set crc = '{hash}' where id = 1", connect);
                command.ExecuteNonQuery();
                command.CommandText = "PRAGMA rekey = 'ErnscSt8dfgRwesdxcjk00097s5efd';";
                command.ExecuteNonQuery();
                command.Dispose();
                connect.Dispose();
            }
        }

        /// <summary>
        /// Вычисляется hash exe-файла и сохраняется в базу данных
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static string GetHash(string fileName)
        {
            byte[] data = File.ReadAllBytes(fileName);
            using SHA512 shaM = new SHA512Managed();
            byte[] result = shaM.ComputeHash(data);
            return Convert.ToBase64String(result);
        }

        /// <summary>
        /// Проекты добавляются в архив
        /// </summary>
        public static void AddToZip()
        {
            ZipFile.CreateFromDirectory(Ini.OutDirRelease, $@"{Ini.OutDir}\{Version}.zip");
            ZipFile.CreateFromDirectory(Ini.OutDirTrial, $@"{Ini.OutDir}\{Version}_trial.zip");
        }

    }
}
