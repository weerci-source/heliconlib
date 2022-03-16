using LiteGL.CommonSet;
using LiteGL.Converters;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;

namespace LiteGL.Model
{
    public class Locus : BaseNotify
    {
        /// <summary>
        /// Shallow copying of a class object
        /// </summary>
        public Locus ShallowCopy => (Locus)this.MemberwiseClone();

        /// <summary>
        /// Копирующий конструктор
        /// </summary>
        /// <param name="locus">Локус, который требуется скопировать</param>
        /// <param name="deep">deep, если установлен в true, то копируются аллели </param>
        public Locus(Locus locus, bool deep = true)
        {
            Id = locus.Id;
            name = locus.Name;
            ord = locus.Ord;
            allowCalc = locus.allowCalc;
            MinFreq = locus.MinFreq;
            Panel = locus.Panel;
            Run = locus.Run;
            //Mutant = locus.Mutant;
            if (deep)
            {
                this.Allelies = new ObservableCollection<Allele>(
                    from a in locus.Allelies
                    select new Allele
                    {
                        Id = a.Id,
                        Name = a.Name,
                        Freq = a.Freq,
                        LocusId = a.LocusId,
                        Unknown = a.Unknown
                    });
            }
        }

        /// <summary>
        /// Пустрой конструктор
        /// </summary>
        public Locus() { }

        #region Properties

        /// <summary>
        /// Идентификатор локуса униклаьный, не зависимый от базы
        /// </summary>
        private Guid _Guid = Guid.NewGuid();

        /// <summary>
        /// Идентификатор локуса в базе данных
        /// </summary>
        private int _Id = 0;
        public int Id { get => _Id; set { _Id = value; Unknown = value == 0; OnPropertyChanged("Id"); } }

        private bool _Unknown = true;
        public bool Unknown { get { return _Unknown; } set { _Unknown = value; OnPropertyChanged("Unknown"); } }

        /// <summary>
        /// Имя профиля
        /// </summary>
        private string name;
        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                string s = value?.Trim();
                if (s != name)
                {
                    name = s;
                    OnPropertyChanged("Name");
                }
            }
        }

        /// <summary>
        /// Значение определяющие порядковый номер локуса в наборе локусов
        /// </summary>
        private int ord;
        public int Ord
        {
            get
            {
                return ord;
            }
            set
            {
                if (value != ord)
                {
                    ord = value;
                    OnPropertyChanged("Ord");
                }
            }
        }

        /// <summary>
        /// Показывает, участвует ли локус в расчетах
        /// </summary>
        private bool allowCalc;
        public bool AllowCalc
        {
            get => allowCalc;
            set
            {
                if (value != allowCalc)
                {
                    allowCalc = value;
                    OnPropertyChanged("AllowCalc");
                }
            }

        }

        /// <summary>
        /// Показывает, минимальную частоту встречаемости аллели
        /// </summary>
        private double _MinFreq;
        public double MinFreq
        {
            get => _MinFreq;
            set
            {
                if (value != _MinFreq)
                {
                    _MinFreq = value;
                    OnPropertyChanged("MinFreq");
                }
            }
        }

        /// <summary>
        /// Список аллелей локуса
        /// </summary>
        private ObservableCollection<Allele> allelies = new ObservableCollection<Allele>();
        public ObservableCollection<Allele> Allelies
        {
            get
            {
                return allelies;
            }

            set
            {
                allelies = value;
                OnPropertyChanged("Allelies");
            }
        }

        /// <summary>
        /// Пробег локуса
        /// </summary>
        public string Run { get; set; }

        /// <summary>
        /// Набор с помощью которого был сделан анализ
        /// </summary>
        public string Panel { get; set; }

        /// <summary>
        /// Вероятность мутации локуса
        /// </summary>
        //private double _Mutant = 1;
        public double Mutant => Common.Routing.GetLocusMutant(this);

        /// <summary>
        /// Определяет, содержит ли локус выбранную аллель
        /// </summary>
        /// <param name="locus">Локус</param>
        /// <param name="allele">Аллель, наличие которой в локусе надо определить</param>
        /// <returns></returns>
        public static bool HaveAllele(IList<Allele> locus, Allele allele)
        {
            return locus.Contains(allele, new AlleleIdNameComparer());
        }

        private Population _Population = new Population();
        /// <summary>
        /// The population to which the locus belongs
        /// </summary>
        public Population Population { get => _Population; set { _Population = value; OnPropertyChanged("Population"); } }

        #endregion

        public static int Ordering(Locus a, Locus b)
        {
            int result = b.AllowCalc.CompareTo(a.AllowCalc); //OrderByDescending - first b, then a
            if (result == 0)
                result = a.Ord.CompareTo(b.Ord);
            return result;
        }

        #region Calculation

        /// <summary>
        /// Показывает является ли локус гомозиготным
        /// </summary>
        /// <param name="l">Локус о котором нужно знать - гомозиготен ли он</param>
        /// <returns>True - если локус гомозиготен, false - если локус гетерозиготен или является смесью</returns>
        public static bool IsGM(IList<Allele> l)
        {
            return l.Count == 1;
        }

        /// <summary>
        /// Переданный набор локусов делит на гомозиготные и гетерозиготные, первые сохраняет в Item1, вторые в Item2
        /// </summary>
        /// <param name="list">Список локусов</param>
        /// <returns>Item1 - список гомозиготных локусов, Item2 - список гетерозиготных локусов</returns>
        public static Tuple<List<IList<Allele>>, List<IList<Allele>>> HaveGM(List<IList<Allele>> list)
        {
            Tuple<List<IList<Allele>>, List<IList<Allele>>> res = Tuple.Create(new List<IList<Allele>>(), new List<IList<Allele>>());

            foreach (IList<Allele> item in list)
            {
                if (IsGM(item))
                    res.Item1.Add(item);
                else
                    res.Item2.Add(item);
            }

            return res;
        }

        /// <summary>
        /// Определяет, является ли локус гомозиготным
        /// </summary>
        /// <param name="l">Локус, для которого определяется гомозиготность</param>
        /// <returns>Возвращает 1 - если гомозиготен, 0 - если гетерозиготен</returns>
        public static int IsIntGM(IList<Allele> l)
        {
            return l.Count == 1 ? 1 : 0;
        }

        /// <summary>
        /// Проверяет на совпадение (по количеству, по идентификату и по имени) аллели переданных локусов. Порядок аллелей в локусах не важен
        /// </summary>
        /// <param name="list">Список локусов, в которых проверяются аллели</param>
        /// <returns>True - если аллели в локусах совпадают (по Id, Name и по количеству), false - в обратном случае</returns>
        public static bool IsEqualAllele(List<IEnumerable<Allele>> list)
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
        public static Tuple<List<IEnumerable<Allele>>, List<IEnumerable<Allele>>> GetEqualDiffLocusEx(IList<Allele> known, List<IList<Allele>> other)
        {
            var res = Tuple.Create(new List<IEnumerable<Allele>>(), new List<IEnumerable<Allele>>());
            var k = known.AlleleOrder();
            foreach (IList<Allele> item in other)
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

        public static List<Allele> DiffAlleliesList(IList<Allele> a1, IList<Allele> a2)
        {
            // public static List<Allele> DiffAllelies(IEnumerable<Allele> a1, IEnumerable<Allele> a2)
            var intr = a1.Intersect(a2, new AlleleIdNameComparer());
            return a1.Union(a2).Except(intr, new AlleleIdNameComparer()).AlleleOrder().ToList();
        }

        /// <summary>
        /// Находит локусы, в которые входит указанная аллель.
        /// </summary>
        /// <param name="a">Аллель, чье вхождение в локусы нужно определить</param>
        /// <param name="l">Набор локусов, для которых определяется вхождение аллели</param>
        /// <returns>Item1 - список локусов содержащих аллель, Item2 - список локусов, в которые аллель не входит</returns>
        public static Tuple<List<IList<Allele>>, List<IList<Allele>>> GetIncludedAllele(Allele a, List<IList<Allele>> ls)
        {
            Tuple<List<IList<Allele>>, List<IList<Allele>>> res = Tuple.Create(new List<IList<Allele>>(), new List<IList<Allele>>());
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

        public static List<Allele> DiffAlleliesList(List<Allele> a1, List<Allele> a2)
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
        public static List<Allele> CommonAlleliesList(List<Allele> a1, List<Allele> a2)
        {
            return a1.Intersect(a2, new AlleleIdNameComparer()).AlleleOrder().ToList();
        }

        /// <summary>
        /// Возвращает список всех аллелей всех переданных локусов в порядке сортировки по Ord, без дубликатов
        /// </summary>
        /// <param name="list">Аллели локусов</param>
        /// <returns>Список одинаковых аллелей</returns>
        public static List<Allele> AllAllelies(List<IEnumerable<Allele>> list)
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
        public static List<Allele> MinusAllelies(List<IList<Allele>> from, List<IList<Allele>> to)
        {
            var toAll = to.SelectMany(n => n);
            var fromAll = from.SelectMany(n => n);
            return fromAll.Except(toAll, new AlleleIdNameComparer()).AlleleOrder().ToList();
        }

        /// <summary>
        /// Определяет, включает ли локус хотя бы одну из переданных аллелей
        /// </summary>
        /// <param name="a">Список аллелей для проверки принадлежности их локусу</param>
        /// <param name="la">Список аллелей локуса</param>
        /// <returns>True - если локус включает в себя переданные аллели, false - если не включает</returns>
        public static bool IncludeAnyAllelies(IList<Allele> a, IList<Allele> la)
        {
            return a.Intersect(la, new AlleleIdNameComparer()).Any();
        }

        /// <summary>
        /// Определяет, включает ли локус все из переданных аллелей
        /// </summary>
        /// <param name="a">Список аллелей для проверки принадлежности их локусу</param>
        /// <param name="la">Список аллелей локуса</param>
        /// <returns>True - если локус включает в себя переданные аллели, false - если не включает</returns>
        public static bool IncludeAllAllelies(List<Allele> a, IList<Allele> la)
        {
            return a.Except(la, new AlleleIdNameComparer()).Count() == 0;
        }

        /// <summary>
        /// Группирует переданные аллели и возвращает ту, у которой нет парной
        /// </summary>
        /// <param name="alleles">Список аллелей</param>
        /// <returns>Первая из непарных аллелей</returns>
        public static Allele GetUniqueAllele(IEnumerable<Allele> alleles)
        {
            return alleles.GroupBy(n=>n, new AlleleIdNameComparer()).Single(n=>n.Count() == 1).Key;
        }

        /// <summary>
        /// Группирует переданные аллели и возвращает аллели с количеством их вхождений в группу
        /// </summary>
        /// <param name="alleles">Список аллелей</param>
        /// <returns>Список из кортежей: Item1 - аллель, Item2 - количество ее вхождений в набор. Кортеж сортируется по количеству вхождений</returns>
        public static List<Tuple<Allele, int>> GroupAllele(IEnumerable<Allele> alleles)
        {
            return alleles.GroupBy(n => n, new AlleleIdNameComparer()).Select(n => Tuple.Create(n.Key, n.Count())).OrderByDescending(n=>n.Item2).ToList();
        }

        #endregion

    }

    public class LocusNameComparer : IEqualityComparer<Locus>
    {
        public bool Equals(Locus x, Locus y)
        {
            if (ReferenceEquals(x, y)) return true;
            if (ReferenceEquals(x, null) || ReferenceEquals(y, null))
                return false;
            return x.Name == y.Name;
        }
        public int GetHashCode(Locus locus)
        {
            if (ReferenceEquals(locus, null)) return 0;
            int hashLocusName = locus.Name == null ? 0 : locus.Name.GetHashCode();

            return hashLocusName;
        }
    }

    public class LocusIdNameComparer : IEqualityComparer<Locus>
    {
        public bool Equals(Locus x, Locus y)
        {
            if (Object.ReferenceEquals(x, y)) return true;
            if (Object.ReferenceEquals(x, null) || Object.ReferenceEquals(y, null))
                return false;
            return x.Name == y.Name && x.Id == y.Id;
        }
        public int GetHashCode(Locus locus)
        {
            if (Object.ReferenceEquals(locus, null)) return 0;
            int hashLocusName = locus.Name == null ? 0 : locus.Name.GetHashCode();
            int hashLocusId = locus.Id.GetHashCode();

            return hashLocusId ^ hashLocusName;
        }
    }

    /// <summary>
    /// Comparer for locus for Linq extention
    /// </summary>
    public class SortLocusesLinq : IComparer<Locus>
    {
        public int Compare(Locus x, Locus y)
        {
            return Locus.Ordering(x, y);
        }
    }

    /// <summary>
    /// Comparer for ordering locuses in ListCollectionView
    /// </summary>
    public class SortLocusesView : IComparer
    {
        public int Compare(object x, object y)
        {
            return Locus.Ordering((Locus)x, (Locus)y);
        }
    }

    public class CheckedLocus : Locus
    {
        public CheckedLocus() { }
        public CheckedLocus(Locus locus)
        {
            Id = locus.Id;
            Name = locus.Name;
            Ord = locus.Ord;
            AllowCalc = locus.AllowCalc;
            IsChecked = false;
            MinFreq = locus.MinFreq;
            Panel = locus.Panel;
            Run = locus.Run;
        }

        private bool _IsChecked = false;
        public bool IsChecked { get => _IsChecked; set { _IsChecked = value; OnPropertyChanged("IsChecked"); } }
    }


}
