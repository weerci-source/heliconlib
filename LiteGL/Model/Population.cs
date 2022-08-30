using LIteGL.Core.Observer;
using LiteGL.CommonSet;
using LiteGL.Converters;
using LiteGL.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiteGL.Model
{
    public class Population : BaseNotify, IClone
    {
        #region Clone

        public static Population Clone(object cloneObj)
        {
            if (cloneObj == null)
                return null;

            if (cloneObj is Population p)
            {
                return new Population
                {
                    Id = p.Id,
                    Name = p.Name,
                };
            }
            throw new Exception("Clone error. Type is not Population.");
        }

        public string Hash => $"{Name}";

        public object Clone()
        {
            return Clone(this);
        }

        public void CopyTo(object obj)
        {
            if (obj is Population p)
            {
                p.Id = Id;
                p.Name = Name;
            }
        }


        #endregion

        #region Properties

        /// <summary>
        /// ID of the population in the database
        /// </summary>
        public int Id { get; set; }

        private string _Name;
        public string Name { get => _Name; set { _Name = value; OnPropertyChanged("Name"); } }

        #endregion

        #region Database

        /// <summary>
        /// The method gets a list of populations from the database
        /// </summary>
        /// <param name="id">If = 0, then gets all populations, else - only by Id</param>
        /// <returns>Observable collection of populations</returns>
        public static ObservableCollection<Population> Load(int id = 0)
        {
            List<Population> result = new List<Population>();

            using (SQLiteCommand cmd = Fb.Connect.CreateCommand())
            {
                if (id == 0)
                    cmd.CommandText = "select * from population";
                else
                {
                    cmd.Parameters.Add("@id", DbType.Int32).Value = id;
                    cmd.CommandText = "select * from population where id = @id";
                }

                SQLiteDataReader r = cmd.ExecuteReader();
                while (r.Read())
                    result.Add(new Population
                    {
                        Id = Convert.ToInt32(r[0]),
                        Name = r[1].ToString(),
                    });
            }
            return result.PopulationOrder();
        }

        /// <summary>
        /// The method adds a new population to the database
        /// </summary>
        /// <param name="population">The population being added</param>
        /// <returns>Id added population</returns>
        public static int InsertDb(Population population, int baseId = 0)
        {
            if (population == null)
                return 0;

            using (SQLiteCommand cmd = Fb.Connect.CreateCommand())
            {
                cmd.CommandText = @"INSERT INTO population(name) values (@name); select id from population where id = last_insert_rowid();";
                cmd.Parameters.Add("@name", DbType.String).Value = population.Name;

                SQLiteDataReader r = cmd.ExecuteReader();
                while (r.Read())
                    population.Id = Convert.ToInt32(r[0]);

                if (baseId > 0)
                    LoadBasedPopulation(population.Id, baseId);
                
            }
            LIteGL.Core.Common.SysMessage.Start(new SysMessageInfo { MessageType = MessageType.AddPopulation, obj = population });
            return population.Id;
        }

        /// <summary>
        /// Для текущей популяции создает локусы и аллели на основе другой популяции
        /// </summary>
        /// <param name="baseId">Идентификатор популяции на основе которой будут создаваться локусы и аллели</param>
        public static void LoadBasedPopulation(int pop_id, int baseId)
        {
            using (SQLiteTransaction ft = Fb.Connect.BeginTransaction())
            {
                using (SQLiteCommand cmd = Fb.Connect.CreateCommand())
                {
                    cmd.CommandText = $"insert into locus (name, is_calc, min_freq, mutant, pop_id) select name, is_calc, min_freq, mutant, {pop_id} from locus where pop_id = :pop_id";
                    cmd.Parameters.Add(":pop_id", DbType.Int32).Value = baseId;
                    cmd.ExecuteNonQuery();

                    cmd.CommandText =
                        "insert into allele (name, freq, locus_id, unknown) " +
                        "select a.name, a.freq, ll.id, a.unknown from allele a " +
                        "left join locus l on a.locus_id = l.id " +
                        $"left join locus ll on l.name = ll.name and ll.pop_id = {pop_id} where l.pop_id = :pop_id";
                    cmd.ExecuteNonQuery();
                }
                ft.Commit();
            }
        }

        /// <summary>
        /// The method edits an existing locus in the database
        /// </summary>
        /// <param name="locus">The locus being edited</param>
        /// <returns>The number of rows updated</returns>
        public static int UpdateDb(Population population)
        {
            if (population == null)
                return 0;

            int result = 0;
            using (SQLiteCommand cmd = Fb.Connect.CreateCommand())
            {
                cmd.CommandText = "update population set name = @name where id = @id";
                cmd.Parameters.Add("@id", DbType.UInt32).Value = population.Id;
                cmd.Parameters.Add("@name", DbType.String).Value = population.Name;
                result = cmd.ExecuteNonQuery();
            }
            LIteGL.Core.Common.SysMessage.Start(new SysMessageInfo { MessageType = MessageType.EditPopulation, obj = population });
            return result;
        }

        /// <summary>
        /// Removes a set of locuses from the database
        /// </summary>
        /// <param name="locuses">Set of locuses</param>
        /// <returns>The number of deleted rows</returns>
        public static int DeleteDb(IList<Population> populations)
        {
            if (populations == null || populations.Count == 0)
                return 0;

            int result = 0;
            using (SQLiteTransaction ft = Fb.Connect.BeginTransaction())
            {
                using (SQLiteCommand cmd = new SQLiteCommand("delete from population where id = @id", Fb.Connect, ft))
                {
                    cmd.Parameters.Add("@id", DbType.Int32);
                    foreach (var item in populations)
                    {
                        cmd.Parameters[0].Value = item.Id;
                        result += cmd.ExecuteNonQuery();
                    }
                }
                ft.Commit();
            }
            LIteGL.Core.Common.SysMessage.Start(new SysMessageInfo { MessageType = MessageType.DeletePopulation, obj = populations });
            return result;

        }

        #endregion

        public static int Ordering(Population a, Population b)
        {
            return a.Name.CompareTo(b.Name);
        }
    }

    /// <summary>
    /// Compares locuses by name
    /// </summary>
    public class PopulationNameComparer : IEqualityComparer<Population>
    {
        public bool Equals(Population x, Population y)
        {
            if (Object.ReferenceEquals(x, y)) return true;
            if (Object.ReferenceEquals(x, null) || Object.ReferenceEquals(y, null))
                return false;
            return x.Name == y.Name;
        }
        public int GetHashCode(Population population)
        {
            if (Object.ReferenceEquals(population, null)) return 0;
            int hashLocusName = population.Name == null ? 0 : population.Name.GetHashCode();

            return hashLocusName;
        }
    }

    /// <summary>
    /// Comparer for population for Linq extention
    /// </summary>
    public class SortPopulationLinq : IComparer<Population>
    {
        public int Compare(Population x, Population y)
        {
            return Population.Ordering(x, y);
        }
    }

    /// <summary>
    /// Comparer for ordering locuses in ListCollectionView
    /// </summary>
    public class SortPopulationView : IComparer
    {
        public int Compare(object x, object y)
        {
            return Population.Ordering((Population)x, (Population)y);
        }
    }

}
