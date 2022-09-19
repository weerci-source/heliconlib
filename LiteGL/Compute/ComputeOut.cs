using LiteGL.CommonSet;
using LiteGL.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace LiteGL.Compute
{
    public class ComputeOut
    {
        public static string Header(OutFormat format)
        {
            return format == OutFormat.Rtf ? @"{\rtf1\ansi\ansicpg1251\deff0\deflang1049{\fonttbl{\f0\fnil\fcharset0 Calibri;}}" : "";
        }

        #region Частоты

        public static string Freq(IList<Allele> alleles, OutFormat format, bool withHeader = false)
        {
            StringBuilder sb = new StringBuilder(withHeader ? Header(format) : "");
            for (int i = 0; i < alleles.Count; i++)
                if (i < alleles.Count - 1)
                    sb.Append(format == OutFormat.Rtf ?
                            $@"\fs23{{\i p}}{{\i0\fs13 {alleles[i].Name}}}=\i0\fs19 {alleles[i].Freq}; " :
                            $"P{alleles[i].Name}={alleles[i].Freq}; "
                            );
                else
                    sb.Append(format == OutFormat.Rtf ?
                        $@"\fs23{{\i p}}{{\i0\fs13 {alleles[i].Name}}}=\i0\fs19 {alleles[i].Freq}" :
                        $"P{alleles[i].Name}={alleles[i].Freq}"
                        );
            return sb.ToString();
        }

        public static string FreqLX(List<Allele> alleles)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < alleles.Count; i++)
                if (i < alleles.Count - 1)
                    sb.Append($@"p_{{{alleles[i].Name}}}={alleles[i].Freq}; \: ");
                else
                    sb.Append($@"p_{{{alleles[i].Name}}}={alleles[i].Freq};");
            return sb.ToString();
        }

        #endregion

        #region Formula

        /// <summary>
        /// Прямая идентификация один ребенок
        /// </summary>
        /// <param name="a">Первая аллель</param>
        /// <param name="b">Вторая аллель</param>
        /// <returns></returns>
        public static string DIR(Allele a, Allele b, OutFormat format, bool withHeader = false)
        {
            StringBuilder sb = new StringBuilder(withHeader ? Header(format) : "");
            if (b == null)
                //pa*pa
                sb.Append(format == OutFormat.Rtf ? $@"{pn(a.Name)}{pq(2)}" : $"P{a.Name}*P{a.Name}");
            else
                //2 * pa * pb
                sb.Append(format == OutFormat.Rtf ? $@"2{pn(a.Name)} {pn(b.Name)}" : $"2*P{a.Name}*P{b.Name}");

            return sb.ToString();
        }

        /// <summary>
        /// Ребенок и один предполагаемый родитель
        /// </summary>
        /// <param name="a">Первый аллель</param>
        /// <param name="b">Второй аллель (если гомозиготен - тогда null)</param>
        /// <param name="format">Формат вывода строки</param>
        /// <param name="withHeader">True - если для формата rtf требуется заголовок начала строки, если выходная строка встраивается в 
        /// уже существующий документ - False</param>
        /// <returns>Строка в формате Rtf или Excel</returns>
        public static string CAP(Allele a, Allele b, OutFormat format, bool withHeader = false)
        {
            StringBuilder sb = new StringBuilder(withHeader ? Header(format) : "");
            if (b == null)
                //pa * (2 – pa) 
                sb.Append(format == OutFormat.Rtf ?
                    $@"{pn(a.Name)}*(2-{pn(a.Name)})" :
                    $"P{a.Name}*(2-P{a.Name})"
                    );
            else
                //(pa+pb)*(2-(pa+pb))
                sb.Append(format == OutFormat.Rtf ?
                    $@"({pn(a.Name)}+{pn(b.Name)})*(2-({pn(a.Name)}+{pn(b.Name)}))" :
                    $"(P{a.Name}+P{b.Name})*(2-(P{a.Name}+P{b.Name}))"
                    );

            return sb.ToString();
        }

        public static string CAP_MUT(Allele a, Allele b, OutFormat format, bool withHeader = false)
        {
            StringBuilder sb = new StringBuilder(withHeader ? Header(format) : "");
            if (b == null)
                //pa * (2 – pa) 
                sb.Append(format == OutFormat.Rtf ?
                    $@"{pn(a.Name)}*(2-{pn(a.Name)}) * {p_mut()}" :
                    $"P{a.Name}*(2-P{a.Name}) * Pmut"
                    );
            else
                //(pa+pb)*(2-(pa+pb))
                sb.Append(format == OutFormat.Rtf ?
                    $@"({pn(a.Name)}+{pn(b.Name)})*(2-({pn(a.Name)}+{pn(b.Name)})) * {p_mut()}" :
                    $"(P{a.Name}+P{b.Name})*(2-(P{a.Name}+P{b.Name})) * Pmut"
                    );

            return sb.ToString();
        }
        public static string CAP_R(Allele a, Allele b)
        {
            StringBuilder sb = new StringBuilder();
            if (b == null)
                //(pa * (2 – pa))^2
                sb.Append($@"({pn(a.Name)}*(2-{pn(a.Name)})){pq(2)}");
            else
                //2pa * (2 - pa) * pb(2 - pb) - 2pa* pb*2pa* pb
                sb.Append($@"2{pn(a.Name)}*(2-{pn(a.Name)})*{pn(b.Name)}*(2-{pn(b.Name)})-2*{pn(a.Name)}{pn(b.Name)}*2{pn(a.Name)}{pn(b.Name)}");

            return sb.ToString();
        }

        /// <summary>
        /// Ребенок и два предполагаемых родителя
        /// </summary>
        public static string TPP(Allele a, Allele b, OutFormat format, bool withHeader = false)
        {
            StringBuilder sb = new StringBuilder(withHeader ? Header(format) : "");
            if (b == null)
                //(pa * (2 – pa))^2
                sb.Append(format == OutFormat.Rtf ?
                    $@"({pn(a.Name)}*(2-{pn(a.Name)})){pq(2)}" :
                    $"(P{a.Name}*(2-P{a.Name}))^2"
                    );
            else
                //2pa*(2 - pa)*pb(2-pb)-2pa*pb*2pa*pb
                sb.Append(format == OutFormat.Rtf ?
                    $@"2{pn(a.Name)}*(2-{pn(a.Name)})*{pn(b.Name)}*(2-{pn(b.Name)})-2{pn(a.Name)}{pn(b.Name)}*2{pn(a.Name)}{pn(b.Name)}" :
                    $"2*P{a.Name}(2-P{a.Name})*P{b.Name}(2-P{b.Name})-2*P{a.Name}*P{b.Name}*2P{a.Name}*P{b.Name}"
                    );

            return sb.ToString();
        }

        /// <summary>
        /// Ребенок и два предполагаемых родителя, расчет ведется по аллелям ребенка
        /// </summary>
        /// <param name="a">Первая аллель локуса</param>
        /// <param name="b">Вторая аллель локуса</param>
        /// <param name="format">Выходной формат</param>
        /// <param name="pm">Вероятность мутации</param>
        /// <returns></returns>
        public static string InverseTPP(Allele a, Allele b, OutFormat format, int pMut = 1)
        {
            StringBuilder sb = new StringBuilder();
            string pm = pMut == 1 ? "1" : pn(PluggersRes.p_mut);
            if (b == null)
                //(pa * (2 – pa))^2
                sb.Append(format == OutFormat.Rtf ?
                    $@"{pm}/({pn(a.Name)}*(2-{pn(a.Name)})){pq(2)}" :
                    $"{pm}/(P{a.Name}*(2-P{a.Name}))^2"
                    );
            else
                //2pa*(2 - pa)*pb(2-pb)-2pa*pb*2pa*pb
                sb.Append(format == OutFormat.Rtf ?
                    $@"{pm}/2{pn(a.Name)}*(2-{pn(a.Name)})*{pn(b.Name)}*(2-{pn(b.Name)})-2{pn(a.Name)}{pn(b.Name)}*2{pn(a.Name)}{pn(b.Name)}" :
                    $"{pm}/2*P{a.Name}(2-P{a.Name})*P{b.Name}(2-P{b.Name})-2*P{a.Name}*P{b.Name}*2P{a.Name}*P{b.Name}"
                    );

            return sb.ToString();
        }

        /// <summary>
        /// Один известный и один предполагаемый родитель
        /// </summary>
        public static string OKOP(Allele a, Allele b, OutFormat format, bool withHeader = false)
        {
            StringBuilder sb = new StringBuilder(withHeader ? Header(format) : "");
            if (b == null)
                //pa * (2 – pa) 
                sb.Append(format == OutFormat.Rtf ?
                    $@"{pn(a.Name)}(2-{pn(a.Name)})" :
                    $"P{a.Name}*(2-P{a.Name})"
                    );
            else
                //(pa+pb)*(2-pa+pb)
                sb.Append(format == OutFormat.Rtf ?
                    $@"({pn(a.Name)}+{pn(b.Name)})*(2-({pn(a.Name)}+{pn(b.Name)}))" :
                    $"(P{a.Name}+P{b.Name})*(2-(P{a.Name}+P{b.Name}))"
                    );

            return sb.ToString();
        }

        public static string pX(IEnumerable<Allele> a, int x)
        {
            StringBuilder sb = new StringBuilder();
            if (a.Count() > 1)
                sb.Append("(" + a.Select(n => n.Name).Aggregate(new StringBuilder(), (n, next) => { if (n.Length > 0) n.Append("+"); n.Append(pn(next)); return n; }) + $@"){pq(2 * x)}");
            else
                sb.Append(a.Select(n => n.Name).Aggregate(new StringBuilder(), (n, next) => { if (n.Length > 0) n.Append("+"); n.Append(pn(next)); return n; }) + $@"{pq(2 * x)}");
            return sb.ToString();
        }

        /// <summary>
        /// ОБщая формула расчета
        /// </summary>
        /// <param name="u">Неизвестные аллели</param>
        /// <param name="e">Аллели смеси</param>
        /// <returns>Формула в формате rtf</returns>
        public static string pP(IEnumerable<Allele> u, IEnumerable<Allele> e, int cnt)
        {
            //string se = $"{ e.Select(n => n.Name).Aggregate(String.Empty, (n, next) => n == String.Empty ? next : n + "," + next)} ".TrimEnd();
            //if (u == null)
            //    return $@"{{\fs23\i P{{\sub {cnt}}}\i0(\fs20\u981\'3f|{se}\fs23 ) = }}";
            //else
            //{
            //    string su = $"{ u.Select(n => n.Name).Aggregate(String.Empty, (n, next) => n == String.Empty ? next : n + "," + next)} ".TrimEnd();
            //    return $@"{{\fs23\i P{{\sub {cnt}}}\i0(\fs20 {su}|{se}\fs23 ) = }}";
            //}
            return "";
        }

        /// <summary>
        /// Возвращает в формате RTF список аллелей локуса
        /// </summary>
        /// <param name="locus">Локус</param>
        /// <returns>Строка в формате RTF</returns>
        public static string AlleliesToRtf(Locus locus)
        {
            if (locus.Allelies.Count == 0)
                return "";

            return $"{ locus.Allelies.Select(n => $"{pn(n.Name)}={n.Freq}").Aggregate(String.Empty, (n, next) => n == String.Empty ? next : n + "; " + next)}".TrimEnd();
        }

        #endregion

        /// <summary>
        /// Переданное число возвращает в формате точки с запятой и со степенью
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string DoubleToReport(double value, bool withPlus = false)
        {
            string result = value.ToString("G4");

            Regex regex;
            if (withPlus)
                regex = new Regex(@"E");
            else
                regex = new Regex(@"E\+*");
            result = regex.Replace(result, "x");
            string[] arr = result.Split('x');
            if (arr.Length > 1)
                return $@"{{\fs24 {arr[0]}x10\super {arr[1]}}}";
            else
                return $@"{{\fs24 {arr[0]}}}";

        }

        #region Helper

        /// <summary>
        /// Отображает имя (подстрочное)
        /// </summary>
        /// <param name="name">Имя аллели</param>
        /// <returns>Имя аллеля в подстрочнике</returns>
        public static string pn(string name)
        {
            return $@"{{\fs23\i p\i0{{\sub {name}}}}}";
        }
        public static string p_mut()
        {
            return $@"{{\fs23\i p\i0\fs13 {PluggersRes.p_mut}}}";
        }

        /// <summary>
        /// Отображает степень
        /// </summary>
        /// <param name="pow">Степень в которую возводится символ</param>
        /// <returns>Надстрочный символ степени</returns>
        private static string pq(int pow)
        {
            return $@"{{\fs23\super {pow}}}";
        }

        /// <summary>
        /// pa*pa - вероятность гомозиготного генотипа
        /// </summary>
        /// <param name="a"></param>
        /// <returns></returns>
        public static string P_GM(Allele a, out double res)
        {
            res = Math.Pow(a.Freq, 2);
            return $@"{pn(a.Name)}{pq(2)}";
        }

        /// <summary>
        /// (pa+pb)*(2-(pa+pb))
        /// </summary>
        public static string P_CAP(Allele a, Allele b, out double res)
        {
            res = (a.Freq + b.Freq) * (2 - (a.Freq + b.Freq));
            return $"({pn(a.Name)} + {pn(b.Name)}) * (2 - ({pn(a.Name)} + {pn(b.Name)}))";
        }

        /// <summary>
        /// 2 * pa * pb - вероятность гетерозиготного генотипа
        /// </summary>
        public static string P_GT(Allele a, Allele b, out double res)
        {
            res = 2 * a.Freq * b.Freq;
            return $@"2{pn(a.Name)} {pn(b.Name)}";
        }

        /// <summary>
        /// pa * (2 – pa) - вероятность генотипа с аллелем а
        /// </summary>
        /// <param name="a">Аллель</param>
        /// <returns></returns>
        public static string P_GA(Allele a, out double res)
        {
            res = a.Freq * (2 - a.Freq);
            return $@"{pn(a.Name)}(2-{pn(a.Name)})";
        }

        /// <summary>
        /// (pa * (2 – pa))^2
        /// </summary>
        /// <param name="a"></param>
        /// <param name="res"></param>
        /// <returns></returns>
        public static string P_GA2(Allele a, out double res)
        {
            res = Math.Pow(a.Freq * (2 - a.Freq), 2);
            return $@"({pn(a.Name)}(2-{pn(a.Name)})){pq(2)}";
        }

        /// <summary>
        /// pa * (2 – pa) - вероятность генотипа с аллелем а
        /// </summary>
        /// <param name="a">Аллель</param>
        /// <returns></returns>
        public static string P_GA_MUT(Allele a, double pMut, out double res)
        {
            res = a.Freq * (2 - a.Freq) * pMut;
            return $@"{pn(a.Name)}(2-{pn(a.Name)}) * {p_mut()}";
        }

        /// <summary>
        /// (pa+pb)*(2-pa+pb) - вероятность встречаемости генотипа с аллелем а или b
        /// </summary>
        /// <param name="a">Первый аллель</param>
        /// <param name="b">Второй аллель</param>
        /// <returns></returns>
        public static string P_AB(Allele a, Allele b, out double res)
        {
            res = (a.Freq + b.Freq) * (2 - (a.Freq + b.Freq));    
            return $@"({pn(a.Name)}+{pn(b.Name)})*(2-({pn(a.Name)}+{pn(b.Name)}))";
        }

        /// <summary>
        /// (pa+pb)*(2-pa+pb) - вероятность встречаемости генотипа с аллелем а или b
        /// </summary>
        /// <param name="a">Первый аллель</param>
        /// <param name="b">Второй аллель</param>
        /// <returns></returns>
        public static string P_AB_MUT(Allele a, Allele b, double pMut, out double res)
        {
            res = (a.Freq + b.Freq) * (2 - (a.Freq + b.Freq)) * pMut;
            return $@"({pn(a.Name)}+{pn(b.Name)})*(2-({pn(a.Name)}+{pn(b.Name)})) * {p_mut()}";
        }
        #endregion
    }

    public enum OutFormat { Excel, Rtf }
}

