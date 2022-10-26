using LiteGL.CommonSet;
using LiteGL.Core;
using LiteGL.Core.Environment;
using LiteGL.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Security.Cryptography;
using System.Windows;

namespace LiteGL.Data
{
    /// <summary>
    /// Класс представляет собой пару значений имя локуса и имя аллели
    /// </summary>
    public class LocusAllele
    {
        public int LocusId { get; set; }
        public string LocusName { get; set; }
        public int LocusOrd { get; set; }
        public bool IsCalc { get; set; }
        public int AlleleId { get; set; }
        public string AlleleName { get; set; }
        public double Freq { get; set; }
        public double MinFreq { get; set; }
        public bool Unknown { get; set; }
        public string Run { get; set; }
        public string Panel { get; set; }
        public double Mutant { get; set; }
        public int PopId { get; set; }

    }

    /// <summary>
    /// Класс представляет собой пару значений имя локуса и имя аллели для загрузки из файлов
    /// </summary>
    public class LocusAlleleSyn
    {
        public int LocusId { get; set; }
        public string LocusName { get; set; }
        public int LocusOrd { get; set; }
        public bool IsCalc { get; set; }
        public int AlleleId { get; set; }
        public string AlleleName { get; set; }
        public double Freq { get; set; }
        public double MinFreq { get; set; }
        public string Sname { get; set; }
        public string Run { get; set; }
        public string Panel { get; set; }
        public double Mutant { get; set; }
        public int PopId { get; set; }
    }

    public class FbLocus
    {
        /// <summary>
        ///  Загружает локусы-аллели
        /// </summary>
        public IList<LocusAllele> LoadLocusAllele
        {
            get
            {
                List<LocusAllele> result = new List<LocusAllele>();
                using (LglCommand cmd = new LglCommand(Fb.Connect.CreateCommand()))
                {
                    cmd.CommandText = "select * from LOCUS_ALLELE_VIEW";
                    SQLiteDataReader r = cmd.ExecuteReader();
                    while (r.Read())
                        result.Add(new LocusAllele
                        {
                            LocusId = Convert.ToInt32(r[2]),
                            LocusName = r[3].ToString(),
                            LocusOrd = Convert.ToInt32(r[4]),
                            IsCalc = Convert.ToBoolean(r[5]),
                            AlleleId = r[6] == DBNull.Value ? 0 : Convert.ToInt32(r[6]),
                            AlleleName = r[7].ToString(),
                            Freq = r[8] == DBNull.Value ? 0 : Convert.ToDouble(r[8]),
                            MinFreq = Convert.ToDouble(r[9]),
                            Unknown = r[10] == DBNull.Value ? false : Convert.ToBoolean(r[10]),
                            Mutant = r[11] == DBNull.Value ? 1 : Convert.ToDouble(r[11]),
                            PopId = Convert.ToInt32(r[12])
                        }); ;
                }
                return result;
            }
        }

        /// <summary>
        ///  Загружает локусы-аллели с их синонимами для загрузки данных из файла
        /// </summary>
        public IList<LocusAlleleSyn> LoadLocusAlleleSyn
        {
            get
            {
                List<LocusAlleleSyn> result = new List<LocusAlleleSyn>();
                using (LglCommand cmd = new LglCommand(Fb.Connect.CreateCommand()))
                {
                    cmd.CommandText = "select * from LA_SYN";
                    SQLiteDataReader r = cmd.ExecuteReader();
                    while (r.Read())
                        result.Add(new LocusAlleleSyn
                        {
                            LocusId = Convert.ToInt32(r[2]),
                            LocusName = r[3].ToString(),
                            LocusOrd = Convert.ToInt32(r[4]),
                            IsCalc = Convert.ToBoolean(r[5]),
                            AlleleId = r[6] == DBNull.Value ? 0 : Convert.ToInt32(r[6]),
                            AlleleName = r[7].ToString(),
                            Freq = r[8] == DBNull.Value ? 0 : Convert.ToDouble(r[8]),
                            MinFreq = Convert.ToDouble(r[9]),
                            Sname = r[10].ToString(),
                            Mutant = r[12] == DBNull.Value ? 1 : Convert.ToDouble(r[12]),
                            PopId = Convert.ToInt32(r[13]),
                        });
                }
                return result.ToList();
            }
        }

        /// <summary>
        /// Загружает список локусов из базы
        /// </summary>
        public List<Locus> Load(int idx = 0, bool onlyBase = true)
        {
            PEnviron.Relaod();
            IEnumerable<LocusAllele> view = idx == 0 ? LoadLocusAllele : LoadLocusAllele.Where(n => n.LocusId == idx);
            List<Locus> result = new List<Locus>();

            if (onlyBase)
                result = (from l in view
                          group l by new
                          {
                              l.LocusId,
                              l.LocusName,
                              l.IsCalc,
                              l.LocusOrd,
                              l.MinFreq,
                              l.Mutant,
                              l.PopId
                          } into locus
                          select new Locus
                          {
                              Id = locus.Key.LocusId,
                              Name = locus.Key.LocusName,
                              AllowCalc = Convert.ToBoolean(locus.Key.IsCalc),
                              Ord = locus.Key.LocusOrd,
                              MinFreq = locus.Key.MinFreq,
                              //Mutant = locus.Key.Mutant,
                              PopId = locus.Key.PopId,
                              PopLocus = new PopLocus
                              {
                                  PopId = locus.Key.PopId,
                                  LocusId = locus.Key.LocusId,
                                  IsCalc = locus.Key.IsCalc,
                                  MinFreq = locus.Key.MinFreq,
                                  Mutant = locus.Key.Mutant
                              },
                              Allelies = new ObservableCollection<Allele>(locus.Where(n => n.AlleleId > 0)
                                  .Select(n => new Allele
                                  {
                                      Id = n.AlleleId,
                                      Name = n.AlleleName,
                                      Freq = n.Freq,
                                      LocusId = n.LocusId,
                                      Unknown = n.Unknown,
                                      PopAllele = new PopAllele
                                      {
                                          PopId = n.PopId,
                                          AlleleId = n.AlleleId,
                                          Freq = n.Freq,
                                          Unknown = n.Unknown
                                      }
                                  }))
                          }).ToList();
            else
                result = (from l in view
                          group l by new
                          {
                              l.LocusId,
                              l.LocusName,
                              l.IsCalc,
                              l.LocusOrd,
                              l.MinFreq,
                              l.Mutant,
                              l.PopId,
                          } into locus
                          select new Locus
                          {
                              Id = locus.Key.LocusId,
                              Name = locus.Key.LocusName,
                              AllowCalc = Convert.ToBoolean(locus.Key.IsCalc),
                              Ord = locus.Key.LocusOrd,
                              MinFreq = locus.Key.MinFreq,
                              //Mutant = locus.Key.Mutant,
                              PopId = locus.Key.PopId,
                              PopLocus = new PopLocus
                              { 
                                PopId = locus.Key.PopId,
                                LocusId = locus.Key.LocusId,
                                IsCalc = locus.Key.IsCalc,
                                MinFreq = locus.Key.MinFreq,
                                Mutant = locus.Key.Mutant 
                              },
                              Allelies = new ObservableCollection<Allele>(locus.Where(n => n.AlleleId != 0)
                                  .Select(n => new Allele
                                  {
                                      Id = n.AlleleId,
                                      Name = n.AlleleName,
                                      Freq = n.Freq,
                                      LocusId = n.LocusId,
                                      Unknown = n.Unknown,
                                      PopAllele = new PopAllele 
                                      { 
                                          PopId = n.PopId,
                                          AlleleId = n.AlleleId,
                                          Freq = n.Freq,
                                          Unknown = n.Unknown
                                      }
                                  }))
                          }).ToList();

            return result;
        }

        /// <summary>
        /// Локус добавляется в базу данных
        /// </summary>
        /// <param name="locus">Добавляемый локус</param>
        /// <param name="ft">Внешняя транзакция</param>
        /// <returns></returns>
        public int Add(Locus locus)
        {
            if (locus == null)
                return 0;
            using (SQLiteTransaction ft = Fb.Connect.BeginTransaction())
            {
                AddWT(locus, ft, PEnviron.CurrentId);
                Mutations.Load();
                ft.Commit();
            }
            return locus.Id;
        }

        /// <summary>
        /// Локус добавляется во внешней транзакции
        /// </summary>
        /// <param name="locus">Локус, добавляемый к базе</param>
        /// <param name="ft">Внешняя транзакция</param>
        public void AddWT(Locus locus, SQLiteTransaction ft, int popId)
        {
            string sql = @"INSERT INTO LOCUS(name) values (@name); select id, ord from locus where id = last_insert_rowid(); ";
            using (SQLiteCommand cmd = new SQLiteCommand(sql, Fb.Connect, ft))
            {
                cmd.Parameters.Add("@name", DbType.String).Value = locus.Name;

                try
                {
                    using (SQLiteDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            locus.Id = Convert.ToInt32(r[0]);
                            locus.Ord = Convert.ToInt32(r[1]);
                        }
                    }
                }
                catch (Exception ex)
                {
                    if (!ex.Message.Contains("UNIQUE"))
                    {
                        LIteGL.Core.Common.UserMessage.SendAsync(ex.Message, MessageBoxImage.Error, ex.StackTrace, true);
                        throw;
                    }
                    else
                    {
                        cmd.CommandText = "select id, ord from locus where name = @name; ";
                        using (SQLiteDataReader r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                locus.Id = Convert.ToInt32(r[0]);
                                locus.Ord = Convert.ToInt32(r[1]);
                            }
                        }
                    }
                }

                AddPopLocus(locus, cmd, popId);
            }
        }

        public void AddPopLocus(Locus locus, SQLiteCommand cmd, int popId)
        {
            cmd.Parameters.Clear();
            cmd.CommandText = "INSERT INTO pop_locus (pop_id, locus_id, min_freq, is_calc, mutant)  VALUES (:pop_id, :locus_id, :min_freq, :is_calc, :mutant); ";
            cmd.Parameters.Add(":pop_id", DbType.Int32).Value = popId;
            cmd.Parameters.Add(":locus_id", DbType.Int32).Value = locus.Id;
            cmd.Parameters.Add(":min_freq", DbType.Double).Value = locus.PopLocus.MinFreq;
            cmd.Parameters.Add(":is_calc", DbType.Boolean).Value = locus.PopLocus.IsCalc;
            cmd.Parameters.Add(":mutant", DbType.Double).Value = locus.PopLocus.Mutant;

            cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// Редактируется локус
        /// </summary>
        /// <param name="locus">Локус для редактирования</param>
        /// <param name="ft">Внешняя транзакция</param>
        public void Edit(Locus locus)
        {
            using (SQLiteTransaction ft = Fb.Connect.BeginTransaction())
            {
                string sql = "update locus set name = @name where id = @id; ";
                using (LglCommand cmd = new LglCommand(sql, Fb.Connect, ft))
                {
                    cmd.Parameters.Add("@id", DbType.UInt32).Value = locus.Id;
                    cmd.Parameters.Add("@name", DbType.String).Value = locus.Name;
                    cmd.ExecuteNonQuery();

                    cmd.Parameters.Clear();
                    cmd.CommandText = "update pop_locus set is_calc = :is_calc, min_freq = :min_freq, mutant = :mutant where pop_id = :pop_id and locus_id = :locus_id; ";
                    cmd.Parameters.Add(":is_calc", DbType.Int32).Value = Convert.ToInt32(locus.PopLocus.IsCalc);
                    cmd.Parameters.Add(":min_freq", DbType.Double).Value = locus.PopLocus.MinFreq;
                    cmd.Parameters.Add(":mutant", DbType.Double).Value = locus.PopLocus.Mutant;
                    cmd.Parameters.Add(":pop_id", DbType.Int32).Value = PEnviron.CurrentId;
                    cmd.Parameters.Add(":locus_id", DbType.Int32).Value = locus.Id;
                    cmd.ExecuteNonQuery();
                }
                ft.Commit();
            }
        }

        /// <summary>
        /// Удаление локуса
        /// </summary>
        /// <param name="locus">Удаляемый локус</param>
        /// <param name="ft">Вншеняя транзакция</param>
        public void Delete(IList<Locus> locus)
        {
            using (SQLiteTransaction ft = Fb.Connect.BeginTransaction())
            {
                using (LglCommand cmd = new LglCommand("delete from pop_locus where locus_id = :id and pop_id = :pop_id; ", Fb.Connect, ft))
                {
                    cmd.Parameters.Add(":id", DbType.Int32);
                    cmd.Parameters.Add(":pop_id", DbType.Int32).Value = PEnviron.CurrentId;
                    foreach (var item in locus)
                    {
                        cmd.Parameters[0].Value = item.Id;
                        cmd.ExecuteNonQuery();
                    }
                }
                ft.Commit();
            }
        }

        public void UpdateMutation(int locusId, double mut)
        {
            using (LglCommand cmd = new LglCommand(Fb.Connect.CreateCommand()))
            {
                cmd.CommandText = "update pop_locus set mutant = @mutant where locus_id = :id and pop_id = :pop_id; ";
                cmd.Parameters.Add(":id", DbType.UInt32).Value = locusId;
                cmd.Parameters.Add(":pop_id", DbType.UInt32).Value = PEnviron.CurrentId;
                cmd.Parameters.Add("@mutant", DbType.Double).Value = mut;
                int i = cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Изменение порядка сортировки локусов
        /// </summary>
        /// <param name="locusFrom"></param>
        /// <param name="locusTo"></param>
        public void Move(Locus locusFrom, Locus locusTo)
        {
            using (LglCommand cmd = new LglCommand(Fb.Connect.CreateCommand()))
            {
                cmd.CommandText = "update locus set ord = @ord where id = @id_from; " +
                    "select (select ord from locus where id = @id_from), (select ord from locus where id = @id_to);";
                cmd.Parameters.Add("@ord", DbType.Int32).Value = locusTo.Ord;
                cmd.Parameters.Add("@id_from", DbType.Int32).Value = locusFrom.Id;
                cmd.Parameters.Add("@id_to", DbType.Int32).Value = locusTo.Id;

                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Добавляется новая аллель
        /// </summary>
        /// <param name="allele">Аллелеь</param>
        /// <param name="ft">Внешняя транзакция</param>
        public void AddAllele(Allele allele)
        {
            using (SQLiteTransaction ft = Fb.Connect.BeginTransaction())
            {
                AddAlleleWT(allele, ft, PEnviron.CurrentId);
                ft.Commit();
            }
        }

        /// <summary>
        /// В базу данных добавляется аллель, во внешней транзакции
        /// </summary>
        /// <param name="allele">Аллель, добавяемая в базу данных</param>
        /// <param name="ft">Внешняя транзакция</param>
        public void AddAlleleWT(Allele allele, SQLiteTransaction ft, int popId)
        {
            string sql = "insert into allele (name, locus_id) values (:name, :locus_id); select last_insert_rowid(); ";
            using (SQLiteCommand cmd = new SQLiteCommand(sql, Fb.Connect, ft))
            {
                try
                {
                    cmd.Parameters.Add(":name", DbType.String).Value = allele.Name;
                    cmd.Parameters.Add(":locus_id", DbType.Int32).Value = allele.LocusId;
                    allele.Id = Convert.ToInt32(cmd.ExecuteScalar());
                }
                catch (Exception ex)
                {
                    if (!ex.Message.Contains("UNIQUE"))
                    {
                        LIteGL.Core.Common.UserMessage.SendAsync(ex.Message, MessageBoxImage.Error, ex.StackTrace, true);
                        throw;
                    }
                    else
                    {
                        cmd.CommandText = "select id from allele where name = :name and locus_id = :locus_id; ";
                        allele.Id = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }

                AddPopAllele(allele, cmd, popId);
            }
        }

        public void AddPopAllele(Allele allele, SQLiteCommand cmd, int popId)
        {
            cmd.Parameters.Clear();
            cmd.CommandText = "INSERT INTO pop_allele (pop_id, allele_id, freq, unknown) values (:pop_id, :allele_id, :freq, :unknown)";
            cmd.Parameters.Add(":pop_id", DbType.Int32).Value = popId;
            cmd.Parameters.Add(":allele_id", DbType.Int32).Value = allele.Id;
            cmd.Parameters.Add(":freq", DbType.Double).Value = allele.PopAllele.Freq;
            cmd.Parameters.Add(":unknown", DbType.Int32).Value = allele.PopAllele.Unknown;
            cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// Редактирование аллели
        /// </summary>
        /// <param name="allele">Редактируемая аллель</param>
        /// <param name="ft">Внешняя транзакция</param>
        public void EditAllele(Allele allele)
        {
            using (SQLiteTransaction ft = Fb.Connect.BeginTransaction())
            {
                string sql = "update allele set name = @name where id = @id; ";
                using (LglCommand cmd = new LglCommand(sql, Fb.Connect, ft))
                {
                    cmd.Parameters.Add("@id", DbType.Int32).Value = allele.Id;
                    cmd.Parameters.Add("@name", DbType.String).Value = allele.Name;
                    cmd.ExecuteNonQuery();

                    cmd.Parameters.Clear();
                    cmd.CommandText = "update pop_allele set freq = :freq, unknown = :unknown where pop_id = :pop_id and allele_id = :allele_id; ";
                    cmd.Parameters.Add(":freq", DbType.Double).Value = allele.PopAllele.Freq;
                    cmd.Parameters.Add(":unknown", DbType.Boolean).Value = allele.PopAllele.Unknown;
                    cmd.Parameters.Add(":allele_id", DbType.Int32).Value = allele.Id;
                    cmd.Parameters.Add(":pop_id", DbType.Int32).Value = PEnviron.CurrentId;
                    cmd.ExecuteNonQuery();
                }
                ft.Commit();
            }
        }

        /// <summary>
        /// Удаление аллели
        /// </summary>
        /// <param name="allele">Редактируемая аллель</param>
        /// <param name="ft">Внешняя транзакция</param>
        public void DeleteAllele(IList<Allele> alleles)
        {
            using (SQLiteTransaction ft = Fb.Connect.BeginTransaction())
            {
                using (LglCommand cmd = new LglCommand("delete from pop_allele where allele_id = :id and pop_id = :pop_id; ", Fb.Connect, ft))
                {
                    cmd.Parameters.Add(":id", DbType.Int32);
                    cmd.Parameters.Add(":pop_id", DbType.Int32).Value = PEnviron.CurrentId;
                    foreach (var item in alleles)
                    {
                        cmd.Parameters[0].Value = item.Id;
                        cmd.ExecuteNonQuery();
                    }
                }
                ft.Commit();
            }
        }

        /// <summary>
        /// Загружает список аллелей локуса
        /// </summary>
        public List<Allele> LoadAllele(int locusId, bool onlyBased = true)
        {
            List<Model.Allele> result = new List<Model.Allele>();
            using (LglCommand fmd = new LglCommand(Fb.Connect.CreateCommand()))
            {
                if (!onlyBased)
                    fmd.CommandText = $"SELECT LV.ALLELE_ID, LV.ALLELE_NAME, LV.FREQ, LV.ID FROM LOCUS_ALLELE_VIEW LV WHERE ID = :locus_id and pop_id = :pop_id";
                else
                    fmd.CommandText = $"SELECT LV.ALLELE_ID, LV.ALLELE_NAME, LV.FREQ, LV.ID FROM LOCUS_ALLELE_VIEW LV WHERE ID = :locus_id and pop_id = :pop_id AND LV.ALLELE_ID > 0";

                fmd.CommandType = CommandType.Text;
                fmd.Parameters.AddWithValue(":locus_id", locusId);
                fmd.Parameters.AddWithValue(":pop_id", PEnviron.CurrentId);

                SQLiteDataReader r = fmd.ExecuteReader();
                while (r.Read())
                {
                    Model.Allele allele = new Model.Allele
                    {
                        Id = Convert.ToInt32(r[0]),
                        Name = r[1].ToString(),
                        Freq = Convert.ToDouble(r[2]),
                        LocusId = Convert.ToInt32(r[3])
                    };
                    result.Add(allele);
                }
            }
            return result;
        }

        public List<Synonym> LoadSynonym(int id = 0)
        {
            List<Synonym> result = new List<Synonym>();
            using (LglCommand cmd = new LglCommand(Fb.Connect.CreateCommand()))
            {
                cmd.CommandText = id == 0 ?
                    "select s.id, l.name locus_name, l.id locus_id, s.name, l.ord  from synonym s left join locus l on l.id = s.locus_id; " :
                    $"select s.id, l.name locus_name, l.id locus_id, s.name, l.ord from synonym s left join locus l on l.id = s.locus_id where s.id = {id}; ";

                SQLiteDataReader r = cmd.ExecuteReader();
                while (r.Read())
                    result.Add(new Synonym
                    {
                        Id = Convert.ToInt32(r[2]),
                        LocusName = r[3].ToString(),
                        LocusId = Convert.ToInt32(r[4]),
                        Name = r[5].ToString(),
                        Ord = Convert.ToInt32(r[6]),
                    });
            }
            return result;
        }

        /// <summary>
        /// Для локуса создается новый синоним
        /// </summary>
        /// <param name="locus">Локус, для которого создается синоним</param>
        /// <param name="name">Наименование синонима</param>
        /// <returns>Уникальный идентификатор синонима</returns>
        public Synonym AddSyn(Locus locus, string name)
        {
            using (LglCommand cmd = new LglCommand(Fb.Connect.CreateCommand()))
            {
                cmd.CommandText = "insert into synonym (name, locus_id) values (@name, @locus_id); select last_insert_rowid();";
                cmd.Parameters.Add("@name", DbType.String).Value = name;
                cmd.Parameters.Add("@locus_id", DbType.Int32).Value = locus.Id;

                int id = Convert.ToInt32(cmd.ExecuteScalar());

                return new Synonym
                {
                    Id = id,
                    LocusName = locus.Name,
                    LocusId = locus.Id,
                    Name = name,
                    Ord = locus.Ord
                };
            }
        }

        /// <summary>
        /// Редактирование синонима
        /// </summary>
        /// <param name="synonym">Синоним содержащий уже отредактированные данные</param>
        public void EditSyn(Synonym synonym)
        {
            using (LglCommand cmd = new LglCommand(Fb.Connect.CreateCommand()))
            {
                cmd.CommandText = "update synonym set name = @name, locus_id = @locus_id where id = @id";
                cmd.Parameters.Add("@id", DbType.Int32).Value = synonym.Id;
                cmd.Parameters.Add("@name", DbType.String).Value = synonym.Name;
                cmd.Parameters.Add("locus_id", DbType.Int32).Value = synonym.LocusId;
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Удаление синонима
        /// </summary>
        /// <param name="synonym">Синоним предназначенный для удаления</param>
        public void DeleteSyn(IList<Synonym> synonyms)
        {
            using (SQLiteTransaction ft = Fb.Connect.BeginTransaction())
            {
                using (LglCommand cmd = new LglCommand("delete from synonym where id = @id", Fb.Connect, ft))
                {
                    cmd.Parameters.Add("@id", DbType.Int32);
                    foreach (var item in synonyms)
                    {
                        cmd.Parameters[0].Value = item.Id;
                        cmd.ExecuteNonQuery();
                    }
                }
                ft.Commit();
            }
        }

        #region Constructors

        private static readonly object obj = new Object();
        private static FbLocus _FbLocus;
        public static FbLocus Item
        {
            get
            {
                lock (obj)
                {
                    if (_FbLocus == null)
                    {
                        _FbLocus = new FbLocus();
                    }

                }
                return _FbLocus;
            }
        }

        #endregion

    }
}
