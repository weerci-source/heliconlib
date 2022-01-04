using LiteGL.CommonSet;
using LiteGL.Compute;
using LiteGL.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Linq;

namespace LiteGL.Data
{
    public class FbDictionary
    {

        #region Methods

        /// <summary>
        /// Сохраняет xml-текст с настройками в базе данных
        /// </summary>
        /// <param name="str"></param>
        public void SaveSettingToDb(string name, string pswd, string s = null)
        {
            using (LglCommand cmd = new LglCommand(Fb.Connect.CreateCommand()))
            {
                pswd = pswd ?? String.Empty;
                s = s ?? String.Empty;

                cmd.CommandText = "select id from setting where name = @name";
                cmd.Parameters.Add("@name", DbType.String).Value = name;
                int id = Convert.ToInt32(cmd.ExecuteScalar());

                cmd.Parameters.Add("@pswd", DbType.String).Value = pswd;
                cmd.Parameters.Add("@text", DbType.String).Value = s;
                if (id == 0)
                    cmd.CommandText = "insert into setting (name, pswd, TXTBLOB) values (@name, @pswd, @text);";
                else
                    cmd.CommandText = "update setting set pswd = @pswd, txtblob = @text where name = @name;";

                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Выгружает из базы данных файл с настройками программы
        /// </summary>
        /// <returns>XML-файл с настройками программы</returns>
        public string LoadSettingFromDb(string settingName)
        {
            using (LglCommand cmd = new LglCommand(Fb.Connect.CreateCommand()))
            {
                cmd.CommandText = $"select TXTBLOB from setting where name = '{settingName}'";
                return cmd.ExecuteScalar()?.ToString();
            }
        }

        /// <summary>
        /// Возвращает версию базы данных
        /// </summary>
        /// <returns></returns>
        public int GetVersionDb(SQLiteConnection connect)
        {
            try
            {
                using (LglCommand cmd = new LglCommand(connect.CreateCommand()))
                {
                    cmd.CommandText = "select max(id) from db";

                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch
            {
                return 0;
            }
        }

        /// <summary>
        /// Возвращает версию базы данных и ее src код
        /// </summary>
        /// <returns></returns>
        public VersionDb GetVersionSrcDb(SQLiteConnection connect)
        {
            VersionDb res = new VersionDb();
            try
            {
                using (LglCommand cmd = new LglCommand(connect.CreateCommand()))
                {
                    cmd.CommandText = "select max(id), crc from db";

                    SQLiteDataReader r = cmd.ExecuteReader();
                    while (r.Read())
                        res = new VersionDb
                        {
                            Ver = Convert.ToInt32(r[2]),
                            Src = r[3].ToString()
                        };
                }
                return res;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Выгружает из базы данных шаблон отчета
        /// </summary>
        /// <param name="name">Имя шаблона отчета</param>
        public string LoadReportFromDb(string name)
        {
            return LoadSettingFromDb(name);
        }
        /// <summary>
        /// Из базы данных загружается шаблон отчете для метода расчета ( с учетом опций)
        /// </summary>
        /// <param name="ct"></param>
        /// <returns></returns>
        public string LoadReportTemplate(string ct)
        {
            using (SQLiteCommand cmd = Fb.Res.CreateCommand())
            {
                cmd.CommandText = $"select TEXTBLOB from REPORT_ENG where name = '{ct}'";
                string res = cmd.ExecuteScalar()?.ToString();
                
                if (string.IsNullOrEmpty(res))
                {
                    cmd.CommandText = $"select TEXTBLOB from REPORT_ENG where name = 'empty'";
                    res = cmd.ExecuteScalar()?.ToString();
                }

                return res;
            }
        }

        /// <summary>
        /// Из базы выгружается список языков
        /// </summary>
        /// <returns></returns>
        public List<Lang> LoadLang()
        {
            List<Lang> result = new List<Lang>();
            using (LglCommand cmd = new LglCommand(Fb.Connect.CreateCommand()))
            {
                cmd.CommandText = "select * from culture";
                SQLiteDataReader r = cmd.ExecuteReader();
                while (r.Read())
                    result.Add(new Lang
                    {
                        Id = Convert.ToInt32(r[2]),
                        Name = r[3].ToString()
                    });
            }
            return result;
        }

        /// <summary>
        /// Из базы выгружается методы отображения значений
        /// </summary>
        /// <returns></returns>
        public List<Tuple<int, string>> LoadViewMethods()
        {
            List<Tuple<int, string>> result = new List<Tuple<int, string>>();
            using (LglCommand cmd = new LglCommand(Fb.Res.CreateCommand()))
            {
                cmd.CommandText = _GetSqlGroupSetting("method_view_result");
                SQLiteDataReader r = cmd.ExecuteReader();
                while (r.Read())
                    result.Add(new Tuple<int, string>
                    (Convert.ToInt32(r[2]), r[3].ToString()));
            }
            return result;
        }

        /// <summary>
        /// Из базы выгружается методы расчета среднего в мутациях
        /// </summary>
        /// <returns></returns>
        public List<Tuple<int, string>> LoadCalcAvg()
        {
            List<Tuple<int, string>> result = new List<Tuple<int, string>>();
            using (LglCommand cmd = new LglCommand(Fb.Res.CreateCommand()))
            {
                cmd.CommandText = _GetSqlGroupSetting("calc_avg"); ;
                SQLiteDataReader r = cmd.ExecuteReader();
                while (r.Read())
                    result.Add(new Tuple<int, string>
                    (Convert.ToInt32(r[2]), r[3].ToString()));
            }
            return result;
        }

        /// <summary>
        /// Из базы выгружается группы таблиц
        /// </summary>
        /// <returns>Если набор данных пуст - возвращается null</returns>
        public List<GroupTable> LoadGroup(SQLiteConnection fbConnection)
        {
            List<GroupTable> result = new List<GroupTable>();
            try
            {
                using (LglCommand cmd = new LglCommand(fbConnection.CreateCommand()))
                {
                    cmd.CommandText = "select * from group_table";
                    SQLiteDataReader r = cmd.ExecuteReader();
                    while (r.Read())
                        result.Add(new GroupTable
                        {
                            Id = Convert.ToInt32(r[2]),
                            Name = r[3].ToString()
                        });
                }
                return result;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Получаем набор данных из таблицы базы данных
        /// </summary>
        /// <param name="connect">Соединение с базой</param>
        /// <param name="tableName">Имя таблицы</param>
        /// <returns>Набор данных</returns>
        public DataTable GetDataTable(SQLiteConnection connect, string tableName)
        {
            DataTable result = new DataTable(tableName);
            SQLiteDataAdapter adapter = new SQLiteDataAdapter($"select * from {tableName}", connect);
            adapter.Fill(result);
            return result;
        }

        /// <summary>
        /// Из полученного набора данных формирует запрос для внесения данных
        /// </summary>
        /// <param name="dataTable"></param>
        /// <returns></returns>
        public List<string> GetInsertStatement(DataTable dataTable)
        {
            var result = new List<string>();
            foreach (DataRow item in dataTable.Rows)
            {
                List<string> values = new List<string>();
                for (int i = 0; i < item.ItemArray.Length; i++)
                {
                    //Debug.WriteLine(dataTable.Columns[i].DataType.Name);
                    //Debug.WriteLine(dataTable.Columns[i].GetType().Name);
                    switch (dataTable.Columns[i].DataType.Name)
                    {
                        case "String":
                            values.Add($"'{item[i].ToString()}'");
                            break;
                        case "Decimal":
                            values.Add($"'{item[i].ToString().Replace(',', '.')}'");
                            break;
                        default:
                            values.Add($"{item[i].ToString()}");
                            break;
                    }
                }
                result.Add(
                    $"insert into {dataTable.TableName} (" +
                    $"{dataTable.Columns.Cast<DataColumn>().Select(n => n.ColumnName).Aggregate((n, next) => n + ", " + next)}" +
                    $") values ({values.Select(n => n.ToString()).Aggregate((n, next) => n + ", " + next)})"
                );
            }
            return result;
        }

        /// <summary>
        /// Из базы выгружается список таблиц, связанный с переданным списком групп
        /// </summary>
        /// <param name="groupTable">Список групп таблиц</param>
        /// <returns>Список таблиц, содержащихся в группе. Если список групп пуст, возвращается null, если произошла
        /// ошибка доступа к таблицам - так же null</returns>
        public List<CopyTable> LoadCopyTable(List<GroupTable> groupTable, SQLiteConnection connect)
        {
            if (groupTable.Count() == 0)
                return null;

            List<CopyTable> result = new List<CopyTable>();
            try
            {
                using (LglCommand cmd = new LglCommand(connect.CreateCommand()))
                {
                    cmd.CommandText = $"select name, ord_id, ver_id, gen from copy_table where group_id in (" +
                        $"{groupTable.Select(n => n.Id.ToString()).Aggregate(string.Empty, (n, next) => n == string.Empty ? next : n + ", " + next)})";
                    SQLiteDataReader r = cmd.ExecuteReader();
                    while (r.Read())
                        result.Add(new CopyTable
                        {
                            Name = r[0].ToString(),
                            Ord = Convert.ToInt32(r[1]),
                            Ver = Convert.ToInt32(r[2]),
                            Gen = r[3].ToString()
                        });
                }
                return result;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Из базы данных выгружаются ресурсы
        /// </summary>
        /// <param name="culture">Язык ресурсов</param>
        /// <returns>Словарь ресурсов</returns>
        public Dictionary<string, string> LoadResources(int culture_id)
        {
            Dictionary<string, string> result = new Dictionary<string, string>();
            using (LglCommand cmd = new LglCommand(Fb.Connect.CreateCommand()))
            {
                cmd.CommandText = $"select * from resource where culture_id = {culture_id}";
                SQLiteDataReader r = cmd.ExecuteReader();
                while (r.Read())
                    result.Add(r[2].ToString(), r[3].ToString());
            }
            return result;
        }

        /// <summary>
        /// Returns a class containing the names of Excel cells to fill in with profile data
        /// </summary>
        /// <returns>RangeExcel class</returns>
        public RangeExcel GetRangeForCard(NC nc)
        {
            return nc == NC.template_ik2 ?
                new RangeExcel
                {
                    ProfieStr = LoadSettingFromDb(Settings.Item(NC.range_profle_ik2)),
                    LocusesStr = LoadSettingFromDb(Settings.Item(NC.range_locuses_ik2)),
                    AlleliesStr = LoadSettingFromDb(Settings.Item(NC.range_allele_ik2)),
                } :
                new RangeExcel
                {
                    ProfieStr = LoadSettingFromDb(Settings.Item(NC.range_profle)),
                    LocusesStr = LoadSettingFromDb(Settings.Item(NC.range_locuses)),
                    AlleliesStr = LoadSettingFromDb(Settings.Item(NC.range_allele)),
                };
        }

        #endregion

        #region Constructors

        private static readonly object obj = new FbDictionary();
        private static FbDictionary _FbDictionary;
        public static FbDictionary Item
        {
            get
            {
                lock (obj)
                {
                    if (_FbDictionary == null)
                        _FbDictionary = new FbDictionary();
                }
                return _FbDictionary;
            }
        }

        #endregion

        #region Helper

        /// <summary>
        /// Выгружается значение конкретной настройки по имени в таблице settings
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        private string _GetSqlSetting(string name)
        {
            return $"select s.id, r.value from settings s left join LG_{PluggersRes.GetLang(Common.Settings.Lang)} r on s.lg_name = r.name where s.name = '{name}'";
        }

        /// <summary>
        /// Выгружается группа настроек
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        private string _GetSqlGroupSetting(string name)
        {
            return $"select s.id, r.value from settings s left join LG_{PluggersRes.GetLang(Common.Settings.Lang)} r on s.lg_name = r.name " +
                   $" left join set_group sg on sg.id = s.group_id where sg.name = '{name}' order by s.ord";
        }

        #endregion

    }
}
