using LiteGL.CommonSet;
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
        private static readonly Dictionary<int, Tuple<double, double, double, bool>> _Dic = new Dictionary<int, Tuple<double, double, double, bool>>();

        static Mutations()
        {
            Load();
        }

        public static void Load()
        {
            _Dic.Clear();
            List<Tuple<int, double>> la = new List<Tuple<int, double>>();
            using (LglCommand cmd = new LglCommand(Fb.Connect.CreateCommand()))
            {
                cmd.CommandText = "select id, mutant from locus";
                SQLiteDataReader r = cmd.ExecuteReader();
                while (r.Read())
                    la.Add(Tuple.Create(
                            Convert.ToInt32(r["id"]),
                            r["mutant"] == DBNull.Value ? 1 : Convert.ToDouble(r["mutant"])));
            }

            double avg = la.Where(n => n.Item2 != 1).Average(n => n.Item2);
            double mediana = getMediana(la);

            _Dic.Add(0, Tuple.Create(avg, mediana, 1.0, true));
            foreach (Tuple<int, double> item in la)
                _Dic.Add(item.Item1, Tuple.Create(avg, mediana, item.Item2, item.Item2 == 1));

        }

        private static double getMediana(List<Tuple<int, double>> la)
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

            if (!_Dic.TryGetValue(locusId, out Tuple<double, double, double, bool> res))
            {
                switch (Common.Settings.CalcAvg)
                {
                    case 1:
                        return _Dic[locusId].Item1;
                    case 2:
                        return _Dic[locusId].Item2;
                    default:
                        return _Dic[locusId].Item1;
                }
            }

            if (calc)
            {
                switch (Common.Settings.CalcAvg)
                {
                    case 1:
                        return _Dic[locusId].Item1;
                    case 2:
                        return _Dic[locusId].Item2;
                    default:
                        return _Dic[locusId].Item1;
                }
            }

            if (_Dic[locusId].Item4)
            {
                switch (Common.Settings.CalcAvg)
                {
                    case 1:
                        return _Dic[locusId].Item1;
                    case 2:
                        return _Dic[locusId].Item2;
                    default:
                        return _Dic[locusId].Item3;
                }
            }
            else
                return _Dic[locusId].Item3;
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
            if (_Dic.TryGetValue(locusId, out Tuple<double, double, double, bool> res))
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
        public static Dictionary<int, Tuple<double, double, double, bool>> Dic => _Dic;
    }
}
