using System.IO.Compression;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Data.SQLite;

namespace Build
{
    public class Common
    {
        public string OutDirR { get; private set; }
        public string OutDirT { get; private set; }
        public string BinDir { get; private set; }
        public string VersionFile { get; private set; }
        public string PathMSBuild { get; private set; }
        public string ArgsMsBuild {get; private set; }
        public string TriaBuild { get; private set; }
        public string TrialDate { get; private set; }
        public string DbKey { get; private set; }
        public string Version { get; set; }
        public string OutZip { get; set; }
        public string KeyFile { get; set; }
        public string TrialFile { get; set; }

        public static Common Init(string fileName)
        {
            string[] fileText = File.ReadAllLines(fileName);
            Dictionary<string, string> dic = new Dictionary<string, string>();
            foreach (var item in fileText)
            {
                string[] s = item.Split(';');
                dic.Add(s[0].ToUpper().Trim(), s[1].Trim());
            }

            return new Common
            {
                ArgsMsBuild = dic["ARGSMSBUILD"],
                TriaBuild = dic["TRIABUILD"],
                TrialDate = dic["TRIALDATE"],
                BinDir = dic["BINDIR"],
                OutDirR = dic["OUTDIRR"],
                OutDirT = dic["OUTDIRT"],
                PathMSBuild = dic["PATHMSBUILD"],
                VersionFile = dic["VERSIONFILE"],
                DbKey = dic["DBKEY"],
                OutZip = dic["OUTZIP"],
                KeyFile = dic["KEYFILE"],
                TrialFile = dic["TRIALFILE"]
            };

        }

        internal static void DecriptDb(Common c)
        {
            using (SQLiteConnection connect = new SQLiteConnection($@"Data Source={c.OutDirR}\ld;Password={c.DbKey}"))
            {
                connect.Open();
                string hash = GetHash($@"{c.OutDirR}\LiteGL.exe");
                SQLiteCommand command = new SQLiteCommand($"PRAGMA rekey = '';", connect);

                int i = command.ExecuteNonQuery();
                connect.Dispose();
            }
        }

        internal static void EncryptDbAndCrc(Common c)
        {
            string[] strs = File.ReadAllLines($@"{c.TrialFile}");
            for (int i = 0; i < strs.Length; i++)
            {
                if (strs[i].Contains("public DateTime DateEnd"))
                    strs[i] = $"        public DateTime DateEnd = new DateTime({c.TrialDate});";
            }
            File.WriteAllLines($@"{c.TrialFile}", strs);

        }

        internal static void EncryptDbAndCrc(Common c, string option)
        {
            string outDir = option == "" ? c.OutDirR : c.OutDirT;
            using (SQLiteConnection connect = new SQLiteConnection($@"Data Source={outDir}\ld;"))
            {
                connect.Open();
                string hash = GetHash($@"{outDir}\LiteGL.exe");
                SQLiteCommand command = new SQLiteCommand($"update db set crc = '{hash}' where id = 1", connect);
                command.ExecuteNonQuery();
                command.CommandText = $"PRAGMA rekey = '{c.DbKey}';";
                int i = command.ExecuteNonQuery();

                command.Dispose();
                connect.Dispose();
            }
        }

        public static string GetHash(string fileName)
        {
            byte[] data = File.ReadAllBytes(fileName);
            SHA512 shaM = new SHA512Managed();
            byte[] result = shaM.ComputeHash(data);
            return Convert.ToBase64String(result);
        }

        public static void SetVersion(Common c)
        {
            string[] strs = File.ReadAllLines($@"{c.VersionFile}");
            for (int i = 0; i < strs.Length; i++)
            {
                if (strs[i].StartsWith("[assembly: AssemblyVersion") || strs[i].StartsWith("[assembly: AssemblyFileVersion("))
                {
                    Regex regex = new Regex(@"\d+\.\d+\.\d+\.\d+");

                    string[] ver = regex.Match(strs[i]).Value.Split('.');
                    ver[3] = (Convert.ToInt32(ver[3]) + 1).ToString();
                    c.Version = ver.Aggregate((n, next) => n + '.' + next);
                    strs[i] = regex.Replace(strs[i], c.Version);
                }
            }
            File.WriteAllLines($@"{c.VersionFile}", strs);
        }

        internal static void SetKey(Common c)
        {
            string[] strs = File.ReadAllLines($@"{c.KeyFile}");
            for (int i = 0; i < strs.Length; i++)
            {
                if (strs[i].Contains("Data Source=ld;Password="))
                {
                    strs[i] = $"        private static readonly SQLiteConnection _Connect = new SQLiteConnection(\"Data Source=ld;Password={c.DbKey}\");";
                    break;
                }
            }
            File.WriteAllLines($@"{c.KeyFile}", strs);
        }

        public static void CopyProjectFile(Common c, string option)
        {
            string outDir = option == "" ? c.OutDirR : c.OutDirT;
            string dir = option == "" ? "Release" : "Trial";
            DirectoryInfo di = Directory.CreateDirectory($@"{outDir}\plugs");

            File.Copy($@"{c.BinDir}\{dir}\LiteGL.exe", $@"{outDir}\LiteGL.exe");
            File.Copy($@"{c.BinDir}\{dir}\ld", $@"{outDir}\ld");
            File.Copy($@"{c.BinDir}\{dir}\LiteGLH.chm", $@"{outDir}\LiteGLH.chm");
            File.Copy($@"{c.BinDir}\{dir}\System.Data.SQLite.dll", $@"{outDir}\System.Data.SQLite.dll");
            File.Copy($@"{c.BinDir}\{dir}\Xceed.Wpf.Toolkit.dll", $@"{outDir}\Xceed.Wpf.Toolkit.dll");
            File.Copy($@"{c.BinDir}\{dir}\x86\SQLite.Interop.dll", $@"{outDir}\SQLite.Interop.dll");
            File.Copy($@"{c.BinDir}\{dir}\hel.res", $@"{outDir}\hel.res");
            File.Copy($@"{c.BinDir}\{dir}\plugs\blend.dll", $@"{outDir}\plugs\blend.dll");
            File.Copy($@"{c.BinDir}\{dir}\plugs\relative.dll", $@"{outDir}\plugs\relative.dll");
            File.Copy($@"{c.BinDir}\{dir}\plugs\HelLocus.dll", $@"{outDir}\plugs\HelLocus.dll");
            File.Copy($@"{c.BinDir}\{dir}\plugs\WpfMath.dll", $@"{outDir}\plugs\WpfMath.dll");
            File.Copy($@"{c.BinDir}\{dir}\plugs\Settings.dll", $@"{outDir}\plugs\Settings.dll");
        }

        public static void Compile(Common com, string option)
        {
            Process proc;
            switch (option)
            {
                case "trial":
                    proc = Process.Start($@"{com.PathMSBuild}", $@"{com.ArgsMsBuild}");
                    break;
                default:
                    proc = Process.Start($@"{com.PathMSBuild}", $@"{com.TriaBuild}");
                    break;
            }
            
            proc.WaitForExit();
        }

        public static void AddToZip(Common c, string option)
        {
            string outDir = option == "" ? c.OutDirR : c.OutDirT;
            string name = option == "" ? "" : "_trail";
            ZipFile.CreateFromDirectory(outDir, $@"{c.OutZip}\{c.Version}{name}.zip");
        }

        /// <summary>
        /// Устанавливается дата окончания триального периода в формате: 2021, 11, 12
        /// </summary>
        public static void SetTrialDate(Common c)
        {

            string[] strs = File.ReadAllLines($@"{c.TrialFile}");
            for (int i = 0; i < strs.Length; i++)
            {
                if (strs[i].Contains("public DateTime DateEnd"))
                    strs[i] = $"        public DateTime DateEnd = new DateTime({c.TrialDate});";
            }
            File.WriteAllLines($@"{c.TrialFile}", strs);
        }


    }
}