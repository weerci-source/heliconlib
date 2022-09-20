using LIteGL.Core.Observer;
using LIteGL.Core.Ordinary;
using Microsoft.Office.Interop.Excel;
using System.Data;
using System.Data.SQLite;

namespace LIteGL.Core
{
    public static class Common
    {
        /// <summary>
        /// Return object of class notify
        /// </summary>
        public static SysMessage SysMessage => SysMessage.Get;

        /// <summary>
        /// Message to log and on main window
        /// </summary>
        public static UserMessage UserMessage => UserMessage.Get;

        #region Common const

        /// <summary>
        /// The path to programm help file
        /// </summary>
        public static string HelpFile => "LiteGLH.chm";

        public static int WITH_WINDOW = 400;
        public static int HEIGHT_WINDOW = 250;

        #endregion


        //public static readonly ResourceDictionary Dictionary = new ResourceDictionary { Source = new Uri("pack://application:,,,/LIteGL.Core;component/Win/HelWindowStyle.xaml") };

#if DEBUG
        private static readonly SQLiteConnection _Connect = new SQLiteConnection("Data Source = ld.dll");
#else
                private static readonly SQLiteConnection _Connect = new SQLiteConnection("Data Source = ld.dll;Password=ErnscSt8dfgRwesdxcjk00097s5efd12asf");
#endif

        /// <summary>
        /// Main connection to database
        /// </summary>
        public static SQLiteConnection Connect
        {
            get
            {
                if (_Connect.State == ConnectionState.Closed)
                {
                    _Connect.Open();
                    new SQLiteCommand("pragma foreign_keys = on;", _Connect).ExecuteNonQuery();

                }
                return _Connect;
            }
        }

    }


}
