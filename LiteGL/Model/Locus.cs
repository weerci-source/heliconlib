using LiteGL.CommonSet;
using LiteGL.Core.Environment;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

        public PopLocus PopLocus { get; set; } = new PopLocus();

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
            get => PEnviron.AllowCalc(this);
            set
            {
                if (value != allowCalc)
                {
                    //allowCalc = value;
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
            get => PEnviron.MinFreq(this);
            set
            {
                if (value != _MinFreq)
                {
                    //_MinFreq = value;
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

        private int _PopId;
        /// <summary>
        /// Популящия, которой принадлежит локус
        /// </summary>
        public int PopId { get => _PopId; set { _PopId = value; OnPropertyChanged("PopId"); } }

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

        #endregion

        public static int Ordering(Locus a, Locus b)
        {
            int result = b.AllowCalc.CompareTo(a.AllowCalc); //OrderByDescending - first b, then a
            if (result == 0)
                result = a.Ord.CompareTo(b.Ord);
            return result;
        }
    }

    /// <summary>
    /// Структура содержащая поля локуса для передачи в качестве параметра в методы Add и Update
    /// </summary>
    public class PopLocus
    {
        public int PopId { get; set; }
        public int LocusId { get; set; }
        public double MinFreq { get; set; } = 1;
        public bool IsCalc { get; set; } = true;
        public double Mutant { get; set; } = 1;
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
