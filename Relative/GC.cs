using LiteGL.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Relative
{

    public class GC
    {

        public GC(List<Allele> l1, List<Allele> l2)
        {
            First = l1;
            Second = l2;
            IsGM = RC.IsGM(First) && RC.IsGM(Second);
            IsGT = !RC.IsGM(First) && !RC.IsGM(Second);
            IsGMT = !IsGM && !IsGT;
            All =   RC.AllAllelies(new List<List<Allele>> { l1, l2 });
            Diff = RC.DiffAllelies(First, Second);
            Common = RC.CommonAllelies(First, Second);
            CompareResult = getResult();
            GmGt = IsGMT && First.Count == 1 ? new Tuple<List<Allele>, List<Allele>>(First, Second) : new Tuple<List<Allele>, List<Allele>>(Second, First);
        }

        #region Properties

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
        public bool HaveEqualLocus(IList<Allele> locus, out TGen gen)
        {
            gen = new TGen();
            bool f1 = Locus.IsEqualAllele(new List<IEnumerable<Allele>> { locus, First });
            bool f2 = Locus.IsEqualAllele(new List<IEnumerable<Allele>> { locus, Second });
            if (f1)
            {
                gen.a = First;
                gen.b = Second;
                return true;
            }
            if (f2)
            {
                gen.a = Second;
                gen.b = First;
                return true;
            }
            return false;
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
