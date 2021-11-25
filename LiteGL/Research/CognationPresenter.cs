using LiteGL.CommonSet;
using LiteGL.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using static LiteGL.Handlers.BuilderComparer;

namespace LiteGL.Research
{
    /// <summary>
    /// Данные для отображения одной записи из расчета родства 
    /// </summary>
    public class CognationPresenter
    {
        #region Properties

        public static NC Method { get; private set; } = NC.direct;

        /// <summary>
        /// Имя ребенка
        /// </summary>
        public Profile ChildProfile { get; private set; }
        /// <summary>
        /// Имя первого родителя
        /// </summary>
        public Profile FirstProfile { get; private set; }
        /// <summary>
        /// Имя второго родителя
        /// </summary>
        public Profile SecondProfile { get; private set; }
        /// <summary>
        /// Наименование локуса
        /// </summary>
        public string LocusName { get; set; }

        /// <summary>
        /// Аллелеи ребенка
        /// </summary>
        private List<ComparePresenter.Allele> _Child;
        public List<ComparePresenter.Allele> Child
        {
            get => _Child?.OrderBy(n => n.Ord).ToList();
            private set { _Child = value; }
        }

        /// <summary>
        /// Аллели первого родителя
        /// </summary>
        private List<ComparePresenter.Allele> _FirstParents;
        public List<ComparePresenter.Allele> FirstParents
        {
            get => _FirstParents?.OrderBy(n => n.Ord).ToList();
            private set { _FirstParents = value; }
        }

        /// <summary>
        /// Аллели второго родителя
        /// </summary>
        private List<ComparePresenter.Allele> _SecondParents;
        public List<ComparePresenter.Allele> SecondParents
        {
            get => _SecondParents?.OrderBy(n => n.Ord).ToList();
            private set { _SecondParents = value; }
        }

        /// <summary>
        /// Частоты аллелей ребенка для выгрузки в Word в формате rtf с заголовком документа
        /// </summary>
        public string FreqEqualAllelies { get => $"{RtfExcelOut.Header(OutFormat.Rtf)}{FreqEqualAlleliesWH}"; set { FreqEqualAlleliesWH = value; } }

        /// <summary>
        /// Частоты аллелей ребенка для выгрузки в Word, в формаете rtf без заголовка документа
        /// </summary>
        public string FreqEqualAlleliesWH { get; private set; }

        /// <summary>
        /// Частоты аллелей ребенка для выгрузки в Excel
        /// </summary>
        public string FreqEqualAlleliesE { get; set; }

        /// <summary>
        /// Формула прямой гипотезы для выгрузки в Word с заголовком документа
        /// </summary>
        public string DirectF { get => $"{RtfExcelOut.Header(OutFormat.Rtf)}{DirectFWH}"; set { DirectFWH = value; } }

        /// <summary>
        /// Формула прямой гипотезы для выгрузки в Word без загловка документа
        /// </summary>
        public string DirectFWH { get; private set; }

        /// <summary>
        /// Формула прямой гипотезы для выгрузки в Excel
        /// </summary>
        public string DirectFE { get; set; }

        /// <summary>
        /// Результат прямой гипотезы
        /// </summary>
        public double DirectR { get; set; }

        /// <summary>
        /// Результат 1 / Прямая гипотеза
        /// </summary>
        public double DirectRR { get; set; }

        /// <summary>
        /// Показывает, является ли запись последней в наборе
        /// </summary>
        public bool IsLast { get; set; } = false;

        /// <summary>
        /// Показывает отображать ли 1/итого в строке
        /// </summary>
        public Visibility IsRsum { get; set; } = Visibility.Collapsed;

        /// <summary>
        /// Показывает, что расчет не был произведен и BlendPresenter в поле Reason содержит объяснение причины
        /// </summary>
        public static bool ShowReason { get; set; } = false;

        /// <summary>
        /// Причина, по которой расчет не был произведен
        /// </summary>
        public static string Reason { get; set; }

        /// <summary>
        /// Очищает поля ShowReason и Reason
        /// </summary>
        public static void ReasonClear()
        {
            ShowReason = false;
            Reason = String.Empty;
        }

        /// <summary>
        /// Показывает, что при расчете было выпущено некоторое количество локусов
        /// </summary>
        public static bool IsExcludeLocus { get; set; } = false;

        /// <summary>
        /// Строка содержит список исключенных из расчета локусов
        /// </summary>
        public static string ExcludedLocuses { get; set; }

        /// <summary>
        /// Очищает поля IsExcludeLocus и ExcludedLocuses
        /// </summary>
        public static void ExcludeLocusesClear()
        {
            IsExcludeLocus = false;
            ExcludedLocuses = String.Empty;
        }

        /// <summary>
        /// Вызывается форма отображающая предупреждение о несовпавших локусах и устанавливаются сообщения
        /// </summary>
        /// <param name="message"></param>
        public static void ShowExcludeLocuses(string message, bool isShow = true)
        {
            if (isShow)
                MessageBox.Show(
                    $"{Common.Res.CognationWindow_LocusMismatchText}\n\r{message}",
                    Common.Res.CognationWindow_LocusMismatch,
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

            IsExcludeLocus = true;
            ExcludedLocuses = message;

        }

        #endregion

        /// <summary>
        /// Расчет родства
        /// </summary>
        /// <param name="child">Профиль ребенка</param>
        /// <param name="parent">Профиль превого родителя</param>
        /// <param name="parent1">Профиль второго родителя</param>
        /// <param name="isKnown">True, если первый родитель известен</param>
        public static List<CognationPresenter> Presenter { get; set; } = new List<CognationPresenter>();
        public static List<CognationPresenter> Build(Profile _child, Profile _first = null, Profile _second = null, bool isKnown = false, bool isShow = true)
        {

            if (_child == null)
            {
                ShowReason = true;
                ExcludeLocusesClear();
                Reason = Common.Res.CognationWindow_Reason1;
                Presenter.Clear();
                return Presenter;
            }

            // Для расчета используем копии профилей 
            Profile child = new Profile(_child);
            Profile first = _first ==  null ? null :  new Profile(_first);
            Profile second = _second ==  null ? null : new Profile(_second);

            if (Common.Settings.Pmin)
                CorrectData.Pmin(new List<Profile> { child, first, second });

            Presenter.Clear();
            ReasonClear();
            ExcludeLocusesClear();


            Method = getMethod(isKnown, first, second);

            IEnumerable<Locus> locuses = getLocuses(Method, child, first, second, isShow).LocusOrderEx();
            foreach (var item in locuses)
            {
                CognationPresenter cp = new CognationPresenter
                {
                    ChildProfile = child,
                    FirstProfile = first,
                    SecondProfile = second,
                    LocusName = item.Name,
                    Child = child?.Locuses?.Where(n => n.Name == item.Name).SelectMany(n => n.Allelies).Select(n => new ComparePresenter.Allele(n.Name, n.Freq, n.Ord)).ToList() ?? new List<ComparePresenter.Allele>(),
                    FirstParents = first?.Locuses?.Where(n => n.Name == item.Name).SelectMany(n => n.Allelies).Select(n => new ComparePresenter.Allele(n.Name, n.Freq, n.Ord)).ToList() ?? new List<ComparePresenter.Allele>(),
                    SecondParents = second?.Locuses?.Where(n => n.Name == item.Name).SelectMany(n => n.Allelies).Select(n => new ComparePresenter.Allele(n.Name, n.Freq, n.Ord)).ToList() ?? new List<ComparePresenter.Allele>()
                };

                // Получаем совпавшие аллели
                var q = from a in cp.Child.Concat(cp.FirstParents).Concat(cp.SecondParents)
                        group a by a.Name into ga
                        where ga.Count() > 1
                        select new ComparePresenter.Allele
                        {
                            Name = ga.Key,
                            Ord = ga.Select(n => n.Ord).FirstOrDefault(),
                            Freq = ga.Select(n => n.Freq).FirstOrDefault()
                        };

                // Вычисляем значения 
                cp.calculation(Method);

                foreach (var s in q)
                {
                    if (cp.Child.Where(n => n.Name == s.Name).Count() > 0)
                        cp.Child.Where(n => n.Name == s.Name).First().IsUnique = false;

                    if (cp.FirstParents.Where(n => n.Name == s.Name).Count() > 0)
                        cp.FirstParents.Where(n => n.Name == s.Name).First().IsUnique = false;

                    if (cp.SecondParents.Where(n => n.Name == s.Name).Count() > 0)
                        cp.SecondParents.Where(n => n.Name == s.Name).First().IsUnique = false;
                }

                Presenter.Add(cp);
            }

            if (Presenter.Count > 0)
                Presenter.Add(new CognationPresenter
                {
                    LocusName = Common.Res.CompareWindow_Total,
                    DirectR = Presenter.Select(n => n.DirectR).Aggregate((n, next) => n * next),
                    DirectRR = 1 / Presenter.Select(n => n.DirectR).Aggregate((n, next) => n * next),
                    IsLast = true,
                    IsRsum = Visibility.Visible
                });
            return Presenter;
        }

        #region Helper

        // Получаем список локусов
        private static IEnumerable<Locus> getLocuses(NC name, Profile child, Profile first, Profile second, bool isShow = true)
        {

            IEnumerable<Locus> commonLocus = child.Locuses.Where(n => n.AllowCalc).Where(n => n.Allelies.Count() > 0);
            foreach (var item in new List<Profile> { first, second })
            {
                if (item == null || item.Locuses == null)
                    continue;
                else
                    commonLocus = commonLocus.Intersect(item.Locuses.Where(n => n.AllowCalc).Where(n => n.Allelies.Count() > 0), new LocusIdNameComparer());
            }

            var cl = child?.Locuses.Intersect(commonLocus, new LocusIdNameComparer());
            var fl = first?.Locuses.Intersect(commonLocus, new LocusIdNameComparer());
            var sl = second?.Locuses.Intersect(commonLocus, new LocusIdNameComparer());

            var ca = cl?.SelectMany(n => n.Allelies);
            var fa = fl?.SelectMany(n => n.Allelies);
            var sa = sl?.SelectMany(n => n.Allelies);

            IEnumerable<Locus> locuses;
            switch (name)
            {
                case NC.direct:
                    locuses = cl;
                    break;
                case NC.cognition_s:
                    // Получаем только те локусы для которых есть общие аллели
                    var q = ca.Intersect(fa, new AlleleIdNameComparer());

                    locuses = from l in cl
                              where q.Select(n => n.LocusId).Contains(l.Id)
                              select l;

                    if (locuses.Count() != cl.Count())
                        ShowExcludeLocuses(cl.Except(locuses, new LocusIdNameComparer()).LocusOrderEx().Select(n => n.Name)
                            .Aggregate(String.Empty, (n, next) => n == String.Empty ? next : n + ", " + next), isShow);
                    break;
                case NC.cognition_ss:
                case NC.cognition_ks:
                    // Получаем общие локусы с первым родителем
                    var q1 = ca.Intersect(fa, new AlleleIdNameComparer());
                    var l1 = from l in child.Locuses
                             where q1.Select(n => n.LocusId).Contains(l.Id)
                             select l;

                    // Получаем общие локусы со второым родителем
                    var q2 = ca.Intersect(sa, new AlleleIdNameComparer());
                    var l2 = from l in child.Locuses
                             where q2.Select(n => n.LocusId).Contains(l.Id)
                             select l;

                    // Получаем локусы ребенка в которых есть аллели не присутствующие у обоих родителей
                    var q3 = ca.Except((q1.Union(q2, new AlleleIdNameComparer())), new AlleleIdNameComparer());
                    var l3 = from l in child.Locuses
                             where q3.Select(n => n.LocusId).Contains(l.Id)
                             select l;

                    // Если аллели первого родителя не содержаться в локусе ребенка
                    if (cl.Count() != l1.Count())
                    {
                        locuses = cl.Intersect(l1, new LocusIdNameComparer());
                        ShowExcludeLocuses(cl.Except(locuses, new LocusIdNameComparer()).LocusOrderEx().Select(n => n.Name)
                                .Aggregate(String.Empty, (n, next) => n == String.Empty ? next : n + ", " + next), isShow);
                    }
                    // Если аллели второго родителя не содержаться в локусе ребенка
                    else if (cl.Count() != l2.Count())
                    {
                        locuses = cl.Intersect(l2, new LocusIdNameComparer());
                        ShowExcludeLocuses(cl.Except(locuses, new LocusIdNameComparer()).LocusOrderEx().Select(n => n.Name)
                                .Aggregate(String.Empty, (n, next) => n == String.Empty ? next : n + ", " + next), isShow);
                    }
                    // Если аллели ребенка не содержаться в локусе родителей
                    else if (l3.Count() != 0)
                    {
                        locuses = cl.Except(l3, new LocusIdNameComparer());
                        ShowExcludeLocuses(l3.LocusOrderEx().Select(n => n.Name)
                                .Aggregate(String.Empty, (n, next) => n == String.Empty ? next : n + ", " + next), isShow);
                    }
                    else
                        locuses = cl;
                    break;
                default:
                    locuses = cl;
                    break;
            }
            return locuses.Distinct(new LocusIdNameComparer());
        }

        // Получаем метод расчета
        private static NC getMethod(bool isKnown, Profile parent1, Profile parent2)
        {
            // Выбран только Р1 => расчет по «ребенок - предполагаемый родитель
            if (parent1 != null && parent2 == null)
                return NC.cognition_s;

            // Выбран Р1 и Р2 => расчет по «ребенок - два предполагаемых родителя»
            if (parent1 != null && parent2 != null && isKnown == false)
                return NC.cognition_ss;

            // выбран Р1 (с галкой в «известный») и Р2 => расчет по «ребенок - известный и предполагаемый родитель»
            if (parent1 != null && parent2 != null && isKnown)
                return NC.cognition_ks;

            // Выбран только ребенок => прямая идентификация
            return NC.direct;
        }

        // Вычисления
        private void calculation(NC name)
        {
            switch (name)
            {
                case NC.direct:
                    calcDirection();
                    break;
                case NC.cognition_s:
                    calcChildAllegedParent();
                    break;
                case NC.cognition_ss:
                    calcTwoProspectiveParents();
                    break;
                case NC.cognition_ks:
                    calcOneKnownOnePresumed();
                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// Выбран только ребенок
        /// </summary>
        private void calcDirection()
        {
            /*  N   |   Ребенок |  Формула 
                1   |   aa      |   pa*pa     
                2   |   ab      |  2*pa*pb
            */
            if (Child.Count() == 1) // Гомозиготный локус
            {
                DirectF = RtfExcelOut.DIR(Child[0], null, OutFormat.Rtf);
                DirectFE = RtfExcelOut.DIR(Child[0], null, OutFormat.Excel);
                DirectR = Child[0].Freq * Child[0].Freq;
            }
            else // Гетерозиготный локус
            {
                DirectF = RtfExcelOut.DIR(Child[0], Child[1], OutFormat.Rtf);
                DirectFE = RtfExcelOut.DIR(Child[0], Child[1], OutFormat.Excel);
                DirectR = 2 * Child[0].Freq * Child[1].Freq;
            }

            FreqEqualAllelies = RtfExcelOut.Freq(Child.ToArray(), OutFormat.Rtf);
            FreqEqualAlleliesE = RtfExcelOut.Freq(Child.ToArray(), OutFormat.Excel);
        }

        /// <summary>
        /// Ребенок и один предполагаемый родитель
        /// </summary>
        private void calcChildAllegedParent()
        {
            /*  
                N   |   Ребенок(C)  |   Родитель(R) |   Формула прямая  |   Формула обратная
                1   |   aa          |   aa(ab)      |   pa*(2 – pa)     |   (pa*(2 – pa))^2
                2   |   ab          |   ab          | (pa+pb)*(2-pa+pb) |   2pa*(2 - pa)*pb(2-pb)-2pa*pb*2pa*pb
            */
            int c_count = Child.Count();
            int p_count = FirstParents.Count();

            // Ребенок гомозиготен => 1
            if (c_count == 1)
            {
                // Прямая гипотеза
                DirectF = RtfExcelOut.CAP(Child[0], null, OutFormat.Rtf);
                DirectFE = RtfExcelOut.CAP(Child[0], null, OutFormat.Excel);
                DirectR = Child[0].Freq * (2 - Child[0].Freq);

                // Частоты аллелей ребенка
                FreqEqualAllelies = RtfExcelOut.Freq(new ComparePresenter.Allele[] { Child[0] }, OutFormat.Rtf);
                FreqEqualAlleliesE = RtfExcelOut.Freq(new ComparePresenter.Allele[] { Child[0] }, OutFormat.Excel);

                return;
            }

            // Ребенок гетерозиготен => 2
            if (c_count > 1)
            {
                DirectF = RtfExcelOut.CAP(Child[0], Child[1], OutFormat.Rtf);
                DirectFE = RtfExcelOut.CAP(Child[0], Child[1], OutFormat.Excel);
                DirectR = (Child[0].Freq + Child[1].Freq) * (2 - (Child[0].Freq + Child[1].Freq));

                // Частоты аллелей ребенка
                FreqEqualAllelies = RtfExcelOut.Freq(new ComparePresenter.Allele[] { Child[0], Child[1] }, OutFormat.Rtf);
                FreqEqualAlleliesE = RtfExcelOut.Freq(new ComparePresenter.Allele[] { Child[0], Child[1] }, OutFormat.Excel);
            }
        }

        /// <summary>
        /// Ребенок и два предполагаемых родителя
        /// </summary>
        private void calcTwoProspectiveParents()
        {
            /*  
                N   |   Ребенок(C)  |   Родитель 1  |   Родитель 2  |   Формула прямая  |   Формула обратная
                1   |   aa          |   an          |   an          |       1           |   (pa*(2 – pa))^2
                2   |   ab          |   an          |   bn          |       1           |   2pa*(2 - pa)*pb(2-pb)-2pa*pb*2pa*pb
            */

            int c_count = Child.Count();
            int p1_count = FirstParents.Count();
            int p2_count = SecondParents.Count();

            // Ребенок гомозиготен => 1
            if (c_count == 1)
            {
                DirectF = RtfExcelOut.TPP(Child[0], null, OutFormat.Rtf);
                DirectFE = RtfExcelOut.TPP(Child[0], null, OutFormat.Excel);
                DirectR = Math.Pow(Child[0].Freq * (2 - Child[0].Freq), 2);

                // Частоты аллелей ребенка
                FreqEqualAllelies = RtfExcelOut.Freq(new ComparePresenter.Allele[] { Child[0] }, OutFormat.Rtf);
                FreqEqualAlleliesE = RtfExcelOut.Freq(new ComparePresenter.Allele[] { Child[0] }, OutFormat.Excel);
            }
            else
            {
                DirectF = RtfExcelOut.TPP(Child[0], Child[1], OutFormat.Rtf);
                DirectFE = RtfExcelOut.TPP(Child[0], Child[1], OutFormat.Excel);
                DirectR = 2 * Child[0].Freq * (2 - Child[0].Freq) * Child[1].Freq * (2 - Child[1].Freq) -
                          2 * Child[0].Freq * Child[1].Freq * 2 * Child[0].Freq * Child[1].Freq;

                // Частоты аллелей ребенка
                FreqEqualAllelies = RtfExcelOut.Freq(new ComparePresenter.Allele[] { Child[0], Child[1] }, OutFormat.Rtf);
                FreqEqualAlleliesE = RtfExcelOut.Freq(new ComparePresenter.Allele[] { Child[0], Child[1] }, OutFormat.Excel);
            }

        }

        /// <summary>
        /// Один известный и один предполагаемый родитель
        /// </summary>
        private void calcOneKnownOnePresumed()
        {
            /*  
                N   |   Ребенок(C)  |   Известный   |Предполагаемый |   Формула прямая  |   Формула обратная
                1   |   aa          |   an          |   an          |       1           |   pa(2 – pa)
                2   |   ab          |   an(n!=b)    |   bn          |       1           |   pb(2 – pb)
                3   |   ab          |   ab          |   an(bn)      |       1           |   (pa + pb) * (2 – (pa + pb))
            */

            int c_count = Child.Count();
            int p1_count = FirstParents.Count();
            int p2_count = SecondParents.Count();

            // Ребенок гомозиготен => 1
            if (c_count == 1)
            {
                DirectF = RtfExcelOut.OKOP(Child[0], null, OutFormat.Rtf);
                DirectFE = RtfExcelOut.OKOP(Child[0], null, OutFormat.Excel);
                DirectR = Child[0].Freq * (2 - Child[0].Freq);

                // Частоты аллелей ребенка 
                FreqEqualAllelies = RtfExcelOut.Freq(new ComparePresenter.Allele[] { Child[0] }, OutFormat.Rtf);
                FreqEqualAlleliesE = RtfExcelOut.Freq(new ComparePresenter.Allele[] { Child[0] }, OutFormat.Excel);
            }
            else
            {
                var a = Child.Except(FirstParents);
                if (a.Count() == 1)
                {
                    ComparePresenter.Allele a1 = a.FirstOrDefault() as ComparePresenter.Allele;

                    //Если совпадение с известным родителем по одному аллелю, то вычисляем по аллелю второго родителя
                    DirectF = RtfExcelOut.OKOP(a1, null, OutFormat.Rtf);
                    DirectFE = RtfExcelOut.OKOP(a1, null, OutFormat.Excel);
                    DirectR = a1.Freq * (2 - a1.Freq);
                }
                else
                {
                    DirectF = RtfExcelOut.OKOP(Child[0], Child[1], OutFormat.Rtf);
                    DirectFE = RtfExcelOut.OKOP(Child[0], Child[1], OutFormat.Excel);
                    DirectR = (Child[0].Freq + Child[1].Freq) * (2 - (Child[0].Freq + Child[1].Freq));
                }

                // Частоты аллелей ребенка
                FreqEqualAllelies = RtfExcelOut.Freq(new ComparePresenter.Allele[] { Child[0], Child[1] }, OutFormat.Rtf);
                FreqEqualAlleliesE = RtfExcelOut.Freq(new ComparePresenter.Allele[] { Child[0], Child[1] }, OutFormat.Excel);
            }
        }

        #endregion

    }
}