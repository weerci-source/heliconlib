using LiteGL.CommonSet;
using LiteGL.Core.Environment;
using LiteGL.Data;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;

namespace HelLocus
{
    public static class Mutations
    {
        /// <summary>
        /// Dictionary<int, Tuple<double, double, double, bool>>
        /// int - locusId,  double1 - avg, double2 - mediana, double3 - value from base, bool - is calculated (from base value == 1)
        /// </summary>
        private static readonly Dictionary<LKey, Tuple<double, double, double, bool>> _Dic = new Dictionary<LKey, Tuple<double, double, double, bool>>();

        static Mutations()
        {
            Load();
        }

        public static void Load()
        {
            _Dic.Clear();
            List<Tuple<LKey, double>> la = new List<Tuple<LKey, double>>();
            using (LglCommand cmd = new LglCommand(Fb.Connect.CreateCommand()))
            {
                cmd.CommandText = "select locus_id, pop_id, mutant from pop_locus order by locus_id; ";
                SQLiteDataReader r = cmd.ExecuteReader();
                while (r.Read())
                {
                    la.Add(Tuple.Create(
                            new LKey { LId = Convert.ToInt32(r["locus_id"]), PId = Convert.ToInt32(r["pop_id"]) },
                            r["mutant"] == DBNull.Value ? 1 : Convert.ToDouble(r["mutant"])));
                }
            }

            double avg = la.Where(n => n.Item2 != 1).Average(n => n.Item2);
            double mediana = getMediana(la);

            foreach (int id in la.Select(n=>n.Item1.PId).Distinct())
                _Dic.Add(new LKey { LId = 0, PId = id}, Tuple.Create(avg, mediana, 1.0, true));


            foreach (Tuple<LKey, double> item in la)
                _Dic.Add(item.Item1, Tuple.Create(avg, mediana, item.Item2, item.Item2 == 1));

        }

        private static double getMediana(List<Tuple<LKey, double>> la)
        {
            IOrderedEnumerable<double> value = la.Select(n => n.Item2).Where(n => n < 1).OrderBy(n => n);
            int cnt = value.Count();

            if (cnt == 1)
                return value.ElementAt(0);
            if (cnt == 2)
                return value.Average();
            if (cnt % 2 == 0)
                return (value.ElementAt(cnt / 2 - 1) + value.ElementAt(cnt / 2)) / 2;
            else
                return value.ElementAt(cnt / 2);
        }

        /// <summary>
        /// Возвращает частоту мутации локуса, в зависимости от настроек Common.Settings.CalcAvg
        /// </summary>
        /// <param name="locusId">Id локуса в базе данных</param>
        /// <param name="fromBase">Если true - возвращает то значение параметра, которое сохранено в базе данных</param>
        /// Item1 - среднее значение
        /// Item2 - медиана
        /// Item3 - значение из базы данных
        /// Item4 - calc - ture - если значение вычисляется, fasle - если значение взято из базы данных
        /// <returns>Значение вероятности мутации локуса</returns>
        public static double Locus(int locusId, bool calc = false)
        {
            if (_Dic.Count == 0)
                return 1;

            if (!_Dic.TryGetValue(new LKey { LId = locusId, PId = PEnviron.CurrentId }, out Tuple<double, double, double, bool> res))
            {
                switch (Common.Settings.CalcAvg)
                {
                    case 1:
                        return _Dic[new LKey { LId = locusId, PId = PEnviron.CurrentId }].Item1;
                    case 2:
                        return _Dic[new LKey { LId = locusId, PId = PEnviron.CurrentId }].Item2;
                    default:
                        return _Dic[new LKey { LId = locusId, PId = PEnviron.CurrentId }].Item1;
                }
            }

            if (calc)
            {
                switch (Common.Settings.CalcAvg)
                {
                    case 1:
                        return _Dic[new LKey { LId = locusId, PId = PEnviron.CurrentId }].Item1;
                    case 2:
                        return _Dic[new LKey { LId = locusId, PId = PEnviron.CurrentId }].Item2;
                    default:
                        return _Dic[new LKey { LId = locusId, PId = PEnviron.CurrentId }].Item1;
                }
            }

            if (_Dic[new LKey { LId = locusId, PId = PEnviron.CurrentId }].Item4)
            {
                switch (Common.Settings.CalcAvg)
                {
                    case 1:
                        return _Dic[new LKey { LId = locusId, PId = PEnviron.CurrentId }].Item1;
                    case 2:
                        return _Dic[new LKey { LId = locusId, PId = PEnviron.CurrentId }].Item2;
                    default:
                        return _Dic[new LKey { LId = locusId, PId = PEnviron.CurrentId }].Item3;
                }
            }
            else
                return _Dic[new LKey { LId = locusId, PId = PEnviron.CurrentId }].Item3;
        }

        /// <summary>
        /// Возвращает описание метода расчета мутации, в зависимости от настроек Common.Settings.CalcAvg
        /// </summary>
        /// Item1 - среднее значение
        /// Item2 - медиана
        /// Item3 - значение из базы данных
        /// Item4 - calc - ture - если значение вычисляется, fasle - если значение взято из базы данных
        /// <returns>Описание метода расчета локуса</returns>
        public static string MutantAnnotation(int locusId)
        {
            if (_Dic.TryGetValue(new LKey { LId = locusId, PId = PEnviron.CurrentId }, out Tuple<double, double, double, bool> res))
            {
                if (!res.Item4)
                    return PluggersRes.calc_avg_annotation_real;
                else
                    switch (Common.Settings.CalcAvg)
                    {
                        case 1:
                            return PluggersRes.calc_avg_annotation_avg;
                        case 2:
                            return PluggersRes.calc_avg_annotation_median;
                        default:
                            return PluggersRes.calc_avg_annotation_real;
                    }
            }
            else
                return string.Empty;

        }

        /// <summary>
        /// Возвращает словарь с частотами мутацйи локусов
        /// </summary>
        public static Dictionary<LKey, Tuple<double, double, double, bool>> Dic => _Dic;
    }
}
