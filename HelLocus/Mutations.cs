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
        private static Dictionary<int, Tuple<double, double, double>> _Dic = new Dictionary<int, Tuple<double, double, double>>();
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

            foreach (Tuple<int, double, double, double> item in (from l in la
                                                 group l by new
                                                 {
                                                     l.Item1
                                                 } into mutation
                                                 select
                                                     Tuple.Create(
                                                         mutation.Key.Item1,
                                                         getMutation(mutation, 1),
                                                         getMutation(mutation, 2),
                                                         getMutation(mutation, 0)
                                                         )))
                _Dic.Add(item.Item1, Tuple.Create(item.Item2, item.Item3, item.Item4));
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
                    return mutation.Select(n => n.Item3).First();
            }
        }

        public static double Locus(int index)
        {
            switch (Common.Settings.CalcAvg)
            {
                case 1:
                    return _Dic[index].Item1;
                case 2:
                    return _Dic[index].Item2;   
                default:
                    return _Dic[index].Item3;
            }
            
        }
    }
}
