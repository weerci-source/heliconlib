using hc = LiteGL.Core.Extensions;
using LiteGL.CommonSet;
using LiteGL.Compute;
using LiteGL.Converters;
using LiteGL.Model;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace Relative
{
    public static class RC
    {
        #region Have

        /// <summary>
        /// Определяет, включает ли каждый элемент набора локусов, выбранную аллель
        /// </summary>
        /// <param name="als">Набор локусов</param>
        /// <param name="a">Выбранная аллель</param>
        /// <returns>True - если в каждом элементе из заданного набора присуствует аллель a, false - в обратном случае</returns>
        public static bool HaveAll_A(List<List<Allele>> als, Allele a)
        {
            foreach (var item in als)
                if (!item.Contains(a, new AlleleIdNameComparer()))
                    return false;

            return true;
        }

        /// <summary>
        /// Определяет, включает ли локус хотя бы одну из переданных аллелей
        /// </summary>
        /// <param name="a">Список аллелей для проверки принадлежности их локусу</param>
        /// <param name="la">Список аллелей локуса</param>
        /// <returns>True - если локус включает в себя переданные аллели, false - если не включает</returns>
        public static bool HaveAnyAllelies(List<Allele> a, List<Allele> la)
        {
            return a.Intersect(la, new AlleleIdNameComparer()).Any();
        }

        /// <summary>
        /// Проверяет, содержит ли локус указанную аллель
        /// </summary>
        /// <param name="locus">Локус, у которогоо проверяется наличие аллели</param>
        /// <param name="a">Аллель, наличие которой надо проверить у локуса</param>
        /// <returns>True - если аллель присутствует в локусе, false - в обратном случае</returns>
        public static bool NotHave(List<Allele> locus, Allele a)
        {
            return !locus.Contains(a, new AlleleIdNameComparer());
        }

        /// <summary>
        /// Переданный набор локусов делит на гомозиготные и гетерозиготные, первые сохраняет в Item1, вторые в Item2
        /// </summary>
        /// <param name="list">Список локусов</param>
        /// <returns>Item1 - список гомозиготных локусов, Item2 - список гетерозиготных локусов</returns>
        public static Tuple<List<List<Allele>>, List<List<Allele>>> HaveGM(List<List<Allele>> list)
        {
            Tuple<List<List<Allele>>, List<List<Allele>>> res = Tuple.Create(new List<List<Allele>>(), new List<List<Allele>>());

            foreach (var item in list)
            {
                if (IsGM(item))
                    res.Item1.Add(item);
                else
                    res.Item2.Add(item);
            }

            return res;
        }

        /// <summary>
        /// Расчет не возможен, возвращается пустая строка, помченная как мутированная
        /// </summary>
        /// <param name="row"></param>
        public static void DirectZero(ComputeRow row)
        {
            row.DirectFormula = "-";
            row.DirectResult = 1;
            row.ReversFormula = "-";
            row.ReversResult = 1;
            row.IsMutant = true;
        }

        /// <summary>
        /// Определяет, включает ли локус все из переданных аллелей
        /// </summary>
        /// <param name="a">Список аллелей для проверки принадлежности их локусу</param>
        /// <param name="la">Список аллелей локуса</param>
        /// <returns>True - если локус включает в себя переданные аллели, false - если не включает</returns>
        public static bool Have_AandB(List<Allele> la, Allele a, Allele b)
        {
            return la.Contains(a, new AlleleIdNameComparer()) && la.Contains(b, new AlleleIdNameComparer());
        }

        #endregion

        /// <summary>
        /// Находит локусы, в которые входит указанная аллель.
        /// </summary>
        /// <param name="a">Аллель, чье вхождение в локусы нужно определить</param>
        /// <param name="l">Набор локусов, для которых определяется вхождение аллели</param>
        /// <returns>Item1 - список локусов содержащих аллель, Item2 - список локусов, в которые аллель не входит</returns>
        public static Tuple<List<List<Allele>>, List<List<Allele>>> GetIncludedAllele(Allele a, List<List<Allele>> ls)
        {
            Tuple<List<List<Allele>>, List<List<Allele>>> res = Tuple.Create(new List<List<Allele>>(), new List<List<Allele>>());
            foreach (var item in ls)
            {
                if (item.Contains(a, new AlleleIdNameComparer()))
                    res.Item1.Add(item);
                else
                    res.Item2.Add(item);
            }
            return res;
        }

        /// <summary>
        /// Группирует переданные аллели и возвращает аллели с количеством их вхождений в группу
        /// </summary>
        /// <param name="alleles">Список аллелей</param>
        /// <returns>Список из кортежей: Item1 - аллель, Item2 - количество ее вхождений в набор. Кортеж сортируется по количеству вхождений</returns>
        public static List<Tuple<Allele, int>> GroupAllele(List<Allele> alleles)
        {
            return alleles.GroupBy(n => n, new AlleleIdNameComparer()).Select(n => Tuple.Create(n.Key, n.Count())).OrderByDescending(n => n.Item2).ToList();
        }

        /// <summary>
        /// Показывает является ли локус гомозиготным
        /// </summary>
        /// <param name="l">Локус о котором нужно знать - гомозиготен ли он</param>
        /// <returns>True - если локус гомозиготен, false - если локус гетерозиготен или является смесью</returns>
        public static bool IsGM(List<Allele> l)
        {
            return l.Count == 1;
        }

        /// <summary>
        /// Если локус гомозиготен и имеет аллель а
        /// </summary>
        /// <param name="l"></param>
        /// <param name="a"></param>
        /// <returns></returns>
        public static bool IsGM_A(List<Allele> l, Allele a)
        {
            return l.Count == 1 && l.Contains(a, new AlleleIdNameComparer());
        }

        /// <summary>
        /// Определяет, является ли локус гомозиготным и отсутствие в нем переданной аллели
        /// </summary>
        /// <param name="l">Локус</param>
        /// <param name="a">Аллель</param>
        /// <returns>True - если локус гомозиготен и не содержит аллель а, false - в обратном слчае</returns>
        public static bool IsGM_NA(List<Allele> l, Allele a)
        {
            return l.Count == 1 && !l.Contains(a, new AlleleIdNameComparer());
        }

        /// <summary>
        /// Определяет, является ли локус гомозиготным
        /// </summary>
        /// <param name="l">Локус, для которого определяется гомозиготность</param>
        /// <returns>Возвращает 1 - если гомозиготен, 0 - если гетерозиготен</returns>
        public static int IsIntGM(List<Allele> l)
        {
            return l.Count == 1 ? 1 : 0;
        }

        /// <summary>
        /// Проверяет на совпадение (по количеству, по идентификату и по имени) аллели переданных локусов. Порядок аллелей в локусах не важен
        /// </summary>
        /// <param name="list">Список локусов, в которых проверяются аллели</param>
        /// <returns>True - если аллели в локусах совпадают (по Id, Name и по количеству), false - в обратном случае</returns>
        public static bool IsEqualAllele(List<List<Allele>> list)
        {
            if (list == null)
                return false;

            if (list.Count == 1)
                return true;

            for (int i = 1; i < list.Count; i++)
                if (!list[0].AlleleOrder().SequenceEqual(list[i].AlleleOrder(), new AlleleLocusIdNameComparer()))
                    return false;

            return true;
        }

        /// <summary>
        /// Сравнивает заданный локус с массивом переданных локусов
        /// В Item1 сохраняются совпавшие локусы, в Item2 - не совпавшие
        /// </summary>
        /// <param name="known">Локус, с которым сравнивается массив</param>
        /// <param name="other">Массив локусов, который сравнивается с локусом</param>
        /// <returns>Item1 - совпавшие локусы, Item2 - не совпавшие локусы</returns>
        public static Tuple<List<Locus>, List<Locus>> GetEqualDiffLocus(Locus known, List<Locus> other)
        {
            var res = Tuple.Create(new List<Locus>(), new List<Locus>());
            var k = known.Allelies.AlleleOrder();
            foreach (var item in other)
                if (k.SequenceEqual(item.Allelies.AlleleOrder(), new AlleleLocusIdNameComparer()))
                    res.Item1.Add(item);
                else
                    res.Item2.Add(item);
            return res;
        }

        /// <summary>
        /// Сравнивает заданный локус с массивом переданных локусов
        /// В Item1 сохраняются совпавшие локусы, в Item2 - не совпавшие
        /// </summary>
        /// <param name="known">Локус, с которым сравнивается массив</param>
        /// <param name="other">Массив локусов, который сравнивается с локусом</param>
        /// <returns>Item1 - совпавшие локусы, Item2 - не совпавшие локусы</returns>
        public static Tuple<List<List<Allele>>, List<List<Allele>>> GetEqualDiffLocusEx(List<Allele> known, List<List<Allele>> other)
        {
            var res = Tuple.Create(new List<List<Allele>>(), new List<List<Allele>>());
            var k = known.AlleleOrder();
            foreach (List<Allele> item in other)
                if (k.SequenceEqual(item.AlleleOrder(), new AlleleLocusIdNameComparer()))
                    res.Item1.Add(item);
                else
                    res.Item2.Add(item);
            return res;
        }

        /// <summary>
        /// Сравнивает три переданных локуса на совпадение аллелей
        /// </summary>
        /// <param name="l1">Первый локус</param>
        /// <param name="l2">Второй локус</param>
        /// <param name="l3">Третий локус</param>
        /// <returns>item1 - содержит совпавшие аллели, item2 - не совпавшие аллели</returns>
        public static Tuple<List<Locus>, List<Locus>> GetEqualDiffAllele(Locus l1, Locus l2, Locus l3)
        {
            Tuple<List<Locus>, List<Locus>> res = Tuple.Create(new List<Locus>(), new List<Locus>());
            IEnumerable<Allele> e1 = l1.Allelies.AlleleOrder();
            IEnumerable<Allele> e2 = l2.Allelies.AlleleOrder();
            IEnumerable<Allele> e3 = l3.Allelies.AlleleOrder();

            if (e1.SequenceEqual(e2, new AlleleLocusIdNameComparer()))
            {
                res.Item1.Add(l1);
                res.Item1.Add(l2);
                if (e2.SequenceEqual(e3, new AlleleLocusIdNameComparer()))
                    res.Item1.Add(l3);
                else
                    res.Item2.Add(l3);
            }
            else if (e1.SequenceEqual(e3, new AlleleLocusIdNameComparer()))
            {
                res.Item1.Add(l1);
                res.Item1.Add(l3);
                if (e2.SequenceEqual(e3, new AlleleLocusIdNameComparer()))
                    res.Item1.Add(l2);
                else
                    res.Item2.Add(l2);
            }
            else if (e2.SequenceEqual(e3, new AlleleLocusIdNameComparer()))
            {
                res.Item1.Add(l2);
                res.Item1.Add(l3);
                res.Item2.Add(l1);
            }
            else
            {
                res.Item2.Add(l1);
                res.Item2.Add(l2);
                res.Item2.Add(l3);
            }

            return res;
        }

        /// <summary>
        /// Возвращает разницу между множествами в порядке сортировки
        /// </summary>
        /// <param name="a1"></param>
        /// <param name="a2"></param>
        /// <returns></returns>
        public static List<Allele> DiffAllelies(IEnumerable<Allele> a1, IEnumerable<Allele> a2)
        {
            IEnumerable<Allele> intr = a1.Intersect(a2, new AlleleIdNameComparer());
            return a1.Union(a2).Except(intr, new AlleleIdNameComparer()).AlleleOrder().ToList();
        }

        /// <summary>
        /// Возвращает список совпадающих аллелей локусов в порядке сортировки
        /// </summary>
        /// <param name="a1">Аллели первого локуса</param>
        /// <param name="a2">Аллели второго локуса</param>
        /// <returns>Список совпадающих аллелей</returns>
        public static List<Allele> CommonAllelies(IEnumerable<Allele> a1, IEnumerable<Allele> a2)
        {
            return a1.Intersect(a2, new AlleleIdNameComparer()).AlleleOrder().ToList();
        }

        /// <summary>
        /// Возвращает список всех аллелей всех переданных локусов в порядке сортировки по Ord, без дубликатов
        /// </summary>
        /// <param name="list">Аллели локусов</param>
        /// <returns>Список одинаковых аллелей</returns>
        public static List<Allele> AllAllelies(List<List<Allele>> list)
        {
            IEnumerable<Allele> res = list.ElementAt(0);
            for (int i = 1; i < list.Count; i++)
                res = res.Union(list[i], new AlleleIdNameComparer());

            return res.AlleleOrder().ToList();
        }

        /// <summary>
        /// Из аллелей from вычитает аллели to
        /// </summary>
        /// <param name="from">Набор аллелей из которых происходит вычитание</param>
        /// <param name="to">Набор аллелей, которые вычитаются</param>
        /// <returns>Набор аллелй from за исключением аллелей to</returns>
        public static List<Allele> MinusAllelies(List<List<Allele>> from, List<List<Allele>> to)
        {
            var toAll = to.SelectMany(n => n);
            var fromAll = from.SelectMany(n => n);
            return fromAll.Except(toAll, new AlleleIdNameComparer()).AlleleOrder().ToList();
        }

        /// <summary>
        /// Из локуса from вычитает локус to
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <returns></returns>
        public static List<Allele> MinusLocuses(List<Allele> from, List<Allele> to)
        {
            return from.Except(to, new AlleleIdNameComparer()).AlleleOrder().ToList();
        }

        /// <summary>
        /// Группирует переданные аллели и возвращает ту, у которой нет парной
        /// </summary>
        /// <param name="alleles">Список аллелей</param>
        /// <returns>Первая из непарных аллелей</returns>
        public static Allele GetUniqueAllele(IEnumerable<Allele> alleles)
        {
            return alleles.GroupBy(n => n, new AlleleIdNameComparer()).Single(n => n.Count() == 1).Key;
        }



        /// <summary>
        /// Определяет есть ли мутированные аллели у ребенка и родителей
        /// </summary>
        /// <param name="child">Локус ребенка</param>
        /// <param name="parents">Локусы родителей</param>
        /// <returns>Если находятся мутированные аллели, то возвращается локус ребенка и профили ребенка и родителя отмечаются как мутированные (через dependency property)</returns>
        public static List<Allele> HasMutCAs(Profile child, List<Profile> parents, Locus locus)
        {
            var ca = child.Locuses.FirstOrDefault(n => n.Id == locus.Id).Allelies.ToList();
            // Для одного ребенка и одного родителя локусы должны пересекаться, чтобы не иметь мутации
            if (parents.Count() == 1)
            {
                var pa = parents[0].Locuses.FirstOrDefault(n => n.Id == locus.Id).Allelies;
                var cpa = pa.Intersect(ca, new AlleleIdNameComparer());
                if (cpa.Count() > 0)
                    return new List<Allele>();
                else
                {
                    child.SetValue(hc.WpfExtensions.IsMutationProperty, true);
                    parents[0].SetValue(hc.WpfExtensions.IsMutationProperty, true);
                    return ca.ToList();
                }
            }

            foreach (Profile item in parents)
            {
                var pa = item.Locuses.FirstOrDefault(n => n.Id == locus.Id).Allelies;
                var v = ca.Intersect(pa, new AlleleIdNameComparer());
                if (v.Count() == 0)
                {
                    child.SetValue(hc.WpfExtensions.IsMutationProperty, true);
                    item.SetValue(hc.WpfExtensions.IsMutationProperty, true);
                    return ca.ToList();
                }
            }

            // Если у ребенка есть аллели, которых нет у обоих родителей - это мутированные аллели
            return RC.MinusAllelies(new List<List<Allele>> { ca }, new List<List<Allele>>(parents.SelectMany(n => n.Locuses).Select(n => n.Allelies.ToList())));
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
                        nL.SetValue(hc.WpfExtensions.LinkToProfileProperty, p);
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

                IEnumerable<Locus> GM = p.Where(n => RC.IsGM(n.Allelies.ToList()));
                // Если в профилях есть хотя бы один гомозиготный локус - общее количество различных аллелей от разных профилей не может быть более 3
                if (GM.Count() == 1 && cntAllele > 3)
                {
                    res.Add(string.Format(PluggersRes.error_locus_analitics_2, p.Key.Name, _getProfile(GM.ElementAt(0))));
                    Debug.WriteLine(res.LastOrDefault());
                    continue;
                }

                // Если в профилях есть хотя бы более одного гомозиготного локуса и они не совпадают - общее количество различных аллелей от разных профилей не может быть более 2
                if (GM.Count() == 2 && RC.CommonAllelies(GM.ElementAt(0).Allelies, GM.ElementAt(1).Allelies).Count() == 0 && cntAllele > 2)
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
                    if (RC.CommonAllelies(parent.Allelies, child.Allelies).Count() == 0)
                    {
                        list.Add(string.Format(PluggersRes.error_locus_analitics_8,
                            ((Profile)child.GetValue(hc.WpfExtensions.LinkToProfileProperty)).Name,
                            ((Profile)parent.GetValue(hc.WpfExtensions.LinkToProfileProperty)).Name,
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
                pa.ForEach(p => { p.SetValue(LiteGL.Converters.WpfExtensions.IsMatchedAlleleProperty, true); });
                if (pa.Count() > 0)
                    item.SetValue(LiteGL.Converters.WpfExtensions.IsMatchedAlleleProperty, true);
            }
        }

        private static string _getProfile(Locus locus)
        {
            if (locus.GetValue(hc.WpfExtensions.LinkToProfileProperty) is Profile p)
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
            // <summary>
            /// Проверяемое лицо, предполагаемый родитель и один предполагаемый брат (сестра) (LR) — [1] стр.94
            /// </summary>
            public const int CAS_ORD = 117;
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
                            if (RC.IsGM(parent[0].Allelies.ToList()))
                                res.Add(string.Format(PluggersRes.error_locus_analitics_4, p.Key.Name));

                            var v = RC.GetEqualDiffLocus(parent[0], new List<Locus> { p.ElementAt(0), p.ElementAt(1) });
                            if (v.Item1.Count > 0)
                                res.Add(string.Format(PluggersRes.error_locus_analitics_6,
                                    p.Key.Name,
                                    v.Item1.Select(n => ((Profile)n.GetValue(hc.WpfExtensions.LinkToProfileProperty)).Name).Aggregate((n, next) => $"'{n}' '{next}'"),
                                    ((Profile)parent[0].GetValue(hc.WpfExtensions.LinkToProfileProperty)).Name));
                            Debug.WriteLine(res.LastOrDefault());
                        }
                        break;
                    case TypeOfCompute.r_child_child_child_alleged:
                        {
                            parent.Add(p.ElementAt(3));
                            if (RC.IsGM(parent[0].Allelies.ToList()))
                                res.Add(string.Format(PluggersRes.error_locus_analitics_4, p.Key.Name));

                            var v = RC.GetEqualDiffLocus(parent[0], new List<Locus> { p.ElementAt(0), p.ElementAt(1), p.ElementAt(2) });
                            if (v.Item1.Count > 0)
                                res.Add(string.Format(PluggersRes.error_locus_analitics_6,
                                    p.Key.Name,
                                    v.Item1.Select(n => ((Profile)n.GetValue(hc.WpfExtensions.LinkToProfileProperty)).Name).Aggregate((n, next) => $"'{n}' '{next}'"),
                                    ((Profile)parent[0].GetValue(hc.WpfExtensions.LinkToProfileProperty)).Name));
                            Debug.WriteLine(res.LastOrDefault());
                        }
                        break;
                    case TypeOfCompute.r_child_child_child_known_alleged:
                    case TypeOfCompute.r_child_child_child_alleged_alleged:
                        {
                            parent.Add(p.ElementAt(3));
                            parent.Add(p.ElementAt(4));
                            if (RC.IsGM(parent[0].Allelies.ToList()) || RC.IsGM(parent[1].Allelies.ToList()))
                                res.Add(string.Format(PluggersRes.error_locus_analitics_5, p.Key.Name));

                            var v = RC.GetEqualDiffLocus(parent[0], new List<Locus> { p.ElementAt(0), p.ElementAt(1), p.ElementAt(2) });
                            var v1 = RC.GetEqualDiffLocus(parent[1], new List<Locus> { p.ElementAt(0), p.ElementAt(1), p.ElementAt(2) });
                            if (v.Item1.Count > 0)
                                res.Add(string.Format(PluggersRes.error_locus_analitics_6,
                                    p.Key.Name,
                                    v.Item1.Select(n => ((Profile)n.GetValue(hc.WpfExtensions.LinkToProfileProperty)).Name).Aggregate((n, next) => $"'{n}' '{next}'"),
                                    ((Profile)parent[0].GetValue(hc.WpfExtensions.LinkToProfileProperty)).Name));

                            if (v1.Item1.Count > 0)
                                res.Add(string.Format(PluggersRes.error_locus_analitics_6,
                                    p.Key.Name,
                                    v1.Item1.Select(n => ((Profile)n.GetValue(hc.WpfExtensions.LinkToProfileProperty)).Name).Aggregate((n, next) => $"'{n}' '{next}'"),
                                    ((Profile)parent[1].GetValue(hc.WpfExtensions.LinkToProfileProperty)).Name));
                            Debug.WriteLine(res.LastOrDefault());
                        }
                        break;
                    case TypeOfCompute.r_child_child_alleged_alleged:
                    case TypeOfCompute.r_child_child_known_alleged:
                        {
                            parent.Add(p.ElementAt(2));
                            parent.Add(p.ElementAt(3));
                            if (RC.IsGM(parent[0].Allelies.ToList()) || RC.IsGM(parent[1].Allelies.ToList()))
                                res.Add(string.Format(PluggersRes.error_locus_analitics_5, p.Key.Name));

                            var v = RC.GetEqualDiffLocus(parent[0], new List<Locus> { p.ElementAt(0), p.ElementAt(1) });
                            var v1 = RC.GetEqualDiffLocus(parent[1], new List<Locus> { p.ElementAt(0), p.ElementAt(1) });
                            if (v.Item1.Count > 0)
                                res.Add(string.Format(PluggersRes.error_locus_analitics_6,
                                    p.Key.Name,
                                    v.Item1.Select(n => ((Profile)n.GetValue(hc.WpfExtensions.LinkToProfileProperty)).Name).Aggregate((n, next) => $"{n} {next}"),
                                    ((Profile)parent[0].GetValue(hc.WpfExtensions.LinkToProfileProperty)).Name));
                            if (v1.Item1.Count > 0)
                                res.Add(string.Format(PluggersRes.error_locus_analitics_6,
                                    p.Key.Name,
                                    v1.Item1.Select(n => ((Profile)n.GetValue(hc.WpfExtensions.LinkToProfileProperty)).Name).Aggregate((n, next) => $"{n} {next}"),
                                    ((Profile)parent[1].GetValue(hc.WpfExtensions.LinkToProfileProperty)).Name));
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
