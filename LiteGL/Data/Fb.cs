using System.Data;
using System.Data.SQLite;
using System.IO;

namespace LiteGL.Data
{
    public class Fb
    {
        public static FbLocus Locus => FbLocus.Item;
        public static FbProfile Profile => FbProfile.Item;
        public static FbDictionary Dictionary => FbDictionary.Item;

#if DEBUG
        private static readonly SQLiteConnection _Connect = new SQLiteConnection("Data Source=ld;");
#else
        private static readonly SQLiteConnection _Connect = new SQLiteConnection("Data Source=ld;Password=ErnscSt8dfgRwesdxcjk00097s5efd12asf");
#endif
        public static SQLiteConnection Connect
        {
            get
            {
                if (_Connect.State == ConnectionState.Closed)
                {
                    _Connect.Open();
                    new LglCommand("pragma foreign_keys = on;", _Connect).ExecuteNonQuery();

                }
                return _Connect;
            }
        }

        /// <summary>
        /// База данных очищается
        /// </summary>
        public static void ClearDb()
        {
            using (LglCommand cmd = new LglCommand(File.ReadAllText(@"..\..\..\dbsql\lvl.sql"), Fb.Connect))
            {
                int rows = cmd.ExecuteNonQuery();
            }
        }
               
    }

}

