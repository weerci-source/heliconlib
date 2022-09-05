using LiteGL.CommonSet;
using LiteGL.Data;
using LiteGL.Model;
using LIteGL.Core.Observer;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace LiteGL.Core.Environment
{
    public static class PEnviron
    {
        public static int CurrentId { get; set; }

        /// <summary>
        /// Загружает данные окружения
        /// </summary>
        public static void Load()
        {
            CurrentId = Common.Settings.PopulationId;
            Relaod();
        }

        public static void Relaod()
        {
            _Locuses.Clear();
            _Allelies.Clear();
            using (SQLiteTransaction ft = Fb.Connect.BeginTransaction())
            {
                using (LglCommand cmd = new LglCommand("SELECT pop_id, locus_id, min_freq, is_calc FROM pop_locus; ", Fb.Connect, ft))
                {
                    SQLiteDataReader r = cmd.ExecuteReader();
                    while (r.Read())
                        _Locuses.Add(new LKey { PId = r.GetInt32(0), LId = r.GetInt32(1) }, new LValue { MinFreq = r.GetDouble(2), IsCalc = r.GetBoolean(3) });
                }
                using (LglCommand cmd = new LglCommand("SELECT pop_id, locus_id, allele_id, freq, unknown FROM pop_allele_view; ", Fb.Connect, ft))
                {
                    SQLiteDataReader r = cmd.ExecuteReader();
                    while (r.Read())
                        _Allelies.Add(new AKey { PId = r.GetInt32(0), LId = r.GetInt32(1), AId = r.GetInt32(2) }, new AValue { Freq = r.GetDouble(3), Unknown = r.GetBoolean(4) });
                }
                ft.Commit();
            }
        }

        #region Add, Update, Remove

        public static void AddOrEditLocus(Locus locus, LValue value)
        {
            LKey key = new LKey { LId = locus.Id, PId = CurrentId };
            if (_Locuses.TryGetValue(key, out LValue result))
                _Locuses[key] = value;
            else
                _Locuses.Add(key, value);
        }

        public static void DelLocuses(IList<Locus> locuses)
        {
            foreach (Locus locus in locuses)
                _Locuses.Remove(new LKey { LId = locus.Id, PId = CurrentId });
        }

        public static void AddOrEditAllelies(Allele allele, AValue value)
        {
            AKey key = new AKey { LId = allele.LocusId, PId = CurrentId, AId = allele.Id };
            if (_Allelies.TryGetValue(key, out AValue result))
                _Allelies[key] = value;
            else
                _Allelies.Add(key, value);
        }

        public static void DelAllelies(IList<Allele> alleles)
        {
            foreach (Allele allele in alleles)
                _Allelies.Remove(new AKey { LId = allele.LocusId, PId = CurrentId, AId = allele.Id });
        }


        #endregion

        #region Getters


        public static double MinFreq(Locus locus)
        {
            return _Locuses.TryGetValue(new LKey { LId = locus.Id, PId = CurrentId }, out LValue result) ? result.MinFreq : 1;
        }

        public static bool AllowCalc(Locus locus)
        {
            return _Locuses.TryGetValue(new LKey { LId = locus.Id, PId = CurrentId }, out LValue result) ? result.IsCalc : false;
        }

        public static double Freq(Allele allele)
        {
            return _Allelies.TryGetValue(new AKey { PId = CurrentId, LId = allele.LocusId, AId = allele.Id }, out AValue result) ? result.Freq : 1;
        }

        public static bool Unknown(Allele allele)
        {
            return _Allelies.TryGetValue(new AKey { PId = CurrentId, LId = allele.LocusId, AId = allele.Id }, out AValue result) ? result.Unknown : false;
        }

        #endregion

        private static Dictionary<LKey, LValue> _Locuses = new Dictionary<LKey, LValue>();
        private static Dictionary<AKey, AValue> _Allelies = new Dictionary<AKey, AValue>();
    }



}
