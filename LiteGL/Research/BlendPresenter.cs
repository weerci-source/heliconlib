
using LiteGL.CommonSet;
using LiteGL.Model;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using static LiteGL.Handlers.BuilderComparer;

namespace LiteGL.Research
{
    /// <summary>
    /// Представляет результаты рассчета в виде списка BlendPresenter, где каждый элемент списка
    /// трансформируется в строку отчета для GridView, Word или Excel
    /// </summary>
    public class BlendPresenter
    {
        /// <summary>
        /// Метод расчета
        /// </summary>
        public static NC Method { get; set; }

        #region Properties

        /// <summary>
        /// Профиль смеси
        /// </summary>
        public Profile BlendProfile { get; set; }
        /// <summary>
        /// Профиль первого лица
        /// </summary>
        public Profile FirstProfile { get; set; }
        /// <summary>
        /// Профиль второго лица
        /// </summary>
        public Profile SecondProfile { get; set; }
        /// <summary>
        /// Профиль третьего лица
        /// </summary>
        public Profile ThirdProfile { get; set; }
        /// <summary>
        /// Наименование локуса
        /// </summary>
        public string LocusName { get; set; }
        /// <summary>
        /// Аллелеи смеси
        /// </summary>
        private List<ComparePresenter.Allele> _Blend;
        public List<ComparePresenter.Allele> Blend
        {
            get => _Blend?.OrderBy(n => n.Ord).ToList();
            set { _Blend = value; }
        }
        /// <summary>
        /// Аллели известного лица
        /// </summary>
        private List<ComparePresenter.Allele> _FirstPerson;
        public List<ComparePresenter.Allele> FirstPerson
        {
            get => _FirstPerson?.OrderBy(n => n.Ord).ToList();
            set { _FirstPerson = value; }
        }
        /// <summary>
        /// Аллели второго предполагаемого лица
        /// </summary>
        private List<ComparePresenter.Allele> _SecondPerson;
        public List<ComparePresenter.Allele> SecondPerson
        {
            get => _SecondPerson?.OrderBy(n => n.Ord).ToList();
            set { _SecondPerson = value; }
        }
        /// <summary>
        /// Аллели третьего предполагаемого лица
        /// </summary>
        private List<ComparePresenter.Allele> _ThirdPerson;
        public List<ComparePresenter.Allele> ThirdPerson
        {
            get => _ThirdPerson?.OrderBy(n => n.Ord).ToList();
            set { _ThirdPerson = value; }
        }

        public string FreqEqualAllelies { get => $"{RtfExcelOut.Header(OutFormat.Rtf)}{FreqEqualAlleliesWH}"; set { FreqEqualAlleliesWH = value; } }

        /// <summary>
        /// Частоты смеси для выгрузки в Word, в формаете rtf без заголовка документа
        /// </summary>
        public string FreqEqualAlleliesWH { get; set; }

        /// <summary>
        /// Частоты смеси для выгрузки в Excel
        /// </summary>
        public string FreqEqualAlleliesE { get; set; }

        /// <summary>
        /// Формула прямой гипотезы для выгрузки в Word с заголовком документа
        /// </summary>ь
        public string DirectF { get => $"{RtfExcelOut.Header(OutFormat.Rtf)}{DirectFWH}"; set { DirectFWH = value; } }

        /// <summary>
        /// Формула прямой гипотезы для выгрузки в Word без загловка документа
        /// </summary>
        public string DirectFWH { get; set; }

        /// <summary>
        /// Формула прямой гипотезы для выгрузки в Excel
        /// </summary>
        public string DirectFE { get; set; }

        /// <summary>
        /// Результат прямой гипотезы
        /// </summary>
        public double DirectR { get; set; }

        /// <summary>
        /// 1 / Результат прямой гипотезы
        /// </summary>
        public double DirectRR { get; set; }

        /// <summary>
        /// Формула обратной гипотезы с заголовком документа
        /// </summary>
        public string ReverceF { get => $"{RtfExcelOut.Header(OutFormat.Rtf)}{ReverseFWH}"; set { ReverseFWH = value; } }

        /// <summary>
        /// Формула обратной гипотезы без загловка
        /// </summary>
        public string ReverseFWH { get; set; }

        /// <summary>
        /// Результат обратной гипотезы
        /// </summary>
        public double ReverceR { get; set; }

        /// <summary>
        /// 1 / Результат обратной гипотезы
        /// </summary>
        public double ReverceRR { get; set; }

        /// <summary>
        /// Результат отношения правдоподобия (прямая гипотеза к обратной)
        /// </summary>
        public double ReverceLR { get; set; }

        /// <summary>
        /// 1 / Результат отношения правдоподобия (прямая гипотеза к обратной)
        /// </summary>
        public double ReverceLRR { get; set; }

        /// <summary>
        /// Показывает, является ли запись последней в наборе
        /// </summary>
        public PresenterType PresenterType { get; set; }

        /// <summary>
        /// Показывает, что расчет проводиться обратной гипотезой
        /// </summary>
        public bool IsLR
        {
            get
            {
                switch (BlendPresenter.Method)
                {
                    case NC.blend_ss:
                    case NC.blend_ks:
                    case NC.blend_sss:
                    case NC.blend_kss:
                        return false;
                    default:
                        return true;
                }
            }
        }

        /// <summary>
        /// Показывает, что расчет не был произведен и BlendPresenter в поле Reason содержит объяснение причины
        /// </summary>
        public static bool ShowReason { get; set; } = false;

        /// <summary>
        /// Причина, по которой расчет не был произведен
        /// </summary>
        public static string Reason { get; set; }

        #endregion

        public static List<BlendPresenter> Presenter { get; set; } = new List<BlendPresenter>();
        public static List<BlendPresenter> Build(NC method, Profile _blend, Profile _first, Profile _second, Profile _thrid)
        {
            Presenter.Clear();
            ReasonClear();
            Method = method;

            if (_blend == null)
            {
                ShowReason = true;
                Reason = Common.Res.BlendWindow_Reason1;
                return Presenter;
            }

            if (NoCalculateReason(_blend, method))
                return Presenter;

            // Для расчета предоставляются копии профилей
            Profile blend = new Profile(_blend);
            Profile first = _first == null ? null : new Profile(_first);
            Profile second = _second == null ? null : new Profile(_second);
            Profile thrid = _thrid == null ? null : new Profile(_thrid);

            if (Common.Settings.Pmin)
                CorrectData.Pmin(new List<Profile> { blend, first, second, thrid });

            Profile[] pls = new Profile[] { first, second, thrid };

            IEnumerable<Locus> locuses = getLocuses(Method, blend, pls).LocusOrderEx();
            if (locuses.Count() == 0)
                return Presenter;

            foreach (Locus l in locuses)
            {
                BlendPresenter bp = new BlendPresenter
                {
                    BlendProfile = blend,
                    FirstProfile = first,
                    SecondProfile = second,
                    ThirdProfile = thrid
                };
                Locus item = blend?.Locuses?.Where(n => n.Id == l.Id).FirstOrDefault();
                bp.LocusName = blend?.Locuses?.Where(n => n.Id == l.Id).Select(n => n.Name).FirstOrDefault();
                bp.Blend = blend?.Locuses?.Where(n => n.Name == item.Name).SelectMany(n => n.Allelies).Select(n => new ComparePresenter.Allele(n.Name, n.Freq, n.Ord)).ToList() ?? new List<ComparePresenter.Allele>();
                bp.FirstPerson = first?.Locuses?.Where(n => n.Name == item.Name).SelectMany(n => n.Allelies).Select(n => new ComparePresenter.Allele(n.Name, n.Freq, n.Ord)).ToList() ?? new List<ComparePresenter.Allele>();
                bp.SecondPerson = second?.Locuses?.Where(n => n.Name == item.Name).SelectMany(n => n.Allelies).Select(n => new ComparePresenter.Allele(n.Name, n.Freq, n.Ord)).ToList() ?? new List<ComparePresenter.Allele>();
                bp.ThirdPerson = thrid?.Locuses?.Where(n => n.Name == item.Name).SelectMany(n => n.Allelies).Select(n => new ComparePresenter.Allele(n.Name, n.Freq, n.Ord)).ToList() ?? new List<ComparePresenter.Allele>();

                // Получаем совпавшие аллели
                var q = from a in bp.Blend.Concat(bp.FirstPerson).Concat(bp.SecondPerson).Concat(bp.ThirdPerson)
                        group a by a.Name into ga
                        where ga.Count() > 1
                        select new ComparePresenter.Allele
                        {
                            Name = ga.Key,
                            Ord = ga.Select(n => n.Ord).FirstOrDefault(),
                            Freq = ga.Select(n => n.Freq).FirstOrDefault()
                        };

                // Вычисляем значения 
                bp.Calculation(Method);

                foreach (var s in q)
                {
                    if (bp.Blend.Where(n => n.Name == s.Name).Count() > 0)
                        bp.Blend.Where(n => n.Name == s.Name).First().IsUnique = false;

                    if (bp.FirstPerson.Where(n => n.Name == s.Name).Count() > 0)
                        bp.FirstPerson.Where(n => n.Name == s.Name).First().IsUnique = false;

                    if (bp.SecondPerson.Where(n => n.Name == s.Name).Count() > 0)
                        bp.SecondPerson.Where(n => n.Name == s.Name).First().IsUnique = false;

                    if (bp.ThirdPerson.Where(n => n.Name == s.Name).Count() > 0)
                        bp.ThirdPerson.Where(n => n.Name == s.Name).First().IsUnique = false;
                }

                Presenter.Add(bp);
            }

            if (Presenter.Count > 0)
            {
                Presenter.Add(new BlendPresenter
                {
                    LocusName = Common.Res.CompareWindow_Total,
                    DirectR = Presenter.Select(n => n.DirectR).Aggregate((n, next) => n * next),
                    DirectRR = 1 / Presenter.Select(n => n.DirectR).Aggregate((n, next) => n * next),
                    ReverceR = Presenter.Select(n => n.ReverceR).Aggregate((n, next) => n * next),
                    ReverceRR = 1 / Presenter.Select(n => n.ReverceR).Aggregate((n, next) => n * next),
                    ReverceLR = Presenter.Select(n => n.ReverceLR).Aggregate((n, next) => n * next),
                    ReverceLRR = 1 / Presenter.Select(n => n.ReverceLR).Aggregate((n, next) => n * next),
                    PresenterType = PresenterType.TOTAL
                });
            }
            return Presenter;
        }

        #region Helper

        /// <summary>
        /// Очищает поля ShowReason и Reason
        /// </summary>
        public static void ReasonClear()
        {
            ShowReason = false;
            Reason = "";
        }

        private static bool NoCalculateReason(Profile smes, NC method)
        {
            if (smes.CountPerson != CountPerson.Two && smes.CountPerson != CountPerson.Three)
            {
                ShowReason = true;
                Reason = Common.Res.BlendWindow_Reason7;
                return true;
            }

            if (method == NC.none)
            {
                ShowReason = true;
                Reason = Common.Res.BlendWindow_Reason8;
                return true;
            }


            return false;
        }

        private void Calculation(NC method)
        {


            Research r = new Research(); //  Прямеой метод вычисления
            Research rr = new Research(); // Обратный метод вычисления
            int cnt = Blend.Count();
            switch (method)
            {
                case NC.blend_ss:
                    {
                        if (SecondPerson == null)
                            return;

                        r = p1_p2();
                        break;
                    }
                case NC.blend_ks:
                    {
                        if (SecondPerson == null)
                            return;

                        r = known_p1(cnt);
                        break;
                    }
                case NC.blend_su:
                    {
                        r = known_p1(cnt);
                        SecondPerson = Blend.Except(FirstPerson).Select(n => new ComparePresenter.Allele(n.Name, n.Freq, n.Ord)).ToList();
                        rr = p1_p2();

                        ReverceF = rr.Formula;
                        ReverceR = rr.Result;
                        ReverceLR = r.Result / rr.Result;
                        break;
                    }
                case NC.blend_sss:
                    {
                        if (SecondPerson == null || ThirdPerson == null)
                            return;

                        r = p1_p2_p3();
                        break;
                    }
                case NC.blend_kss:
                    {
                        if (SecondPerson == null || ThirdPerson == null)
                            return;

                        r = known_p1_p2(cnt);
                        break;
                    }
                case NC.blend_ksu:
                    {
                        if (SecondPerson == null)
                            return;
                        r = known_p1_unknown(cnt);
                        rr = known_p1_p2(cnt);

                        ReverceF = rr.Formula;
                        ReverceR = rr.Result;
                        ReverceLR = r.Result / rr.Result;
                        break;
                    }
                case NC.blend_suu:
                    {
                        r = known_p1_p2(cnt);
                        rr = p1_p2_p3();

                        ReverceF = rr.Formula;
                        ReverceR = rr.Result;
                        ReverceLR = r.Result / rr.Result;
                        break;
                    }
                case NC.blend_ssu:
                    r = known_p1_unknown(cnt);
                    rr = p1_p2_p3();

                    ReverceF = rr.Formula;
                    ReverceR = rr.Result;
                    ReverceLR = r.Result / rr.Result;
                    break;
                default:
                    break;
            }

            DirectF = r.Formula;
            DirectR = r.Result;

            FreqEqualAllelies = RtfExcelOut.Freq(Blend.ToArray(), OutFormat.Rtf);
        }

        /// <summary>
        /// Смесь 2-х лиц (2 предполагаемых лица) - ЭКЦ
        /// Смесь 2-х лиц (2 неизвестных лица) - методичка
        /// </summary>
        private Research p1_p2()
        {
            //  Рх(а / а); Рх(аb / аb); Рх(аbс / аbс); Рх(abcd / abcd).
            return Research.Blend(Blend, Blend, 2, OutFormat.Rtf);
        }

        /// <summary>
        /// Смесь 2-х лиц (1 известное, 1 предполагаемое) - ЭКЦ
        /// Смесь 2-х лиц (1 известное, 1 неизвестное) - методичка
        /// </summary>
        /// <param name="cnt">Количество аллелей в смеси</param>
        private Research known_p1(int cnt)
        {
            //  Рх(@ / а); Рх(а / аb) или Px(@ / ab); Рх(а / аbc) или Px(ab/abc); Рх(ab / abcd).
            switch (cnt)
            {
                // Гомозиготный локус, все аллели от известного лица
                case 1:
                    return Research.Blend(null, Blend, 1, OutFormat.Rtf);
                // Гетерозиготный локус
                case 2:
                    {
                        // Аллели извесного лица совпадают с аллелями смеси - все аллели от известного лица
                        var u = Blend.Except(FirstPerson);
                        if (u.Count() == 0)
                            return Research.Blend(null, Blend, 1, OutFormat.Rtf);
                        else
                            return Research.Blend(u, Blend, 1, OutFormat.Rtf);
                    }
                default:
                    {
                        var u = Blend.Except(FirstPerson);
                        return Research.Blend(u, Blend, 1, OutFormat.Rtf);
                    }
            }

        }

        /// <summary>
        /// Смесь трех лиц (3 предполагаемых лица) - ЭКЦ
        /// Смесь трех лиц (3 неизвестных лица) - методичка
        /// </summary>
        /// <param name="cnt">Количество аллелей в смеси</param>
        /// <returns></returns>
        private Research p1_p2_p3()
        {
            //  Рх(a / а); Рх(аb / аb); Рх(аbc / аbc); Рх(abcd / abcd); Рх(abcde / abcde); Рх(abcdef / abcdef)
            return Research.Blend(Blend, Blend, 3, OutFormat.Rtf);
        }

        /// <summary>
        /// Смесь трех лиц (1 известное, 2 предполагаемых) - ЭКЦ
        /// Смесь трех лиц (1 известное, 2 неизвестных) - методичка
        /// </summary>
        /// <param name="cnt">Количество аллелей в смеси</param>
        /// <returns></returns>
        private Research known_p1_p2(int cnt)
        {
            //  Рх(@ / а); Рх(а / аb) или Px(@ / ab); Рх(а / аbc) или Px(ab/abc); Рх(ab / abcd) или Px(abc/abcd); Px(abc/abcde) или Px(abcd/abcde); Px(abcd/abcdef)
            switch (cnt)
            {
                // Гомозиготный локус - все аллели от известного лица
                case 1:
                    return Research.Blend(null, Blend, 2, OutFormat.Rtf);
                case 2:
                    {
                        var u = Blend.Except(FirstPerson);
                        if (u.Count() == 0)
                            return Research.Blend(null, Blend, 2, OutFormat.Rtf);
                        else
                            return Research.Blend(u, Blend, 2, OutFormat.Rtf);
                    }
                default:
                    {
                        var u = Blend.Except(FirstPerson);
                        return Research.Blend(u, Blend, 2, OutFormat.Rtf);
                    }
            }
        }

        /// <summary>
        /// Смесь трех лиц (1 известное, 1 предполагаемое, 1 неизвестное) - ЭКЦ
        /// Смесь трех лиц (2 известных, 1 неизвестное) - методичка
        /// </summary>
        /// <param name="cnt">Количество аллелей в смеси</param>
        /// <returns></returns>
        private Research known_p1_unknown(int cnt)
        {
            var u = Blend.Except(FirstPerson.Union(SecondPerson));
            switch (cnt)
            {
                // Гомозиготный локус - все аллели от известного лица
                case 1:
                    return Research.Blend(null, Blend, 1, OutFormat.Rtf);
                default:
                    if (u.Count() == 0) // Все аллели от известных лиц
                        return Research.Blend(null, Blend, 1, OutFormat.Rtf);
                    else
                        return Research.Blend(u, Blend, 1, OutFormat.Rtf);
            }
        }

        /// <summary>
        /// Получение локусов для сравнения аллелей
        /// </summary>
        /// <param name="method">Метод вычисления</param>
        /// <param name="blend">Смесь</param>
        /// <param name="known">Известный профиль</param>
        /// <param name="pl">Список предполагаемых профилей</param>
        /// <returns>Список иденификаторов профилей</returns>
        private static IEnumerable<Locus> getLocuses(NC method, Profile blend, Profile[] pl)
        {

            IEnumerable<Locus> commonLocus = blend.Locuses.Where(n => n.AllowCalc).Where(n => n.Allelies.Count() > 0);
            foreach (var item in pl)
            {
                if (item == null || item.Locuses == null)
                    continue;
                else
                    commonLocus = commonLocus.Intersect(item.Locuses.Where(n => n.AllowCalc).Where(n => n.Allelies.Count() > 0), new LocusIdNameComparer());
            }

            var l_b = blend.Locuses.Intersect(commonLocus, new LocusIdNameComparer());
            var l_p1 = pl[0]?.Locuses.Intersect(commonLocus, new LocusIdNameComparer());
            var l_p2 = pl[1]?.Locuses.Intersect(commonLocus, new LocusIdNameComparer());
            var l_p3 = pl[2]?.Locuses.Intersect(commonLocus, new LocusIdNameComparer());


            var a_b = l_b?.SelectMany(n => n.Allelies);
            var a_p1 = l_p1?.SelectMany(n => n.Allelies);
            var a_p2 = l_p2?.SelectMany(n => n.Allelies);
            var a_p3 = l_p3?.SelectMany(n => n.Allelies);

            List<Locus> l = new List<Locus>();
            if (a_p1 == null)
            {
                ShowReason = true;
                Reason = Common.Res.BlendWindow_Reason2;
                return l;
            }

            switch (method)
            {
                case NC.blend_ss:
                case NC.blend_ks:
                    if (a_p2 == null)
                    {
                        ShowReason = true;
                        Reason = Common.Res.BlendWindow_Reason3;
                        return l;
                    }
                    // Генотипы лиц должны составлять генотип смеси
                    //if (BlendIsConsistOf(a_b, a_p1, a_p2))
                    if (BlendIsConsistOfEx(l_b, l_p1, l_p2))
                        return commonLocus;
                    else
                    {
                        ShowReason = true;
                        Reason = Common.Res.BlendWindow_Reason4;
                        return l;
                    }
                case NC.blend_su:
                    // Генотип предполагаемого лица должен содержаться в генотипе смеси
                    if (a_p1.Except(a_b, new AlleleIdNameComparer()).Count() == 0)
                        return commonLocus;
                    else
                    {
                        ShowReason = true;
                        Reason = Common.Res.BlendWindow_Reason5;
                        return l;
                    }
                case NC.blend_sss:
                case NC.blend_kss:
                    if (a_p3 == null || a_p2 == null)
                    {
                        ShowReason = true;
                        Reason = Common.Res.BlendWindow_Reason2;
                        return l;
                    }
                    // Генотипы лиц должны составлять генотип смеси
                    //if (BlendIsConsistOf(a_b, a_p1, a_p2, a_p3))
                    if (BlendIsConsistOfEx(l_b, l_p1, l_p2, l_p3))
                        return commonLocus;
                    else
                    {
                        ShowReason = true;
                        Reason = Common.Res.BlendWindow_Reason4;
                        return l;
                    }
                case NC.blend_ksu:
                    {
                        if (a_p2 == null)
                        {
                            ShowReason = true;
                            Reason = Common.Res.BlendWindow_Reason3;
                            return l;
                        }

                        // Генотип известного и предполагаемого лица должны содержаться в генотипе смеси
                        if ((a_p1.Union(a_p2, new AlleleIdNameComparer())).Except(a_b, new AlleleIdNameComparer()).Count() == 0)
                            return commonLocus;
                        else
                        {
                            ShowReason = true;
                            Reason = Common.Res.BlendWindow_Reason6;
                            return l;
                        }
                    }
                case NC.blend_suu:
                    {
                        // Генотип предполагаемого лица должен содержаться в генотипе смеси
                        if (a_p1.Except(a_b, new AlleleIdNameComparer()).Count() == 0)
                            return commonLocus;
                        else
                        {
                            ShowReason = true;
                            Reason = Common.Res.BlendWindow_Reason5;
                            return l;
                        }
                    }
                case NC.blend_ssu:
                    {
                        if (a_p2 == null)
                        {
                            ShowReason = true;
                            Reason = Common.Res.BlendWindow_Reason3;
                            return l;
                        }

                        // Генотип предполагаемых лиц должены составлять генотип смеси
                        if ((a_p1.Union(a_p2, new AlleleIdNameComparer())).Except(a_b, new AlleleIdNameComparer()).Count() == 0)
                            return commonLocus;
                        else
                        {
                            ShowReason = true;
                            Reason = Common.Res.BlendWindow_Reason4;
                            return l;
                        }
                    }
                default:
                    return l;
            }
        }

        /// <summary>
        /// Проверяет, совпадение смеси с заданными профилями
        /// </summary>
        /// <param name="a_b">Профиль смеси</param>
        /// <param name="a_p1">Профиль 1</param>
        /// <param name="a_p2">Профиль 2</param>
        /// <returns>True - если смесь полностью состоит, и по локусам и по аллелям, из локусов и аллелей профиля 1 и профиля 2 </returns>
        private static bool BlendIsConsistOf(IEnumerable<Allele> a_b, IEnumerable<Allele> a_p1, IEnumerable<Allele> a_p2, IEnumerable<Allele> a_p3 = null)
        {
            // Исследуемая смесь должна состоять из тех же локусов и аллелей что и два предполагаемых лица
            return a_p3 == null ?
                a_b.OrderBy(n => n.Id).SequenceEqual((a_p1.Union(a_p2, new AlleleIdNameComparer()).OrderBy(n => n.Id)), new AlleleIdNameComparer()) :
                a_b.OrderBy(n => n.Id).SequenceEqual((a_p1.Union(a_p2, new AlleleIdNameComparer()).Union(a_p3, new AlleleIdNameComparer()).OrderBy(n => n.Id)), new AlleleIdNameComparer());
        }

        private static bool BlendIsConsistOfEx(IEnumerable<Locus> l_b, IEnumerable<Locus> l_p1, IEnumerable<Locus> l_p2, IEnumerable<Locus> l_p3 = null)
        {
            // Исследуемая смесь должна состоять из тех же локусов и аллелей что и два предполагаемых лица
            foreach (Locus blend_item in l_b)
            {
                IEnumerable<string> a_1 = l_p1.FirstOrDefault(n => n.Id == blend_item.Id).Allelies.Select(n => n.Name);
                IEnumerable<string> a_2 = l_p2.FirstOrDefault(n => n.Id == blend_item.Id).Allelies.Select(n => n.Name);
                IEnumerable<string> a_3 = l_p3?.FirstOrDefault(n => n.Id == blend_item.Id).Allelies.Select(n => n.Name);
                IEnumerable<string> mix = (a_3 != null) ? a_1.Union(a_2).Union(a_3) : a_1.Union(a_2);
                if (!blend_item.Allelies.Select(n => n.Name).OrderBy(n => n).SequenceEqual(mix.OrderBy(n => n)))
                    return false;
            }
            return true;
        }

        #endregion
    }

    /// <summary>
    /// Тип строки Presenter
    /// </summary>
    public enum PresenterType
    {
        /// <summary>
        /// Строка с расчетами для конкретного локуса
        /// </summary>
        ROW,
        /// <summary>
        /// Итоговая строка, содержащая результаты по всем строкам
        /// </summary>
        TOTAL,
        /// <summary>
        /// Итоговая строка, содержащая результаты обратных гипотез
        /// </summary>
        REVERSE
    }
}

