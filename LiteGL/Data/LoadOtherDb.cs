using LiteGL.CommonSet;
using LiteGL.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Linq;

namespace LiteGL.Data
{
    public class LoadFromDb : IDisposable
    {
        #region Consrtuctors 

        private readonly SQLiteConnection _Connect;
        private readonly string _FileName;

        public LoadFromDb(string fileName)
        {
            _FileName = fileName;
            _Connect = new SQLiteConnection(_FileName);
            _Connect.Open();
        }

        #endregion

        /// <summary>
        /// Загружаются значения из таблиц внешней базы в базу текущую
        /// </summary>
        /// <param name="groupTable">Таблицы для копирования</param>
        public void Load(List<CopyTable> copyTable)
        {
            using (SQLiteTransaction ft = Fb.Connect.BeginTransaction())
            {
                using (LglCommand cmd = new LglCommand(string.Empty, Fb.Connect, ft))
                {
                    // Удаляем данные из выбранных таблиц
                    foreach (var item in copyTable.OrderByDescending(n => n.Ord))
                    {
                        cmd.CommandText = $"delete from {item.Name}";
                        cmd.ExecuteNonQuery();
                    }

                    // Заливаем новые данные
                    foreach (var item in copyTable.OrderBy(n => n.Ord))
                    {
                        DataTable dt = Fb.Dictionary.GetDataTable(_Connect, item.Name);
                        if (dt.TableName == Settings.Item(NC.config))
                        {
                            foreach (DataRow row in dt.Rows)
                            {
                                object s = row[3] ?? row[3].ToString();
                                Fb.Dictionary.SaveSettingToDb(row[1].ToString(), row[2].ToString(), s.ToString());
                            }
                        }
                        else
                            foreach (var inst in Fb.Dictionary.GetInsertStatement(dt))
                            {
                                cmd.CommandText = inst;
                                cmd.ExecuteNonQuery();
                            }

                        // Если с таблицей связан генератор - получаем 
                        //максимальное значение для идентификатора таблицы и устанавливаем значение для генератора
                        if (!String.IsNullOrEmpty(item.Gen))
                        {
                            cmd.CommandText = $"select max(id) from {item.Name}";

                            var res = cmd.ExecuteScalar();
                            int maxValue = res.ToString() == "" ? 0 : Convert.ToInt32(cmd.ExecuteScalar());

                            cmd.CommandText = $"SET GENERATOR {item.Gen} TO {maxValue + 1}";
                        }
                    }
                }
                ft.Commit();
            }
        }

        /// <summary>
        /// Пытается получить версию базы данных, либо из предложенного файла, либо из текущего подключения,
        /// если нет поля или не может быть полученно соединение возвращает значение 0, исключения игнорируются
        /// </summary>
        /// <param name="thisDb">Если true - получает версию текцщей базы данных (по умолчанию), если False - версию базы данных загрузки</param>
        /// <returns>Номер версии, если все впорядке, 0 - если не моежт быть полученно соединение, или в базе отсутствует поле с номером версии</returns>
        public int TryGetDbVersion(TargetBase tb = TargetBase.thisDb)
        {
            return tb == TargetBase.thisDb ? Fb.Dictionary.GetVersionDb(Fb.Connect) : Fb.Dictionary.GetVersionDb(_Connect);
        }

        /// <summary>
        /// Возвращается список групп
        /// </summary>
        /// <returns>Список групп таблиц</returns>
        public List<GroupTable> LoadGroup(TargetBase tb = TargetBase.thisDb)
        {
            SQLiteConnection fbConnection = tb == TargetBase.thisDb ? Fb.Connect : _Connect;
            List<GroupTable> result = Fb.Dictionary.LoadGroup(fbConnection);

            return result ?? new List<GroupTable>
                {
                    new GroupTable {Id = 1, Name = "LOCUSES and ALLELES"},
                    new GroupTable { Id = 2, Name = "PROFILES"},
                    new GroupTable { Id = 3, Name = "SYNONYMS"},
                    new GroupTable { Id = 4, Name = "SETTINGS"}
                }
;
        }

        public List<CopyTable> LoadCopyTable(List<GroupTable> groupTables, TargetBase tb = TargetBase.thisDb)
        {
            SQLiteConnection fbConnection = tb == TargetBase.thisDb ? Fb.Connect : _Connect;
            List<CopyTable> result = Fb.Dictionary.LoadCopyTable(groupTables, fbConnection);

            return result ??
                new List<CopyTable> {
                    new CopyTable{ Name = "LOCUS", Gen = "GEN_LOCUS_ID", Ord = 0, Ver = 0},
                    new CopyTable{ Name = "ALLELE", Gen = "GEN_ALLELE_ID", Ord = 1, Ver = 0},
                    new CopyTable{ Name = "PROFILETYPE", Gen = "GEN_PROFILETYPE_ID", Ord = 2, Ver = 0},
                    new CopyTable{ Name = "PROFILE", Ord = 3, Ver = 0},
                    new CopyTable{ Name = "PROFILEALLELE", Ord = 4, Ver = 0},
                    new CopyTable{ Name = "SYNONYM", Gen = "SYNONYM_BI", Ord = 5, Ver = 0},
                };
        }

        #region Dispose

        private bool _Disposed = false;
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_Disposed)
            {
                if (disposing)
                {
                    if (_Connect.State != ConnectionState.Closed)
                        _Connect.Close();
                }
                // освобождаем неуправляемые объекты
                _Disposed = true;
            }
        }
        #endregion
    }

    public enum TargetBase { thisDb, otherDb }
}
