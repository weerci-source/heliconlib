using System;
using System.IO;
using System.Xml.Serialization;

namespace LGBuild
{
    /// <summary>
    /// Класс singleton, содержащий настройки компиляции
    /// </summary>
    [Serializable]
    public class Ini
    {
        #region Properties

        /// <summary>
        /// Каталог с готовыми программами 
        /// </summary>
        public static string OutDirTrial { get; set; } = @"C:\temp\LiteGeneLib\Out\trial";
        public static string OutDirRelease { get; set; } = @"C:\temp\LiteGeneLib\Out\release";
        public static string OutDir { get; set; } = @"C:\temp\LiteGeneLib\Out";


        /// <summary>
        /// Путь к директории с bat-файлами
        /// </summary>
        public string PathToBat { get; set; } = @"C:\temp\LiteGeneLib\LgBuildEx\bats\";

        /// <summary>
        /// Директория проекта
        /// </summary>
        public string ProjectDir { get; set; } = @"C:\temp\LiteGeneLib\LiteGL\";

        /// <summary>
        /// Bat-файл с триальной версией компиляции
        /// </summary>
        public string BatTrial { get; set; } = $@"C:\temp\LiteGeneLib\LGBuildEx\bats\trial.bat";

        /// <summary>
        /// Bat-файл с релизной версией компиляции
        /// </summary>
        public string BatRelease { get; set; } = $@"C:\temp\LiteGeneLib\LGBuildEx\bats\release.bat";

        /// <summary>
        /// Путь к компилятору MsBuild
        /// </summary>
        public string BuilderPath { get; set; } = @"C:\Program Files (x86)\Microsoft Visual Studio\2019\Enterprise\MSBuild\Current\Bin\msbuild.exe";

        /// <summary>
        /// Файл проекта с конфигурацией Trial
        /// </summary>
        public string TrialArg { get; set; } = @"""C:\temp\LiteGeneLib\LiteGL\LiteGL.csproj"" /p:configuration=trial ";

        /// <summary>
        /// Файл проекта с конфигурацией Release
        /// </summary>
        public string ReleaseArg { get; set; } = @"""C:\temp\LiteGeneLib\LiteGL\LiteGL.csproj"" /p:configuration=release ";

        /// <summary>
        /// Соединение с базой данных
        /// </summary>
        public string DbConnect { get; set; } = "Data Source=ld;";

        /// <summary>
        /// Ключ шифрования базы данных
        /// </summary>
        public string DbKey { get; set; } = "ErnscSt8dfgRwesdxcjk00097s5efd";

        /// <summary>
        /// Время окончания триального периода
        /// </summary>
        public string TrialData { get; set; } = "2021, 01, 01";

        #endregion

        #region Helper

        private static readonly XmlSerializer formatter = new XmlSerializer(typeof(Ini));

        public static void Save(Ini ini)
        {
            using FileStream fs = new FileStream(AppDomain.CurrentDomain.BaseDirectory + "LgBuildEx.xml", FileMode.Create);
            formatter.Serialize(fs, ini);
        }

        private static Ini Load()
        {
            try
            {
                using FileStream fs = new FileStream(AppDomain.CurrentDomain.BaseDirectory + "LgBuildEx.xml", FileMode.OpenOrCreate);
                return (Ini)formatter.Deserialize(fs);
            }
            catch
            {
                return new Ini();
            }
        }

        private static readonly object syncRoot = new Object();
        private static Ini _Ini;
        public static Ini Get
        {
            get
            {
                lock (syncRoot)
                {
                    if (_Ini == null)
                        _Ini = Ini.Load();
                }
                return _Ini;
            }
        }

        private Ini() { }

        #endregion

    }
}
