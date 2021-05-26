using LiteGL.CommonSet;
using LiteGL.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.SQLite;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace LiteGL.Data
{
    public class ProfileView
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int TypeId { get; set; }
        public int AlleleId { get; set; }
        public string AlleleName { get; set; }
        public double Freq { get; set; }
        public int Unknown { get; set; }
        public int LocusId { get; set; }
        public string LocusName { get; set; }
        public int Ord { get; set; }
        public bool AllowCalc { get; set; }
    }

    public class FbProfile
    {
        /// <summary>
        /// Загружает список ProfileView из базы
        /// </summary>
        /// <param name="idx">Идентификатор профиля </param>
        /// <returns></returns>
        public IList<ProfileView> LoadView
        {
            get
            {
                List<ProfileView> result = new List<ProfileView>();
                using (LglCommand cmd = new LglCommand(Fb.Connect.CreateCommand()))
                {
                    cmd.CommandText = "SELECT * FROM PROFILE_VIEW";
                    cmd.CommandType = CommandType.Text;
                    SQLiteDataReader r = cmd.ExecuteReader();
                    while (r.Read())
                        result.Add(new ProfileView
                        {
                            Id = r[0].ToString(),
                            Name = r[1].ToString(),
                            TypeId = Convert.ToInt32(r[2]),
                            AlleleId = Convert.ToInt32(r[3]),
                            AlleleName = r[4].ToString(),
                            Freq = Convert.ToDouble(r[5]),
                            LocusId = Convert.ToInt32(r[6]),
                            LocusName = r[7].ToString(),
                            Ord = Convert.ToInt32(r[8]),
                            AllowCalc = Convert.ToBoolean(r[9]),
                            Unknown = Convert.ToInt32(r[10])
                        });
                }
                return result;
            }
        }

        /// <summary>
        /// Загружает список профилей
        /// </summary>
        /// <param name="idx"></param>
        /// <returns></returns>
        public List<Profile> Load(string idx = "")
        {
            var view = String.IsNullOrEmpty(idx) ? LoadView : LoadView.Where(n => n.Id == idx);

            return (from v in view
                    group v by new
                    {
                        v.Id,
                        v.Name,
                        v.TypeId
                    } into p
                    select new Profile
                    {
                        Id = p.Key.Id,
                        Name = p.Key.Name,
                        TypeId = p.Key.TypeId,
                        Locuses = new ObservableCollection<Locus>(
                            from l in p
                            where l.LocusId != 0
                            group l by l.LocusId into lq
                            select new Locus
                            {
                                Id = lq.Key,
                                Name = lq.Select(n => n.LocusName).FirstOrDefault(),
                                AllowCalc = lq.Select(n => n.AllowCalc).FirstOrDefault(),
                                Ord = lq.Select(n => n.Ord).FirstOrDefault(),
                                Allelies = new ObservableCollection<Allele>(
                                    lq.Select(n => new Allele
                                    {
                                        Id = n.AlleleId,
                                        Name = n.AlleleName,
                                        Freq = n.Freq,
                                        LocusId = n.LocusId,
                                        Unknown = n.Unknown
                                    }))
                            })
                    }).ToList();
        }

        /// <summary>
        /// Добавляет профиль в базу данных
        /// </summary>
        /// <param name="locus">Идентификатор добавленного в базу локуса</param>
        /// <returns></returns>
        public void Add(Profile profile)
        {
            using (SQLiteTransaction ft = Fb.Connect.BeginTransaction())
            {
                using (LglCommand cmd = new LglCommand(Fb.Connect.CreateCommand()))
                {
                    cmd.CommandText = "insert into profile (id, name, TypeId) values (@id, @name, @type_id); select last_insert_rowid();";
                    cmd.Parameters.Add("@id", DbType.String).Value = profile.Id;
                    cmd.Parameters.Add("@name", DbType.String).Value = profile.Name;
                    cmd.Parameters.Add("@type_id", DbType.Int32).Value = profile.TypeId;

                    cmd.ExecuteNonQuery();

                    IEnumerable<Allele> allelies = profile.Locuses.SelectMany(n => n.Allelies).Where(n => n.Id == 0);
                    foreach (var item in allelies)
                        Fb.Locus.AddAllele(item);

                    // Добавляем локусы и аллелли
                    foreach (Locus item in profile.Locuses)
                        AddLocus(profile, item, ft);

                    ft.Commit();
                }
            }
        }

        /// <summary>
        /// Редактирует существующий профиль
        /// </summary>
        /// <param name="profile">Редактируемый профиль</param>
        public void Edit(Profile profile)
        {
            using (SQLiteTransaction ft = Fb.Connect.BeginTransaction())
            {
                using (LglCommand command = new LglCommand("update profile set name = @name, TypeId = @type_id where id = @id", Fb.Connect, ft))
                {
                    command.Parameters.AddWithValue("@id", profile.Id);
                    command.Parameters.AddWithValue("@name", profile.Name);
                    command.Parameters.AddWithValue("@type_id", profile.TypeId);
                    command.ExecuteNonQuery();

                    // Удаляем локусы и аллелли
                    DeleteProfileAllele(profile, ft);

                    // Добавляем локусы и аллелли
                    foreach (Locus item in profile.Locuses)
                        AddLocus(profile, item, ft);

                    ft.Commit();
                }
            }
        }

        /// <summary>
        /// Из базы данных удаляется профиль 
        /// </summary>
        /// <param name="profile">Удаляемый профиль</param>
        public void Delete(IList<Profile> profile)
        {
            using (SQLiteTransaction ft = Fb.Connect.BeginTransaction())
            {
                using (LglCommand command = new LglCommand("delete from profile where id = @id;", Fb.Connect, ft))
                {
                    command.Parameters.Add("@id", DbType.String);
                    foreach (var item in profile)
                    {
                        command.Parameters[0].Value = item.Id;
                        command.ExecuteNonQuery();
                    }
                }
                ft.Commit();
            }
        }

        /// <summary>
        /// В существующий профиль добавляется локус
        /// </summary>
        /// <param name="profile">Профиль</param>
        /// <param name="locus">Локус</param>
        public void AddLocus(Profile profile, Locus locus, SQLiteTransaction ft = null)
        {
            foreach (Allele item in locus.Allelies)
                AddAllele(profile, item, ft);
        }

        /// <summary>
        /// Из профиля удаляется локус
        /// </summary>
        /// <param name="profile">Профиль</param>
        /// <param name="locus">Локус</param>
        public void DeleteLocus(Profile profile, Locus locus)
        {
            using (LglCommand command = new LglCommand(Fb.Connect.CreateCommand()))
            {
                command.CommandText =
                    " delete from profileallele where profile_id = @profile_id" +
                    " and allele_id in (select id from allele where locus_id = @locus_id);";
                command.Parameters.Add("@profile_id", DbType.String).Value = profile.Id;
                command.Parameters.Add("@locus_id", DbType.Int32).Value = locus.Id;
                command.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// К профилю добавляется аллель
        /// </summary>
        /// <param name="profile">Профиль, к которому добавляется аллель</param>
        /// <param name="allele">Аллель, добавляемая к локусу</param>
        public void AddAllele(Profile profile, Allele allele, SQLiteTransaction ft = null)
        {
            using (LglCommand cmd = new LglCommand(Fb.Connect.CreateCommand()))
            {
                cmd.CommandText = "insert into profileallele (profile_id, allele_id) values (@profile_id, @allele_id);";
                cmd.Transaction = ft;
                cmd.Parameters.Add("@profile_id", DbType.String).Value = profile.Id;
                cmd.Parameters.Add("@allele_id", DbType.Int32).Value = allele.Id;
#if DEBUG
                Debug.WriteLine(allele.Id);
#endif
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Из профиля удаляется аллель
        /// </summary>
        /// <param name="profile">Профиль</param>
        /// <param name="allele">Аллель</param>
        public void DeleteAllele(Profile profile, Allele allele)
        {
            using (LglCommand command = new LglCommand(Fb.Connect.CreateCommand()))
            {
                command.CommandText = "delete from profileallele where profile_id = @profile_id and allele_id = @allele_id";
                command.Parameters.AddWithValue("@profile_id", profile.Id);
                command.Parameters.AddWithValue("@allele_id", allele.Id);
                command.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Удаляются все аллели профиля
        /// </summary>
        /// <param name="profile">Профиль из которого удаляются все аллели</param>
        public void DeleteProfileAllele(Profile profile, SQLiteTransaction ft = null)
        {
            using (LglCommand command = new LglCommand(Fb.Connect.CreateCommand()))
            {
                command.CommandText = "delete from profileallele where profile_id = @id";
                command.Transaction = ft;
                command.Parameters.AddWithValue("@id", profile.Id);
                command.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Загружается типы профилей
        /// </summary>
        public List<ProfileType> LoadProfilesType()
        {
            List<ProfileType> result = new List<ProfileType>();

            using (LglCommand fmd = new LglCommand(Fb.Connect.CreateCommand()))
            {
                fmd.CommandText = "SELECT ID, NAME, CONST_ID FROM PROFILETYPE";
                fmd.CommandType = CommandType.Text;

                SQLiteDataReader r = fmd.ExecuteReader();
                while (r.Read())
                {
                    result.Add(new ProfileType(
                        Convert.ToInt32(r[0]),
                        r[1].ToString(),
                        r[2].ToString()
                        ));
                }
            }
            return result;
        }

        /// <summary>
        /// Загрузка профиля из файла
        /// </summary>
        /// <param name="fileName">Имя файла, содержащего профиль</param>
        /// <returns>Коллекция профилей, загруженных из файла. Для профилей, в которых есть локусы не известные базе, их иденификатор = 0, 
        /// так же и у аллелей</returns>
        public ObservableCollection<Profile> LoadFromFile(string fileName, bool byName = false)
        {
            ObservableCollection<Profile> profilies = new ObservableCollection<Profile>();
            IEnumerable<LocusAlleleSyn> la = Fb.Locus.LoadLocusAlleleSyn;

            try
            {
                List<string> collection = File.ReadAllLines(fileName, Encoding.Default).ToList();

                // Загружаем данные о правиле разбора файла
                FileStruct fileStruct = Fb.Dictionary.ByFileExt(fileName);
                int startInx = fileStruct.LineStart;
                char separator = fileStruct.Separator;
                int[] positions = GetPositions(collection, fileStruct, byName);

                string curProfileName = "";
                Profile profile = new Profile();

                for (int i = startInx; i <= collection.Count - 1; i++)
                {
                    // Делим полученную строку на столбцы
                    string[] sa = collection[i].Split(separator);

                    // Первый из значимых символов представляет название профиля, второй локус, далее аллели
                    string name = sa[positions[0]];
                    if (curProfileName != name)
                    {
                        profile = new Profile
                        {
                            Name = sa[positions[0]],
                        };
                        curProfileName = profile.Name;
                        profilies.Add(profile);
                    }

                    // Добавляем локус
                    Locus locus = new Locus
                    {
                        Name = sa[positions[1]],
                        Ord = Common.Settings.UNLIM_POSITION
                    };
                    IEnumerable<LocusAlleleSyn> locusAllele = la.Where(n => n.Sname == locus.Name);
                    if (locusAllele.Count() > 0)
                    {
                        LocusAlleleSyn ll = locusAllele.FirstOrDefault();
                        locus.Id = ll.LocusId;
                        locus.Ord = ll.LocusOrd;
                        locus.Name = ll.LocusName;
                        locus.AllowCalc = ll.IsCalc;
                        locus.MinFreq = ll.MinFreq;
                    }

                    // Добавляем аллели
                    for (int j = 2; j <= positions.Count() - 1; j++)
                    {
                        string nameAllele = sa[positions[j]];
                        if (nameAllele != "")
                        {
                            Allele allele = locusAllele.Where(n => n.AlleleName == nameAllele).Select(n => new Allele()
                            {
                                Id = n.AlleleId,
                                Name = n.AlleleName,
                                Freq = n.Freq,
                                LocusId = n.LocusId,
                                Unknown = 0
                            }).FirstOrDefault();

                            // Если в локусе есть аллели не представленные в базе данных, то вычисления проводятся на основании минимальной
                            // частоты min_freq, заданной для локуса
                            if (allele != null)
                                locus.Allelies.Add(allele);
                            else
                                locus.Allelies.Add(new Allele() { Name = sa[positions[j]], Freq = locus.MinFreq, LocusId = locus.Id, Unknown = 1 });
                        }
                    }
                    profile.Locuses.Add(locus);
                }

                return new ObservableCollection<Profile>(profilies.OrderBy(n => n.Name));
            }
            catch (Exception e)
            {
                throw new LoadProfileException(e);
            }
        }

        /// <summary>
        /// Профили экспертов добавляются в базу данных
        /// </summary>
        /// <param name="profiles"></param>
        public void Import(IEnumerable<Profile> profiles)
        {
            using (SQLiteTransaction ft = Fb.Connect.BeginTransaction())
            {
                using (LglCommand cmd = new LglCommand(Fb.Connect.CreateCommand()))
                {
                    foreach (var item in profiles)
                    {
                        cmd.CommandText = "insert into profile (id, name, TypeId) values (@id, @name, @type_id); select last_insert_rowid();";
                        cmd.Parameters.Add("@id", DbType.String).Value = item.Id;
                        cmd.Parameters.Add("@name", DbType.String).Value = item.Name;
                        cmd.Parameters.Add("@type_id", DbType.Int32).Value = item.TypeId;

#if DEBUG
                        Debug.WriteLine($"profile_id = {item.Id}");
                        Debug.WriteLine($"name = {item.Name}");
                        Debug.WriteLine($"type_id = {item.TypeId}");
#endif

                        cmd.ExecuteNonQuery();

                        // Добавляем локусы и аллелли
                        foreach (Locus item1 in item.Locuses)
                            AddLocus(item, item1, ft);
                    }
                    ft.Commit();
                }
            }
        }

        private static int[] GetPositions(List<string> collection, FileStruct fileStruct, bool byName = false)
        {
            if (byName)
            {
                List<int> ls = new List<int>();
                string[] arr = collection[0].Split(fileStruct.Separator);
                for (int i = 0; i < arr.Length - 1; i++)
                {
                    switch (arr[i].Trim().ToUpper())
                    {
                        case "SAMPLE NAME":
                            ls.Insert(0, i);
                            break;
                        case "MARKER":
                            ls.Insert(1, i);
                            break;
                        default:
                            if (arr[i].Trim().ToUpper().Contains("ALLELE"))
                                ls.Add(i);
                            break;
                    }
                }
                return ls.ToArray();
            }
            else
                return fileStruct.ListPosition.Split(',').Select(n => Convert.ToInt32(n, CultureInfo.InvariantCulture)).ToArray();
        }

        #region Constructors

        private static readonly object obj = new Object();
        private static FbProfile _DbProfile;
        public static FbProfile Item
        {
            get
            {
                lock (obj)
                {
                    if (_DbProfile == null)
                        _DbProfile = new FbProfile();
                }
                return _DbProfile;
            }
        }

        #endregion

    }
}