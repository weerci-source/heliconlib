using LiteGL.Converters;
using LiteGL.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Relative
{

    public class GC
    {
        /// <summary>
        /// Содежит результат пересечения двух локусов
        /// </summary>
        /// <param name="l1">Первый локус</param>
        /// <param name="l2">Второй локус</param>
        public GC(List<Allele> l1, List<Allele> l2)
        {
            First = l1;
            Second = l2;
            IsGM = RC.IsGM(First) && RC.IsGM(Second);
            IsGT = !RC.IsGM(First) && !RC.IsGM(Second);
            IsIntersect = RC.CommonAllelies(First, Second).Count > 0;
            IsGMT = !IsGM && !IsGT;
            All = RC.AllAllelies(new List<List<Allele>> { l1, l2 });
            Diff = RC.DiffAllelies(First, Second);
            Common = RC.CommonAllelies(First, Second);
            CompareResult = getResult();
            GmGt = IsGMT && First.Count == 1 ? new Tuple<List<Allele>, List<Allele>>(First, Second) : new Tuple<List<Allele>, List<Allele>>(Second, First);
        }

        #region Properties

        /// <summary>
        /// Определяет, является ли пара локусов пересекающимися
        /// </summary>
        public bool IsIntersect { get; private set; }

        /// <summary>
        /// Показывает, что пара локусов гомозиготна
        /// </summary>
        public bool IsGM { get; private set; }

        /// <summary>
        /// Показывает, что пара локусов гетерозиготна
        /// </summary>
        public bool IsGT { get; private set; }

        /// <summary>
        /// Показывает, что пара локусов содержит один гомозиготный и один гетерозиготный локус
        /// </summary>
        public bool IsGMT { get; private set; }

        /// <summary>
        /// Первый локус в перечислении
        /// </summary>
        public List<Allele> First { get; private set; }

        /// <summary>
        /// Второй локус в перечислении
        /// </summary>
        public List<Allele> Second { get; private set; }

        /// <summary>
        /// Возвращает разницу между локусами
        /// </summary>
        public List<Allele> Diff { get; private set; }

        /// <summary>
        /// Возвращает список всех аллелей, без повторений, в порядке сортировки
        /// </summary>
        public List<Allele> All { get; private set; }

        /// <summary>
        /// Возвращает список совпадающих аллелей локусов в порядке сортировки
        /// </summary>
        public List<Allele> Common { get; private set; }

        /// <summary>
        /// Результат пересечения двух локусов
        /// </summary>
        public CCR CompareResult { get; private set; }

        /// <summary>
        /// Возвращает пару локусов, сначала гомозиготную, потом гетерозиготную
        /// </summary>
        public Tuple<List<Allele>, List<Allele>> GmGt { get; private set; }

        #endregion

        #region Methods

        /// <summary>
        /// Проверяет, есть ли в результате совпавшие локусы
        /// </summary>
        /// <param name="locus"></param>
        /// <param name="gen"></param>
        /// <returns></returns>
        public bool HaveEqualLocus(List<Allele> locus, out TGen gen)
        {
            gen = new TGen();
            bool f1 = RC.IsEqualAllele(new List<List<Allele>> { locus, First });
            bool f2 = RC.IsEqualAllele(new List<List<Allele>> { locus, Second });
            if (f1)
            {
                gen.g1 = First;
                gen.g2 = Second;
                return true;
            }
            if (f2)
            {
                gen.g1 = Second;
                gen.g2 = First;
                return true;
            }
            return false;
        }

        /// <summary>
        /// Определяет, имеет ли локус гомозиготный профиль
        /// </summary>
        /// <param name="gen">Если только гетерозиготные - то возвращает локусы в порядке их инициализации в конструкторе, если есть гомозиготные
        /// то a - гомозиготный, b - гетерозиготный, если оба гомозиготные - то возвращает в порядке инициализации</param>
        /// <returns>True - если есть гомозиготный локус, False - если нет</returns>
        public bool HaveGM(out TGen gen)
        {
            gen = new TGen();
            if (IsGM && IsGT)
            {
                gen.g1 = First;
                gen.g2 = Second;
            }
            else
            {
                gen.g1 = GmGt.Item1;
                gen.g2 = GmGt.Item2;
            }

            return IsGM || IsGMT;
        }

        /// <summary>
        /// Определяет, содержит ли набор гомозиготную аллель с аллелью a
        /// </summary>
        /// <param name="a">Аллель, наличие которой надо проверить</param>
        /// <returns>True - если есть гомозиготный локус с аллелью as</returns>
        public bool HaveGM_A(Allele a)
        {
            if (a == null)
                return false;

            if (IsGM)
                return First.Contains(a, new AlleleIdNameComparer()) || Second.Contains(a, new AlleleIdNameComparer());
            if (IsGMT)
                return GmGt.Item1.Contains(a, new AlleleIdNameComparer());

            return false;
        }

        /// <summary>
        /// Определяет, содержит ли набор, гетерозиготный локус совпадающий с als
        /// </summary>
        /// <param name="als">Гетерозиготный локус переданный для сравнения</param>
        /// <returns>True - если в наборе есть геторозиготный локус идентичный als, false - в противном случае</returns>
        public bool HaveGT_AB(List<Allele> als)
        {
            if (als == null || als.Count == 0)
                return false;

            if (IsGMT)
                return new GC(GmGt.Item2, als).CompareResult == CCR.GT_EQUAL;
            if (IsGT)
                return
                    new GC(First, als).CompareResult == CCR.GT_EQUAL ||
                    new GC(Second, als).CompareResult == CCR.GT_EQUAL;

            return false;
        }
        /// <summary>
        /// Определяет, есть ли в наборе гетерозиготный локус не пересекающийся с аллелями als
        /// </summary>
        /// <param name="als"></param>
        /// <returns></returns>
        public List<Allele> HaveGT_Not_AorB(List<Allele> als)
        {
            if (IsGMT && !new GC(GmGt.Item2, als).IsIntersect)
                return GmGt.Item2;
            if (IsGT && !(new GC(First, als).IsIntersect))
                return First;
            else if (IsGT && !(new GC(Second, als).IsIntersect))
                return Second;

            return new List<Allele>();
        }

        /// <summary>
        /// Определяет, имеется ли у набора гомозиготный локус, который пересекается с als
        /// </summary>
        /// <param name="als"></param>
        /// <returns></returns>
        public bool HaveGM_AorB(List<Allele> als)
        {
            if (als == null || als.Count == 0)
                return false;

            if (IsGMT)
                return GmGt.Item1.Intersect(als, new AlleleIdNameComparer()).Count() > 0;
            if (IsGM)
            {
                return
                    First.Intersect(als, new AlleleIdNameComparer()).Count() > 0 ||
                    Second.Intersect(als, new AlleleIdNameComparer()).Count() > 0;
            }
            return false;
        }

        /// <summary>
        /// Набор содержит гомозиготный локус не содержащий аллель a
        /// </summary>
        /// <param name="a">Аллель отстутствие которого надо проверить</param>
        /// <returns>True - если гомозиготный локус не содержит аллея а, false - в противном случае</returns>
        public bool HaveGM_Not_A(Allele a)
        {
            if (a == null)
                return false;
 
            if (IsGM)
                return !(First.Contains(a, new AlleleIdNameComparer()) || Second.Contains(a, new AlleleIdNameComparer()));
            if (IsGMT)
                return !GmGt.Item1.Contains(a, new AlleleIdNameComparer());

            return false;
        }

        /// <summary>
        /// Определяет содержит хотя бы один локус из набора аллели abs
        /// </summary>
        /// <param name="als"></param>
        /// <returns></returns>
        public bool HaveGM_Not_AorB(List<Allele> als)
        {
            if (als == null || als.Count == 0)
                return false;

            if (IsGM)
                return
                    !(First.Contains(als[0], new AlleleIdNameComparer()) || Second.Contains(als[0], new AlleleIdNameComparer())) &&
                    !(First.Contains(als[1], new AlleleIdNameComparer()) || Second.Contains(als[1], new AlleleIdNameComparer()));
            if (IsGMT)
                return !(GmGt.Item1.Contains(als[0], new AlleleIdNameComparer()) || GmGt.Item1.Contains(als[1], new AlleleIdNameComparer()));

            return false;
        }

        /// <summary>
        /// Определяет, входит ли в оба локуса аллель а
        /// </summary>
        /// <param name="allele"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public bool HaveAll_A(Allele allele)
        {
            if (allele == null)
                return false;

            return First.Contains(allele, new AlleleIdNameComparer()) && Second.Contains(allele, new AlleleIdNameComparer());
        }

        /// <summary>
        /// Проверяет, входит ли хотя бы в один из локусов аллель а
        /// </summary>
        /// <param name="allele"></param>
        /// <returns></returns>
        public bool HaveAny_A(Allele allele)
        {
            if (allele == null)
                return false;

            return First.Contains(allele, new AlleleIdNameComparer()) || Second.Contains(allele, new AlleleIdNameComparer());
        }

        /// <summary>
        /// Проверяет, содержит ли пара локусов аллели a или b в каждом из своих членов
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns>True - если а или b содержиться в каждой паре</returns>
        public bool HaveAll_AorB(List<Allele> als)
        {
            Allele a = als[0];
            Allele b = als[1];
            bool havA = First.Contains(a, new AlleleIdNameComparer()) || First.Contains(b, new AlleleIdNameComparer());
            bool havB = Second.Contains(a, new AlleleIdNameComparer()) || Second.Contains(b, new AlleleIdNameComparer());
            return havA && havB;
        }

        public bool HaveAny_AorB(List<Allele> als)
        {
            return 
                First.Contains(als[0], new AlleleIdNameComparer()) || First.Contains(als[1], new AlleleIdNameComparer()) ||
                Second.Contains(als[0], new AlleleIdNameComparer()) || Second.Contains(als[1], new AlleleIdNameComparer());
        }

        /// <summary>
        /// Возвращает набор аллелей двух локусов, за минусом тех аллелей, что были переданы в параметре
        /// </summary>
        /// <param name="als">Аллели, которые надо удалить из результирующего набора</param>
        /// <returns>Набор аллелей за вычитом als</returns>
        public List<Allele> Minus_Allelies(List<Allele> als)
        {
            return First.Union(Second, new AlleleIdNameComparer()).Except(als, new AlleleIdNameComparer()).AlleleOrder().ToList();
        }

        #endregion

        #region Helper

        private CCR getResult()
        {

            if (IsGM)
                return Diff.Count == 0 ? CCR.GM_EQUAL : CCR.GM_NOT_EQUAL;

            if (IsGT)
                switch (Diff.Count)
                {
                    case 0: return CCR.GT_EQUAL;
                    case 4: return CCR.GT_NOT_INTERSECT;
                    default: return CCR.GT_INTERSECT;
                }
            else
                return Common.Count == 0 ? CCR.GM_GT_NOT_INTERSECT : CCR.GM_GT_INTERSECT;

        }

        #endregion

    }

    /// <summary>
    /// Перечисение представляет результат пересечения двух локусов 
    /// </summary>
    public enum CCR
    {
        /// <summary>
        /// Гомозиготный совпадающий
        /// </summary>
        GM_EQUAL,

        /// <summary>
        /// Гомозиготный не совпадающий
        /// </summary>
        GM_NOT_EQUAL,

        /// <summary>
        /// Гетерозиготный совпадающий
        /// </summary>
        GT_EQUAL,

        /// <summary>
        /// Гетерозиготный не совпадающий
        /// </summary>
        GT_NOT_INTERSECT,

        /// <summary>
        /// Гетерозиготный пересекающийся
        /// </summary>
        GT_INTERSECT,

        /// <summary>
        /// Гомогетерозиготные не совпадающие
        /// </summary>
        GM_GT_NOT_INTERSECT,

        /// <summary>
        /// Гомогетерозиготные пересекающиеся
        /// </summary>
        GM_GT_INTERSECT,

    }

    public struct TGen
    {
        public IList<Allele> g1;
        public IList<Allele> g2;
    }
}
