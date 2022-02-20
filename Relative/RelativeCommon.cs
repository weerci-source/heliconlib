using HLibCore.Extensions;
using LiteGL.Compute;
using LiteGL.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Relative
{
    public static class RelativeCommon
    {
        public static List<string> CheckParentChildLocuses(List<Profile> profiles, IComputeMethod cm)
        {
            List<string> res = new List<string>();
            // Если это расчет может иметь мутации - пропускаем
            if (cm.Type == Type.r_child_alleged && (ComputeCommon.SelectedOptionsType(cm) == ComputeOptionType.LR) ||
                cm.Type == Type.r_child_known_alleged && (ComputeCommon.SelectedOptionsType(cm) == ComputeOptionType.LR) ||
                cm.Type == Type.r_child_alleged_alleged && (ComputeCommon.SelectedOptionsType(cm) == ComputeOptionType.LR))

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
            var locuses = locProfile.GroupBy(n=>n, new LocusIdNameComparer());

            StringBuilder sb = new StringBuilder();
            foreach (IGrouping<Locus, Locus> p in locuses)
            {
                int cntAllele = p.SelectMany(n => n.Allelies).Distinct(new AlleleIdNameComparer()).Count();

                // Количество различных аллелей в одном локусе для всех профилей не должно быть более 4
                if (cntAllele > 4)
                {
                    sb.Append($"Количество различных аллелей в локусе {p.Key.Name} более 4\r\n");
                    Debug.WriteLine(sb.ToString());
                    continue;
                };

                IEnumerable<Locus> GM = p.Where(n => Locus.IsGM(n.Allelies));
                // Если в профилях есть хотя бы один гомозиготный локус - общее количество различных аллелей от разных профилей не может быть более 3
                if (GM.Count() == 1 && cntAllele > 3)
                {
                    sb.Append($"Локус {p.Key.Name} содержит гомозиготный профиль {_getProfile(GM.ElementAt(0))}. \r\nКоличество различных аллелей, при наличии гомозиготного локуса {p.Key.Name} не может быть больше 3\r\n");
                    Debug.WriteLine(sb.ToString());
                    continue;
                }

                // Если в профилях есть хотя бы более одного гомозиготный локуса и они не совпадают - общее количество различных аллелей от разных профилей не может быть более 2
                if (GM.Count() == 2 && Locus.CommonAllelies(GM.ElementAt(0).Allelies, GM.ElementAt(1).Allelies).Count() == 0 && cntAllele > 2)
                {
                    sb.Append($"Локус {p.Key.Name} содержит два гомзиготных профиля: {_getProfile(GM.ElementAt(0))}." +
                        $" и {_getProfile(GM.ElementAt(1))}." +
                        $"\r\nКоличество различных аллелей в локусе {p.Key.Name} не может быть больше 2");
                    Debug.WriteLine(sb.ToString());
                    continue;
                }

                List<Locus> parent = new List<Locus>();
                // Если 4 аллеля - родители должны быть гетерозиготны, а ребенок не может совпадать полностью с одним из родителей
                if (cntAllele == 4)
                {
                    switch (cm.Type)
                    {
                        case Type.r_child_child_alleged:
                            {
                                parent.Add(p.ElementAt(2));
                                if (Locus.IsGM(parent[0].Allelies))
                                    sb.Append($"Родитель в локусе {p.Select(n => n.Name)} должен быть гетерозиготен.");

                                var v = Locus.GetEqualDiffLocusEx(parent[0].Allelies, new List<IList<Allele>> { p.ElementAt(0).Allelies, p.ElementAt(1).Allelies });
                                if (v.Item1.Count > 0)
                                    sb.Append($"Аллели ребенка в локусе {p.Select(n => n.Name)} не могут полностью совпадать с аллелями родителя.");
                                Debug.WriteLine(sb.ToString());
                            }
                            break;
                        case Type.r_child_child_child_alleged:
                            {
                                parent.Add(p.ElementAt(3));
                                if (Locus.IsGM(parent[0].Allelies))
                                    sb.Append($"Родитель в локусе {p.Select(n => n.Name)} должен быть гетерозиготен.");

                                var v = Locus.GetEqualDiffLocusEx(parent[0].Allelies, new List<IList<Allele>> { p.ElementAt(0).Allelies, p.ElementAt(1).Allelies, p.ElementAt(2).Allelies });
                                if (v.Item1.Count > 0)
                                    sb.Append($"Аллели ребенка в локусе {p.Select(n => n.Name)} не могут полностью совпадать с аллелями родителя.");
                                Debug.WriteLine(sb.ToString());
                            }
                            break;
                        case Type.r_child_child_child_known_alleged:
                        case Type.r_child_child_child_alleged_alleged:
                            {
                                parent.Add(p.ElementAt(3));
                                parent.Add(p.ElementAt(4));
                                if (Locus.IsGM(parent[0].Allelies) || Locus.IsGM(parent[1].Allelies))
                                    sb.Append($"Родители в локусе {p.Select(n => n.Name)} должены быть гетерозиготены.");

                                var v = Locus.GetEqualDiffLocusEx(parent[0].Allelies, new List<IList<Allele>> { p.ElementAt(0).Allelies, p.ElementAt(1).Allelies, p.ElementAt(2).Allelies });
                                var v1 = Locus.GetEqualDiffLocusEx(parent[1].Allelies, new List<IList<Allele>> { p.ElementAt(0).Allelies, p.ElementAt(1).Allelies, p.ElementAt(2).Allelies });
                                if (v.Item1.Count > 0 || v1.Item1.Count > 0)
                                    sb.Append($"Аллели ребенка в локусе {p.Select(n => n.Name)} не могут полностью совпадать с аллелями родителя.");
                                Debug.WriteLine(sb.ToString());
                            }
                            break;
                        case Type.r_child_child_alleged_alleged:
                        case Type.r_child_child_known_alleged:
                            {
                                parent.Add(p.ElementAt(2));
                                parent.Add(p.ElementAt(3));
                                if (Locus.IsGM(parent[0].Allelies) || Locus.IsGM(parent[1].Allelies))
                                    sb.Append($"Родители в локусе {p.Select(n => n.Name)} должены быть гетерозиготены.");

                                var v = Locus.GetEqualDiffLocusEx(parent[0].Allelies, new List<IList<Allele>> { p.ElementAt(0).Allelies, p.ElementAt(1).Allelies });
                                var v1 = Locus.GetEqualDiffLocusEx(parent[1].Allelies, new List<IList<Allele>> { p.ElementAt(0).Allelies, p.ElementAt(1).Allelies });
                                if (v.Item1.Count > 0 || v1.Item1.Count > 0)
                                    sb.Append($"Аллели ребенка в локусе {p.Select(n => n.Name)} не могут полностью совпадать с аллелями родителя.");
                                Debug.WriteLine(sb.ToString());
                            }
                            break;
                        default:
                            break;
                    }
                }

            }

            return sb.ToString();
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
        }

        public static class Type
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
            public const string r_checked_person_allaged_progenitor = "r_checked_person_allaged_progenitor ";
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

    }
}
