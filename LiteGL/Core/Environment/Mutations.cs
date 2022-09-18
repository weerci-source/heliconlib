using LiteGL.CommonSet;
using LiteGL.Core.Environment;
using LiteGL.Data;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;

namespace LiteGL.Core.Environment
{
    public static class Mutations
    {
        /// <summary>
        /// Dictionary<LKey, Tuple<double, double, double, bool>>
        /// LKey - (locusId and popId),  double1 - avg, double2 - mediana, double3 - value from base, bool - is calculated (from base value == 1)
        /// </summary>
        public static Dictionary<LKey, Tuple<double, double, double, bool>> Dic { get; set; } = new Dictionary<LKey, Tuple<double, double, double, bool>>();

        static Mutations()
        {
            Load();
        }

        public static void Load()
        {
            Dic.Clear();
            List<Tuple<LKey, double>> la = new List<Tuple<LKey, double>>();
            using (SQLiteCommand cmd = Fb.Connect.CreateCommand())
            {
                cmd.CommandText = "select locus_id, pop_id, mutant from pop_locus; ";
                SQLiteDataReader r = cmd.ExecuteReader();
                while (r.Read())
                    la.Add(Tuple.Create(new LKey { LId = r.GetInt32(0), PId = r.GetInt32(1) }, r.GetDouble(2)));
            }

            double avg = la.Where(n => n.Item2 != 1).Average(n => n.Item2);
            double mediana = getMediana(la);

            // Для локусов, которые еще не сохранены в базе и не имеют id
            foreach (int id in la.Select(n => n.Item1.PId).Distinct())
                Dic.Add(new LKey { LId = 0, PId = id }, Tuple.Create(avg, mediana, 1.0, true));

            foreach (Tuple<LKey, double> item in la)
                Dic.Add(item.Item1, Tuple.Create(avg, mediana, item.Item2, item.Item2 == 1));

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
        /// <returns>Значение вероятности мутации локуса</returns>
        public static double Locus(int locusId)
        {
            Tuple<double, double, double, bool> res = Dic[new LKey { LId = locusId, PId = PEnviron.CurrentId }];

            if (!res.Item4)
                return res.Item3;

            switch (Common.Settings.CalcAvg)
            {
                case 2:
                    return res.Item2;
                default:
                    return res.Item1;
            }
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
            if (Dic.TryGetValue(new LKey { LId = locusId, PId = PEnviron.CurrentId }, out Tuple<double, double, double, bool> res))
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
    }
}
