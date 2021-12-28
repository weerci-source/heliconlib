using LiteGL.Model;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Windows;

namespace LiteGL.Data
{
    public class Fb
    {
        public static FbLocus Locus => FbLocus.Item;
        public static FbProfile Profile => FbProfile.Item;
        public static FbDictionary Dictionary => FbDictionary.Item;

#if DEBUG
        private static readonly SQLiteConnection _Connect = new SQLiteConnection("Data Source=ld;");
        private static readonly SQLiteConnection _Res = new SQLiteConnection("Data Source=hel.res;");
#else
        private static readonly SQLiteConnection _Connect = new SQLiteConnection("Data Source=ld;Password=ErnscSt8dfgRwesdxcjk00097s5efd");
        private static readonly SQLiteConnection _Res = new SQLiteConnection("Data Source=hel.res;");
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

        public static SQLiteConnection Res
        {
            get
            {
                if (_Res.State == ConnectionState.Closed)
                {
                    _Res.Open();
                    new LglCommand("pragma foreign_keys = on;", _Res).ExecuteNonQuery();

                }
                return _Res;
            }
        }

        /// <summary>
        /// База данных очищается
        /// </summary>
        public static void ClearDb()
        {
            //Fb.Connect.Close();
            string db_from = @"C:\temp\helicon\dbsql\ld";
            string db_to = @"C:\temp\helicon\LiteGLTests\bin\no_access\ld";
            File.Copy(db_from, db_to, true);
            //Fb.Connect.Open();
            //using (LglCommand cmd = new LglCommand(File.ReadAllText(@"..\..\..\dbsql\lvl.sql"), Fb.Connect))
            //{
            //    int rows = cmd.ExecuteNonQuery();
            //}
        }
        
        public static void UpdateDb()
        {
            VersionDb verDb = Fb.Dictionary.GetVersionSrcDb(Fb.Connect);
            int verRes = Properties.Settings.Default.DB_VER;
            if (verRes < verDb.Ver || verRes == verDb.Ver)
                return;

            string strUpdate = Properties.Settings.Default.UPDATE_2;
            using (SQLiteTransaction ft = Fb.Connect.BeginTransaction())
            {
                using (LglCommand cmd = new LglCommand(Fb.Connect.CreateCommand()))
                {

                    cmd.CommandText = strUpdate;
                    int res = cmd.ExecuteNonQuery();

                    cmd.CommandText = "insert into db (id, crc) values(@id, @crc)";
                    cmd.Parameters.Add("@id", DbType.Int32).Value = verRes;
                    cmd.Parameters.Add("@crc", DbType.String).Value = verDb.Src;
                    cmd.ExecuteNonQuery();
                }
                ft.Commit();
            }
        }

    }

}

