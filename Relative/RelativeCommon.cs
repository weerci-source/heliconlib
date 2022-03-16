using HLibCore.Extensions;
using LiteGL.CommonSet;
using LiteGL.Compute;
using LiteGL.Model;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace Relative
{
    public static class RelativeCommon
    {

        /// <summary>
        /// Определяет есть ли мутированные аллели у ребенка и родителей
        /// </summary>
        /// <param name="child">Локус ребенка</param>
        /// <param name="parents">Локусы родителей</param>
        /// <returns>Если находятся мутированные аллели, то возвращается локус ребенка и профили ребенка и родителя отмечаются как мутированные (через dependency property)</returns>
        public static List<Allele> HasMutCAs(Profile child, List<Profile> parents, Locus locus)
        {
            var ca = child.Locuses.FirstOrDefault(n => n.Id == locus.Id).Allelies;
            // Для одного ребенка и одного родителя локусы должны пересекаться, чтобы не иметь мутации
            if (parents.Count() == 1)
            {
                var pa = parents[0].Locuses.FirstOrDefault(n => n.Id == locus.Id).Allelies;
                var cpa = pa.Intersect(ca, new AlleleIdNameComparer());
                if (cpa.Count() > 0)
                    return new List<Allele>();
                else
                {
                    child.SetValue(WpfExtensions.IsMutationProperty, true);
                    parents[0].SetValue(WpfExtensions.IsMutationProperty, true);
                    return ca.ToList();
                }
            }

            foreach (Profile item in parents)
            {
                var pa = item.Locuses.FirstOrDefault(n => n.Id == locus.Id).Allelies;
                var v = ca.Intersect(pa, new AlleleIdNameComparer());
                if (v.Count() == 0)
                {
                    child.SetValue(WpfExtensions.IsMutationProperty, true);
                    item.SetValue(WpfExtensions.IsMutationProperty, true);
                    return ca.ToList();
                }
            }

            // Если у ребенка есть аллели, которых нет у обоих родителей - это мутированные аллели
            return Locus.MinusAllelies(new List<IList<Allele>> { ca }, new List<IList<Allele>>(parents.SelectMany(n => n.Locuses).Select(n => n.Allelies)));
        }

        /// <summary>
        /// Анализирует генотипы на возможность существования родства между переданными профилями
        /// </summary>
        /// <param name="profiles">Профили, между которыми анализируется родство</param>
        /// <param name="cm">Метод расчета</param>
        /// <returns>Список проблемных локусов, если родство возможно - список пуст.</returns>
        public static List<string> CheckParentChildLocuses(List<Profile> profiles, IComputeMethod cm)
        {
            List<string> res = new List<string>();
            // Если это расчет может иметь мутации - пропускаем
            if (cm.Type == TypeOfCompute.r_child_alleged && (ComputeCommon.SelectedOptionsType(cm) == ComputeOptionType.LR) ||
                cm.Type == TypeOfCompute.r_child_known_alleged && (ComputeCommon.SelectedOptionsType(cm) == ComputeOptionType.LR) ||
                cm.Type == TypeOfCompute.r_child_alleged_alleged && (ComputeCommon.SelectedOptionsType(cm) == ComputeOptionType.LR))

                return res;

            IEnumerable<Locus> locProfile = profiles.SelectMany(p => new List<Locus>(
                p.Locuses.Select(
                    l =>
                    {
                        Locus nL = new Locus(l);
                        nL.SetValue(WpfExtensions.LinkToProfileProperty, p);
                        return nL;
                    })
                ));
            IEnumerable<IGrouping<Locus, Locus>> locuses = locProfile.GroupBy(n => n, new LocusIdNameComparer());
            int maxInGroup = locuses.Max(n => n.Count());

            foreach (IGrouping<Locus, Locus> p in locuses)
            {
                if (p.Count() < maxInGroup)
                    continue;

                int cntAllele = p.SelectMany(n => n.Allelies).Distinct(new AlleleIdNameComparer()).Count();

                // Количество различных аллелей в одном локусе для всех профилей не должно быть более 4
                if (cntAllele > 4)
                {
                    res.Add(string.Format(PluggersRes.error_locus_analitics_1, p.Key.Name));
                    Debug.WriteLine(res.LastOrDefault());
                    continue;
                };

                IEnumerable<Locus> GM = p.Where(n => Locus.IsGM(n.Allelies));
                // Если в профилях есть хотя бы один гомозиготный локус - общее количество различных аллелей от разных профилей не может быть более 3
                if (GM.Count() == 1 && cntAllele > 3)
                {
                    res.Add(string.Format(PluggersRes.error_locus_analitics_2, p.Key.Name, _getProfile(GM.ElementAt(0))));
                    Debug.WriteLine(res.LastOrDefault());
                    continue;
                }

                // Если в профилях есть хотя бы более одного гомозиготного локуса и они не совпадают - общее количество различных аллелей от разных профилей не может быть более 2
                if (GM.Count() == 2 && Locus.CommonAllelies(GM.ElementAt(0).Allelies, GM.ElementAt(1).Allelies).Count() == 0 && cntAllele > 2)
                {
                    res.Add(string.Format(PluggersRes.error_locus_analitics_3, p.Key.Name, _getProfile(GM.ElementAt(0)), _getProfile(GM.ElementAt(1))));
                    Debug.WriteLine(res.LastOrDefault());
                    continue;
                }

                List<Locus> parent = new List<Locus>();
                // Генотипы родителей должны совпадать с генотипами ребенка
                if (!_childConsistOfParents(cm, parent, p, res))
                {
                    Debug.WriteLine(res.LastOrDefault());
                    continue;
                }

                // Если 4 аллеля - родители должны быть гетерозиготны, а ребенок не может совпадать полностью с одним из родителей
                _ifForAlleles(cm, res, p, cntAllele, parent);

            }
            return res;
        }

        /// <summary>
        /// Определяет, содержится ли генотипы детей в генотипах родителей
        /// </summary>
        /// <param name="parents">Родители</param>
        /// <param name="children">Дети</param>
        /// <param name="list">Список детей не содежащихся в генотипе родителей</param>
        /// <returns>True - если генотипы детей содержаться в генотипе родителя, False - не содержаться</returns>
        public static bool ConsistOfParent(IList<Locus> parents, IList<Locus> children, List<string> list)
        {
            if (parents == null || children == null)
                return false;

            foreach (Locus parent in parents)
                foreach (Locus child in children)
                    if (Locus.CommonAllelies(parent.Allelies, child.Allelies).Count() == 0)
                    {
                        list.Add(string.Format(PluggersRes.error_locus_analitics_8,
                            ((Profile)child.GetValue(WpfExtensions.LinkToProfileProperty)).Name,
                            ((Profile)parent.GetValue(WpfExtensions.LinkToProfileProperty)).Name,
                            child.Name
                            ));
                        return false;
                    }


            return true;
        }

        /// <summary>
        /// Находит совпавшие аллели для переданной группы детей, в сравнении с их родителями.
        /// Если найдены совпавшие аллели - свойство IsMatchedAlleleProperty устанавливается в true
        /// </summary>
        /// <param name="children"></param>
        /// <param name="parents"></param>
        public static void SetIsMatchedRelative(IEnumerable<Allele> children, IEnumerable<Allele> parents)
        {
            foreach (Allele item in children)
            {
                List<Allele> pa = parents.Where(n => n.Id == item.Id).ToList();
                pa.ForEach(p => {p.SetValue(LiteGL.Converters.WpfExtensions.IsMatchedAlleleProperty, true);});
                if (pa.Count() > 0)
                    item.SetValue(LiteGL.Converters.WpfExtensions.IsMatchedAlleleProperty, true);
            }
        }

        private static string _getProfile(Locus locus)
        {
            if (locus.GetValue(WpfExtensions.LinkToProfileProperty) is Profile p)
                return p.Name;

            return String.Empty;
        }

        public static class Ord
        {
            /// <summary>
            /// Прямой метод вычисления
            /// </summary>
            public const int DIREC_ORD = 100;
            /// <summary>
            /// Ребенок и один предполагаемый родитель
            /// </summary>
            public const int CA_ORD = 101;
            /// <summary>
            /// Ребенок и два предполагаемых родителя
            /// </summary>
            public const int CAA_ORD = 102;
            /// <summary>
            /// Ребенок, один известный и один предполагаемый родитель
            /// </summary>
            public const int CKA_ORD = 103;
            /// <summary>
            /// Двое детей и один предполагаемый родитель
            /// </summary>
            public const int CCA_ORD = 104;
            /// <summary>
            /// Трое детей и один предполагаемый родитель
            /// </summary>
            public const int CCCA_ORD = 105;
            /// <summary>
            /// Двое детей, один известный и один предполагаемый родитель
            /// </summary>
            public const int CCKA_ORD = 106;
            /// <summary>
            /// Трое детей, один известный и один предполагаемый родитель (P) [1] стр. 35
            /// </summary>
            public const int CCCKA_ORD = 107;
            /// <summary>
            /// Двое детей и два предполагаемых родителя
            /// </summary>
            public const int CCAA_ORD = 108;
            /// <summary>
            /// Трое детей и два предполагаемых родителя (P) — [1] стр. 44
            /// </summary>
            public const int CCCAA_ORD = 109;
            /// <summary>
            /// Ребенок, бабушка (дедушка) и проверяемый родитель ребенка (P) — [1] стр.48
            /// </summary>
            public const int CGV_ORD = 110;
            /// <summary>
            /// Ребенок, один известный родитель, бабушка (дедушка) и проверяемый родитель ребенка (P) — [1] стр.51
            /// </summary>
            public const int CKGV_ORD = 111;
            /// <summary>
            /// Проверяемое лицо и предполагаемая бабушка (дедушка) (LR) — [1] стр.98
            /// </summary>
            public const int CG_ORD = 112;
            /// <summary>
            /// Проверяемое лицо, предполагаемый родитель и предполагаемая бабушка (дедушка) (LR) — [1] стр.108
            /// </summary>
            public const int CAG_ORD = 113;
            /// <summary>
            /// Проверяемое лицо, предполагаемый родитель и предполагаемые бабушка и дедушка (LR) — [1] стр.113
            /// </summary>
            public const int CAGG_ORD = 114;
            /// <summary>
            /// Проверяемое лицо и один предполагаемый брат (сестра)  (LR) — [1] стр.86
            /// </summary>
            public const int CS_ORD = 115;
            /// <summary>
            /// Проверяемое лицо и два предполагаемых брата (сестры) (LR) — [1] стр.90
            /// </summary>
            public const int CSS_ORD = 116;
        }

        public static class TypeOfCompute
        {
            #region Relative


            /// <summary>
            /// Ребенок и один предполагаемый родитель
            /// </summary>
            public const string r_child_alleged = "r_child_alleged";
            /// <summary>
            /// Ребенок и два предполагаемых родителя
            /// </summary>
            public const string r_child_alleged_alleged = "r_child_alleged_alleged";
            /// <summary>
            /// Два ребенка и один предполагаемый родитель
            /// </summary>
            public const string r_child_child_alleged = "r_child_child_alleged";
            /// <summary>
            /// Три ребенка и один предполагаемый родитель
            /// </summary>
            public const string r_child_child_child_alleged = "r_child_child_child_alleged";
            /// <summary>
            /// Ребенок, один известный и один предполагаемый родитель
            /// </summary>
            public const string r_child_known_alleged = "r_child_known_alleged";
            /// <summary>
            /// Двое детей, один известный и один предполагаемый родитель
            /// </summary>
            public const string r_child_child_known_alleged = "r_child_child_known_alleged";
            /// <summary>
            /// Трое детей, один исзвествный и один предполагаемый родитель
            /// </summary>
            public const string r_child_child_child_known_alleged = "r_child_child_child_known_alleged";
            /// <summary>
            /// Двое детей и два предполагаемых родителя
            /// </summary>
            public const string r_child_child_alleged_alleged = "r_child_child_alleged_alleged";
            /// <summary>
            /// Трое детей и два предполагаемых родителя
            /// </summary>
            public const string r_child_child_child_alleged_alleged = "r_child_child_child_alleged_alleged";
            /// <summary>
            /// Ребенок, бабушка(дудушка), проверяемый родитель
            /// </summary>
            public const string r_child_grand_verifed = "r_child_grand_verifed";
            /// <summary>
            /// Ребенок, известный родитель, бабушка(дедушка), проверяемый родитель
            /// </summary>
            public const string r_child_known_grand_verified = "r_child_known_grand_verified";
            /// <summary>
            /// Проверяемое лицо и предполагаемая бабушка (дедушка)
            /// </summary>
            public const string r_checked_person_allaged_progenitor = "r_checked_person_allaged_progenitor";
            /// <summary>
            /// Проверяемое лицо, предполагаемые бабушка и дедушка
            /// </summary>
            public const string r_checked_person_allaged_grandf_grandm = "r_checked_person_allaged_grandf_grandm";
            /// <summary>
            /// Проверяемое лицо, предполагаемый родитель и предполагаемая бабушка (дедушка)
            /// </summary>
            public const string r_checked_person_allaged_parent_allaged_granparent = "r_checked_person_allaged_parent_allaged_granparent";
            /// <summary>
            /// Проверяемое лицо, предполагаемый родитель и предполагаемые бабушка и дедушка
            /// </summary>
            public const string r_checked_person_allaged_parent_allaged_grndm_allaged_grandf = "r_checked_person_allaged_parent_allaged_grndm_allaged_grandf";
            /// <summary>
            /// Проверяемое лицо и один предполагаемый брат (сестра)
            /// </summary>
            public const string r_checked_person_allaged_sibling = "r_checked_person_allaged_sibling";
            /// <summary>
            /// Проверяемое лицо и два предполагаемых брата (сестры)
            /// </summary>
            public const string r_checked_person_alaged_sibling_allaged_sibling = "r_checked_person_alaged_sibling_allaged_sibling";
            /// <summary>
            /// Проверяемое лицо, предполагаемый родитель и один предполагаемый брат (сестра)
            /// </summary>
            public const string r_checked_person_alleged_parent_alleged_sibling = "r_checked_person_alleged_parent_alleged_sibling";

            #endregion

        }

        #region Helper

        private static bool _childConsistOfParents(IComputeMethod cm, List<Locus> parent, IGrouping<Locus, Locus> p, List<string> list)
        {
            switch (cm.Type)
            {
                case TypeOfCompute.r_child_alleged:
                    return ConsistOfParent(
                        new List<Locus> { p.ElementAt(1) },  // Parents
                        new List<Locus> { p.ElementAt(0) }, list); // Children
                case TypeOfCompute.r_child_alleged_alleged:
                    return ConsistOfParent(
                        new List<Locus> { p.ElementAt(1), p.ElementAt(2) }, // Parents 
                        new List<Locus> { p.ElementAt(0) }, list); // Children
                case TypeOfCompute.r_child_child_alleged:
                    return ConsistOfParent(
                        new List<Locus> { p.ElementAt(2) }, // Parents
                        new List<Locus> { p.ElementAt(0), p.ElementAt(1) }, list); // Children
                case TypeOfCompute.r_child_child_alleged_alleged:
                case TypeOfCompute.r_child_child_known_alleged:
                    return ConsistOfParent(
                        new List<Locus> { p.ElementAt(2), p.ElementAt(3) }, // Parents
                        new List<Locus> { p.ElementAt(0), p.ElementAt(1) }, list); // Children
                case TypeOfCompute.r_child_child_child_alleged:
                    return ConsistOfParent(
                        new List<Locus> { p.ElementAt(3), }, // Parents
                        new List<Locus> { p.ElementAt(0), p.ElementAt(1), p.ElementAt(2) }, list); // Children
                case TypeOfCompute.r_child_child_child_alleged_alleged:
                case TypeOfCompute.r_child_child_child_known_alleged:
                    return ConsistOfParent(
                        new List<Locus> { p.ElementAt(3), p.ElementAt(4) }, // Parents
                        new List<Locus> { p.ElementAt(0), p.ElementAt(1), p.ElementAt(2) }, list); // Children
                default:
                    return false;
            }
        }

        private static void _ifForAlleles(IComputeMethod cm, List<string> res, IGrouping<Locus, Locus> p, int cntAllele, List<Locus> parent)
        {
            if (cntAllele == 4)
            {
                switch (cm.Type)
                {
                    case TypeOfCompute.r_child_child_alleged:
                        {
                            parent.Add(p.ElementAt(2));
                            if (Locus.IsGM(parent[0].Allelies))
                                res.Add(string.Format(PluggersRes.error_locus_analitics_4, p.Key.Name));

                            var v = Locus.GetEqualDiffLocus(parent[0], new List<Locus> { p.ElementAt(0), p.ElementAt(1) });
                            if (v.Item1.Count > 0)
                                res.Add(string.Format(PluggersRes.error_locus_analitics_6,
                                    p.Key.Name,
                                    v.Item1.Select(n => ((Profile)n.GetValue(WpfExtensions.LinkToProfileProperty)).Name).Aggregate((n, next) => $"'{n}' '{next}'"),
                                    ((Profile)parent[0].GetValue(WpfExtensions.LinkToProfileProperty)).Name));
                            Debug.WriteLine(res.LastOrDefault());
                        }
                        break;
                    case TypeOfCompute.r_child_child_child_alleged:
                        {
                            parent.Add(p.ElementAt(3));
                            if (Locus.IsGM(parent[0].Allelies))
                                res.Add(string.Format(PluggersRes.error_locus_analitics_4, p.Key.Name));

                            var v = Locus.GetEqualDiffLocus(parent[0], new List<Locus> { p.ElementAt(0), p.ElementAt(1), p.ElementAt(2) });
                            if (v.Item1.Count > 0)
                                res.Add(string.Format(PluggersRes.error_locus_analitics_6,
                                    p.Key.Name,
                                    v.Item1.Select(n => ((Profile)n.GetValue(WpfExtensions.LinkToProfileProperty)).Name).Aggregate((n, next) => $"'{n}' '{next}'"),
                                    ((Profile)parent[0].GetValue(WpfExtensions.LinkToProfileProperty)).Name));
                            Debug.WriteLine(res.LastOrDefault());
                        }
                        break;
                    case TypeOfCompute.r_child_child_child_known_alleged:
                    case TypeOfCompute.r_child_child_child_alleged_alleged:
                        {
                            parent.Add(p.ElementAt(3));
                            parent.Add(p.ElementAt(4));
                            if (Locus.IsGM(parent[0].Allelies) || Locus.IsGM(parent[1].Allelies))
                                res.Add(string.Format(PluggersRes.error_locus_analitics_5, p.Key.Name));

                            var v = Locus.GetEqualDiffLocus(parent[0], new List<Locus> { p.ElementAt(0), p.ElementAt(1), p.ElementAt(2) });
                            var v1 = Locus.GetEqualDiffLocus(parent[1], new List<Locus> { p.ElementAt(0), p.ElementAt(1), p.ElementAt(2) });
                            if (v.Item1.Count > 0)
                                res.Add(string.Format(PluggersRes.error_locus_analitics_6,
                                    p.Key.Name,
                                    v.Item1.Select(n => ((Profile)n.GetValue(WpfExtensions.LinkToProfileProperty)).Name).Aggregate((n, next) => $"'{n}' '{next}'"),
                                    ((Profile)parent[0].GetValue(WpfExtensions.LinkToProfileProperty)).Name));

                            if (v1.Item1.Count > 0)
                                res.Add(string.Format(PluggersRes.error_locus_analitics_6,
                                    p.Key.Name,
                                    v1.Item1.Select(n => ((Profile)n.GetValue(WpfExtensions.LinkToProfileProperty)).Name).Aggregate((n, next) => $"'{n}' '{next}'"),
                                    ((Profile)parent[1].GetValue(WpfExtensions.LinkToProfileProperty)).Name));
                            Debug.WriteLine(res.LastOrDefault());
                        }
                        break;
                    case TypeOfCompute.r_child_child_alleged_alleged:
                    case TypeOfCompute.r_child_child_known_alleged:
                        {
                            parent.Add(p.ElementAt(2));
                            parent.Add(p.ElementAt(3));
                            if (Locus.IsGM(parent[0].Allelies) || Locus.IsGM(parent[1].Allelies))
                                res.Add(string.Format(PluggersRes.error_locus_analitics_5, p.Key.Name));

                            var v = Locus.GetEqualDiffLocus(parent[0], new List<Locus> { p.ElementAt(0), p.ElementAt(1) });
                            var v1 = Locus.GetEqualDiffLocus(parent[1], new List<Locus> { p.ElementAt(0), p.ElementAt(1) });
                            if (v.Item1.Count > 0)
                                res.Add(string.Format(PluggersRes.error_locus_analitics_6,
                                    p.Key.Name,
                                    v.Item1.Select(n => ((Profile)n.GetValue(WpfExtensions.LinkToProfileProperty)).Name).Aggregate((n, next) => $"{n} {next}"),
                                    ((Profile)parent[0].GetValue(WpfExtensions.LinkToProfileProperty)).Name));
                            if (v1.Item1.Count > 0)
                                res.Add(string.Format(PluggersRes.error_locus_analitics_6,
                                    p.Key.Name,
                                    v1.Item1.Select(n => ((Profile)n.GetValue(WpfExtensions.LinkToProfileProperty)).Name).Aggregate((n, next) => $"{n} {next}"),
                                    ((Profile)parent[1].GetValue(WpfExtensions.LinkToProfileProperty)).Name));
                            Debug.WriteLine(res.LastOrDefault());
                        }
                        break;
                    default:
                        break;
                }
            }
        }

        #endregion
    }
}
