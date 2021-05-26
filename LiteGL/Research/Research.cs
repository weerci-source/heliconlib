using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using static LiteGL.Handlers.BuilderComparer;

namespace LiteGL.Research
{
    /// <summary>
    /// Вычисляет вероятностьь по общей формуле
    /// </summary>
    public class Research
    {
        public StringBuilder SbFormula { get; } = new StringBuilder();
        public string Formula => SbFormula.ToString();

        public double Result { get; set; }

        /// <summary>
        /// Вычисляется вероятность по общей формуле до 6 неизвестных аллелях в смеси 3-х лиц
        /// </summary>
        /// <param name="u">Аллели от неизвестных источников, null если все аллели от известного источника</param>
        /// <param name="e">Все аллели профиля</param>
        /// <param name="x">Количество неизвестных лиц</param>
        /// <returns></returns>
        public static Research Blend(IEnumerable<ComparePresenter.Allele> u, IEnumerable<ComparePresenter.Allele> e, int x, OutFormat format)
        {
            Research res = new Research();
            //res.SbFormula.Append(RtfExcelOut.Header(format));
            Research t0 = T0(e, x);
            Research t1, t2, t3, t4, t5, t6;

            // Источники всех аллелей известны
            if (u == null)
            {
                res.SbFormula.Append(RtfExcelOut.pP(null, e, x) + t0.Formula);
                res.Result = t0.Result;

                return res;
            }

            int cnt = u.Count();
            switch (cnt)
            {
                case 1:
                    t1 = T1(u, e, x);
                    res.SbFormula.Append(RtfExcelOut.pP(u, e, x) + t0.Formula + t1.Formula);
                    res.Result = t0.Result - t1.Result;

                    return res;
                case 2:
                    t1 = T1(u, e, x);
                    t2 = T2(u, e, x);
                    res.SbFormula.Append(RtfExcelOut.pP(u, e, x) + t0.Formula + t1.Formula + t2.Formula);
                    res.Result = t0.Result - t1.Result + t2.Result;

                    return res;
                case 3:
                    t1 = T1(u, e, x);
                    t2 = T2(u, e, x);
                    t3 = T3(u, e, x);
                    res.SbFormula.Append(RtfExcelOut.pP(u, e, x) + t0.Formula + t1.Formula + t2.Formula + t3.Formula);
                    res.Result = t0.Result - t1.Result + t2.Result - t3.Result;

                    return res;
                case 4:
                    t1 = T1(u, e, x);
                    t2 = T2(u, e, x);
                    t3 = T3(u, e, x);
                    t4 = T4(u, e, x);
                    res.SbFormula.Append(RtfExcelOut.pP(u, e, x) + t0.Formula + t1.Formula + t2.Formula + t3.Formula + t4.Formula);
                    res.Result = t0.Result - t1.Result + t2.Result - t3.Result + t4.Result;

                    return res;
                case 5:
                    t1 = T1(u, e, x);
                    t2 = T2(u, e, x);
                    t3 = T3(u, e, x);
                    t4 = T4(u, e, x);
                    t5 = T5(u, e, x);
                    res.SbFormula.Append(RtfExcelOut.pP(u, e, x) + t0.Formula + t1.Formula + t2.Formula + t3.Formula + t4.Formula + t5.Formula);
                    res.Result = t0.Result - t1.Result + t2.Result - t3.Result + t4.Result - t5.Result;

                    return res;
                case 6:
                    t1 = T1(u, e, x);
                    t2 = T2(u, e, x);
                    t3 = T3(u, e, x);
                    t4 = T4(u, e, x);
                    t5 = T5(u, e, x);
                    t6 = T6(u, e, x);
                    res.SbFormula.Append(RtfExcelOut.pP(u, e, x) + t0.Formula + t1.Formula + t2.Formula + t3.Formula + t4.Formula + t6.Formula);
                    res.Result = t0.Result - t1.Result + t2.Result - t3.Result + t4.Result - t6.Result;

                    return res;
            }
            return res;
        }

        private static Research T0(IEnumerable<ComparePresenter.Allele> e, int x)
        {
            Research res = new Research();

            res.SbFormula.Append(RtfExcelOut.pX(e, x));
            res.Result = Math.Pow(e.Select(n => n.Freq).Aggregate((n, next) => n + next), 2 * x);

            return res;
        }
        private static Research T1(IEnumerable<ComparePresenter.Allele> u, IEnumerable<ComparePresenter.Allele> e, int x)
        {
            Research res = new Research();

            for (int i = 0; i < u.Count(); i++)
            {
                var item = e.Where(n => n.Name != u.ElementAt(i).Name);
                if (item.Count() > 0)
                {
                    res.SbFormula.Append("-" + RtfExcelOut.pX(item, x));
                    res.Result += Math.Pow(item.Select(n => n.Freq).Aggregate((n, next) => n + next), 2 * x);
                }
            }

            return res;
        }
        private static Research T2(IEnumerable<ComparePresenter.Allele> u, IEnumerable<ComparePresenter.Allele> e, int x)
        {
            Research res = new Research();

            for (int i = 0; i < u.Count() - 1; i++)
                for (int j = i + 1; j < u.Count(); j++)
                {
                    var item = e.Where(n => n.Name != u.ElementAt(i).Name && n.Name != u.ElementAt(j).Name);
                    if (item.Count() > 0)
                    {
                        res.SbFormula.Append("+" + RtfExcelOut.pX(item, x));
                        res.Result += Math.Pow(item.Select(n => n.Freq).Aggregate((n, next) => n + next), 2 * x);
                    }
                }

            return res;
        }
        private static Research T3(IEnumerable<ComparePresenter.Allele> u, IEnumerable<ComparePresenter.Allele> e, int x)
        {
            Research res = new Research();

            for (int i = 0; i < u.Count() - 2; i++)
                for (int j = i + 1; j < u.Count(); j++)
                    for (int k = j + 1; k < u.Count(); k++)
                    {
                        var item = e.Where(n => n.Name != u.ElementAt(i).Name && n.Name != u.ElementAt(j).Name &&
                            n.Name != u.ElementAt(k).Name);
                        if (item.Count() > 0)
                        {
                            res.SbFormula.Append("-" + RtfExcelOut.pX(item, x));
                            res.Result += Math.Pow(item.Select(n => n.Freq).Aggregate((n, next) => n + next), 2 * x);
                        }
                    }

            return res;
        }
        private static Research T4(IEnumerable<ComparePresenter.Allele> u, IEnumerable<ComparePresenter.Allele> e, int x)
        {
            Research res = new Research();

            for (int i = 0; i < u.Count() - 3; i++)
                for (int j = i + 1; j < u.Count(); j++)
                    for (int k = j + 1; k < u.Count(); k++)
                        for (int l = k + 1; l < u.Count(); l++)
                        {
                            var item = e.Where(n => n.Name != u.ElementAt(i).Name && n.Name != u.ElementAt(j).Name &&
                                n.Name != u.ElementAt(k).Name && n.Name != u.ElementAt(l).Name);
                            if (item.Count() > 0)
                            {
                                res.SbFormula.Append("+" + RtfExcelOut.pX(item, x));
                                res.Result += Math.Pow(item.Select(n => n.Freq).Aggregate((n, next) => n + next), 2 * x);
                            }
                        }

            return res;
        }
        private static Research T5(IEnumerable<ComparePresenter.Allele> u, IEnumerable<ComparePresenter.Allele> e, int x)
        {
            Research res = new Research();

            for (int i = 0; i < u.Count() - 4; i++)
                for (int j = i + 1; j < u.Count(); j++)
                    for (int k = j + 1; k < u.Count(); k++)
                        for (int l = k + 1; l < u.Count(); l++)
                            for (int m = l + 1; m < u.Count(); m++)
                            {
                                var item = e.Where(n => n.Name != u.ElementAt(i).Name && n.Name != u.ElementAt(j).Name && n.Name != u.ElementAt(k).Name &&
                                    n.Name != u.ElementAt(l).Name && n.Name != u.ElementAt(m).Name);
                                if (item.Count() > 0)
                                {
                                    res.SbFormula.Append("-" + RtfExcelOut.pX(item, x));
                                    res.Result += Math.Pow(item.Select(n => n.Freq).Aggregate((n, next) => n + next), 2 * x);
                                }
                            }

            return res;
        }
        private static Research T6(IEnumerable<ComparePresenter.Allele> u, IEnumerable<ComparePresenter.Allele> e, int x)
        {
            Research res = new Research();

            for (int i = 0; i < u.Count() - 4; i++)
                for (int j = i + 1; j < u.Count(); j++)
                    for (int k = j + 1; k < u.Count(); k++)
                        for (int l = k + 1; l < u.Count(); l++)
                            for (int m = l + 1; m < u.Count(); m++)
                                for (int p = l + 1; p < u.Count(); p++)
                                {
                                    var item = e.Where(n => n.Name != u.ElementAt(i).Name && n.Name != u.ElementAt(j).Name &&
                                        n.Name != u.ElementAt(k).Name && n.Name != u.ElementAt(l).Name &&
                                        n.Name != u.ElementAt(m).Name && n.Name != u.ElementAt(p).Name);
                                    if (item.Count() > 0)
                                    {
                                        res.SbFormula.Append("+" + RtfExcelOut.pX(item, x));
                                        res.Result += Math.Pow(item.Select(n => n.Freq).Aggregate((n, next) => n + next), 2 * x);
                                    }
                                }

            return res;
        }

    }
}
