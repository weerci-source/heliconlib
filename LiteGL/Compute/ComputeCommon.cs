using LiteGL.CommonSet;
using LiteGL.Converters;
using LiteGL.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace LiteGL.Compute
{
    public static class ComputeCommon
    {
        /// <summary>
        /// Checks the availability of all the profiles necessary for the calculation
        /// </summary>
        /// <param name="profiles">Collection of computed profiles</param>
        /// <param name="result">Results table</param>
        /// <returns>True if all necessary profiles is available</returns>
        public static bool CheckSelectedPersons(ObservableCollection<ComputeProfile> profiles, ComputeTable result)
        {
            foreach (ComputeProfile item in profiles)
            {
                if (item.Profile == null)
                {
                    result.Reason = new List<string> { Common.Res.BlendWindow_Reason2 };
                    return false;
                }
            }
            result.Reason = new List<string> { string.Empty };
            return true;
        }

        /// <summary>
        /// Каждый локус смеси должен состоять только из аллелей имеющихся в следах
        /// </summary>
        /// <param name="l_b">blend</param>
        /// <param name="l_p1">first assumed person</param>
        /// <param name="l_p2">second assumed person</param>
        /// <param name="l_p3">third assumed person</param>
        /// <returns></returns>
        public static string BlendIsConsistOf(IEnumerable<Locus> l_b, IEnumerable<Locus> l_p1, IEnumerable<Locus> l_p2, IEnumerable<Locus> l_p3 = null)
        {
            foreach (Locus blend_item in l_b)
            {
                IEnumerable<string> a_1 = l_p1.FirstOrDefault(n => n.Id == blend_item.Id).Allelies.Select(n => n.Name);
                IEnumerable<string> a_2 = l_p2.FirstOrDefault(n => n.Id == blend_item.Id).Allelies.Select(n => n.Name);
                IEnumerable<string> a_3 = l_p3?.FirstOrDefault(n => n.Id == blend_item.Id).Allelies.Select(n => n.Name);
                IEnumerable<string> mix = (a_3 != null) ? a_1.Union(a_2).Union(a_3) : a_1.Union(a_2);
                if (!blend_item.Allelies.Select(n => n.Name).OrderBy(n => n).SequenceEqual(mix.OrderBy(n => n)))
                    return Common.Res.BlendWindow_Reason4;
            }
            return string.Empty;
        }

        public static List<string> CheckRelativeReason(List<Profile> profiles, IComputeMethod cm)
        {
            // Проверка наличия всех нужных для расчета профилей
            if (cm.Profiles.Where(n => (bool)n.GetValue(WpfExtensions.IsCalcProfileProperty)).Where(n => n.Profile == null).Count() > 0)
                return new List<string> { Common.Res.BlendWindow_Reason2 };

            if (profiles.Count() == 0)
                return new List<string> { Common.Res.BlendWindow_Reason2 };

            for (int i = 0; i < profiles.Count(); i++)
            {
                profiles[i].Locuses = profiles[i].Locuses
                    .Where(n => n.Id != 0 && n.AllowCalc == true && n.Allelies.Count() > 0).LocusOrder();

                if (profiles[i].Locuses.Count() == 0)
                    return new List<string> { PluggersRes.error_no_calc_locuses };
            }

            // На основании https://gitlab.com/weerci/heliconlib/-/issues/27
            //// Преверка наличия у всех аллелей частоты встречаемости
            //if (profiles.SelectMany(n=>n.Locuses).SelectMany(n=>n.Allelies).Any(n=>n.Freq == 0 || n.Freq == 1))
            //    return PluggersRes.error_no_freq_for_allele;

            return new List<string>();
        }

        public static List<string> CheckBlendReason(IComputeMethod cm)
        {
            List<string> res = new List<string>();

            // Проверка наличия всех нужных для расчета профилей
            if (cm.Profiles.Where(n => n.IsUnknown == false).Where(n => n.Profile == null).Count() > 0)
                res.Add(Common.Res.BlendWindow_Reason2);

            return res;
        }

        /// <summary>
        /// Сравнивает аллели в списке и отмечает совпадающиее, присваивая значение true свойству расширения IsMatchedAlleleProperty
        /// </summary>
        /// <param name="alleles"></param>
        public static void SetIsMatchedProperty(List<IEnumerable<Allele>> alleles)
        {
            // First profile is blend
            foreach (Allele item in alleles[0])
                foreach (IEnumerable<Allele> selected in alleles.Skip(1))
                    foreach (Allele allele in selected)
                        if (allele.Id == item.Id)
                        {
                            allele.SetValue(WpfExtensions.IsMatchedAlleleProperty, true);
                            item.SetValue(WpfExtensions.IsMatchedAlleleProperty, true);
                        }
        }

        /// <summary>
        /// Возвращает выбранный способ расчета
        /// </summary>
        /// <param name="cm">Метод расчета</param>
        /// <returns>Способ расчета</returns>
        public static ComputeOptionType SelectedOptionsType(IComputeMethod cm)
        {
            return cm.Options.Items.FirstOrDefault(n => n.Value == true).Type;
        }

        /// <summary>
        /// Задает способ расчета (P, LR, PP)
        /// </summary>
        /// <param name="cm">Метод расчета</param>
        /// <param name="ct">Способ расчета</param>
        public static void SetOptions(IComputeMethod cm, ComputeOptionType ct)
        {
            if (cm == null)
                return;

            cm.Options.Items.ToList().ForEach(n => n.Value = false);
            cm.Options[ct].Value = true;
        }

        public static ComputeOptionType GetComputeOptionTypeByName(string name)
        {
            switch (name)
            {
                case "rbP":
                    return ComputeOptionType.P;
                case "rbLR":
                    return ComputeOptionType.LR;
                default:
                    return ComputeOptionType.PP;
            }
        }

        /// <summary>
        /// Определяет является ли метод расчета методом для смеси
        /// </summary>
        /// <param name="cm">Метод расчета</param>
        /// <returns>True - если смесь</returns>
        public static bool IsBlend(IComputeMethod cm)
        {
            switch (cm.Type)
            {
                case "r_direct":
                case "b_allaged_alleged":
                case "b_known_alleged":
                case "b_alleged_unknown":
                case "b_alleged_alleged_alleged":
                case "b_known_alleged_alleged":
                case "b_known_alleged_unknown":
                case "b_alleged_unknown_unknown":
                case "b_alleged_alleged_unknown":
                    return true;
                default:
                    return false;
            }
        }

    }

    public class GenotypeComparer
    {

        public GenotypeComparer(IList<Allele> l1, IList<Allele> l2)
        {
            First = l1;
            Second = l2;
            IsGM = Locus.IsGM(First) && Locus.IsGM(Second);
            IsGT = !Locus.IsGM(First) && !Locus.IsGM(Second);
            IsGMT = !IsGM && !IsGT;
            All = Locus.AllAllelies(new List<IEnumerable<Allele>> { l1, l2 });
            Diff = Locus.DiffAllelies(First, Second);
            Common = Locus.CommonAllelies(First, Second);

            CompareResult = getResult();
            GmGt = IsGMT && First.Count == 1 ? new Tuple<IList<Allele>, IList<Allele>>(First, Second) : new Tuple<IList<Allele>, IList<Allele>>(Second, First);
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
        public IList<Allele> First { get; private set; }

        /// <summary>
        /// Второй локус в перечислении
        /// </summary>
        public IList<Allele> Second { get; private set; }

        /// <summary>
        /// Возвращает разницу между локусами
        /// </summary>
        public List<Allele> Diff { get; private set; }

        /// <summary>
        /// Проверяет, есть ли в результате совпавшие локусы
        /// </summary>
        /// <param name="locus"></param>
        /// <param name="gen"></param>
        /// <returns></returns>
        public bool HaveEqualLocus(IList<Allele> locus, out TGen gen)
        {
            gen = new TGen();
            bool f1 = Locus.IsEqualAllele(new List<IEnumerable<Allele>> { locus, First});
            bool f2 = Locus.IsEqualAllele(new List<IEnumerable<Allele>> { locus, Second });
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
        /// Возвращает список совпадающих аллелей локусов в порядке сортировки
        /// </summary>
        public List<Allele> Common { get; private set; }

        /// <summary>
        /// Возвращает список всех аллелей, без повторений, в порядке сортировки
        /// </summary>
        public List<Allele> All { get; private set; }

        /// <summary>
        /// Результат пересечения двух локусов
        /// </summary>
        public CCR CompareResult { get; private set; }

        /// <summary>
        /// Возвращает пару локусов, сначала гомозиготную, потом гетерозиготную
        /// </summary>
        public Tuple<IList<Allele>, IList<Allele>> GmGt { get; private set; }

        #endregion

        /// <summary>
        /// Определяет, имеет ли локус гомозиготный профиль. Если только гетерозиготные - то возвращает локусы в порядке их инициализации в конструкторе, если есть гомозиготные
        /// то a - гомозиготный, b - гетерозиготный, если оба гомозиготные - то возвращает в порядке инициализации
        /// </summary>
        /// <param name="gen">Переменная, куда возвращается генотип</param>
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
            if (IsGM)
                return First.Contains(a, new AlleleIdNameComparer()) || Second.Contains(a, new AlleleIdNameComparer());
            if (IsGMT)
                return GmGt.Item1.Contains(a, new AlleleIdNameComparer());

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
            return First.Contains(allele, new AlleleIdNameComparer()) && Second.Contains(allele, new AlleleIdNameComparer() );
        }

        /// <summary>
        /// Проверяет, входит ли хотя бы в один из локусов аллель а
        /// </summary>
        /// <param name="allele"></param>
        /// <returns></returns>
        public bool HaveAny_A(Allele allele)
        {
            return First.Contains(allele, new AlleleIdNameComparer()) || Second.Contains(allele, new AlleleIdNameComparer());
        }

        /// <summary>
        /// Проверяет, содержит ли пара локусов аллели a или b в каждом из своих членов
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns>True - если а или b содержиться в каждой паре</returns>
        public bool HaveAll_AorB(Allele a, Allele b)
        {
            bool havA = First.Contains(a, new AlleleIdNameComparer()) || First.Contains(b, new AlleleIdNameComparer());
            bool havB = Second.Contains(a, new AlleleIdNameComparer()) || Second.Contains(b, new AlleleIdNameComparer());
            return havA && havB;
        }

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
        /// Гомогетерозиготные пересекающиеся
        /// </summary>
        GM_GT_INTERSECT,

        /// <summary>
        /// Гомогетерозиготные не совпадающие
        /// </summary>
        GM_GT_NOT_INTERSECT,

        /// <summary>
        /// Гетерозиготный совпадающий
        /// </summary>
        GT_EQUAL,

        /// <summary>
        /// Гетерозиготный пересекающийся
        /// </summary>
        GT_INTERSECT,

        /// <summary>
        /// Гетерозиготный не совпадающий
        /// </summary>
        GT_NOT_INTERSECT,

    }

    public struct TGen
    {
        public IList<Allele> g1;
        public IList<Allele> g2;
    }

}
