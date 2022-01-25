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
        private static readonly Dictionary<int, Tuple<double, double, double, bool>> _Dic = new Dictionary<int, Tuple<double, double, double, bool>>();
        static Mutations()
        {
            Load();
        }
        
        public static void Load()
        {
            _Dic.Clear();
            List<Tuple<int, double, double>> la = new List<Tuple<int, double, double>>();
            using (LglCommand cmd = new LglCommand(Fb.Connect.CreateCommand()))
            {
                cmd.CommandText = "select id, freq, mutant from LOCUS_ALLELE_VIEW";
                SQLiteDataReader r = cmd.ExecuteReader();
                while (r.Read())
                    la.Add(Tuple.Create(
                            Convert.ToInt32(r["id"]),
                            r["freq"] == DBNull.Value ? 0 : Convert.ToDouble(r["freq"]),
                            r["mutant"] == DBNull.Value ? 1 : Convert.ToDouble(r["mutant"])));
            }

            foreach (Tuple<int, double, double, double, bool> item in (from l in la
                                                 group l by new
                                                 {
                                                     l.Item1
                                                 } into mutation
                                                 select
                                                     Tuple.Create(
                                                         mutation.Key.Item1,
                                                         getMutation(mutation, 1),
                                                         getMutation(mutation, 2),
                                                         getMutation(mutation, 0),
                                                         mutation.Select(n=>n.Item3).First() == 1
                                                         )))
                _Dic.Add(item.Item1, Tuple.Create(item.Item2, item.Item3, item.Item4, item.Item5));
        }

        private static double getMutation(IGrouping<object, Tuple<int, double, double>> mutation, int index = 0)
        {
            switch (index)
            {
                case 1:// Average
                    return mutation.Average(n => n.Item2);
                case 2: // Median
                    IOrderedEnumerable<double> value = mutation.Select(n => n.Item2).OrderBy(n => n);
                    int cnt = value.Count();

                    if (cnt == 1)
                        return value.ElementAt(0);
                    if (cnt == 2)
                        return value.Average();
                    if (cnt % 2 == 0)
                        return (value.ElementAt(cnt / 2 - 1) + value.ElementAt(cnt / 2)) / 2;
                    else
                        return value.ElementAt(cnt / 2);
                default:
                    return mutation.Select(n => n.Item3).First(); ;
            }
        }

        /// <summary>
        /// Возвращает частоту мутации локуса, в зависимости от настроек Common.Settings.CalcAvg
        /// </summary>
        /// <param name="locusId">Id локуса в базе данных</param>
        /// /// <param name="fromBase">Если true - возвращает то значение параметра, которое сохранено в базе данных</param>
        /// Item1 - среднее значение
        /// Item2 - медиана
        /// Item3 - значение из базы данных
        /// Item4 - IsCalculate - ture - если значение вычисляется, fasle - если значение взято из базы данных
        /// <returns>Значение вероятности мутации локуса</returns>
        public static double Locus(int locusId, bool calc = false)
        {
            if (locusId == 0)
                return 1;

            if (calc)
            {
                switch (Common.Settings.CalcAvg)
                {
                    case 1:
                        return _Dic[locusId].Item1;
                    case 2:
                        return _Dic[locusId].Item2;
                    default:
                        return 1;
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
        /// Возвращает словарь с частотами мутацйи локусов
        /// </summary>
        public static Dictionary<int, Tuple<double, double, double, bool>> Dic => _Dic;
    }
}
