using LiteGL.CommonSet;
using LiteGL.Core.Environment;
using System;
using System.Collections;
using System.Collections.Generic;

namespace LiteGL.Model
{
    public class Allele : BaseNotify
    {
        /// <summary>
        /// Shallow copying of a class object
        /// </summary>
        public Allele ShallowCopy => (Allele)this.MemberwiseClone();

        /// <summary>
        /// Копирующий конструктор
        /// </summary>
        /// <param name="allele">Аллель, которую требуется скопировать</param>
        public Allele(Allele allele)
        {
            Id = allele.Id;
            this.name = allele.Name;
            this.freq = allele.Freq;
            this.Ord = allele.Ord;
            LocusId = allele.LocusId;
            Unknown = allele.Unknown;
        }

        public Allele() { }

        public PopAllele PopAllele { get; set; } = new PopAllele();

        private int _Id;
        public int Id
        {
            get => _Id;
            set { _Id = value; OnPropertyChanged("Id"); }
        }

        private string name;
        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                if (value != name)
                {
                    name = value;
                    Ord = Common.GetDouble(name);
                    OnPropertyChanged("Name");
                }
            }
        }
        
        private double freq;
        public double Freq
        {
            get
            {
                return PEnviron.Freq(this);
            }
            set
            {
                if (value != freq)
                {
                    //freq = value;
                    OnPropertyChanged("Freq");
                }
            }
        }
        
        public int LocusId { get; set; }
       
        public double Ord { get; set; }
        
        /// <summary>
        /// Флаг для аллели с неизвестной частотой встречаемости
        /// </summary>
        private bool _Unknown = false;
        public bool Unknown { get => PEnviron.Unknown(this); set { _Unknown = value; OnPropertyChanged("Unknown"); } }

        public static int Ordering(Allele a, Allele b)
        {
            return a.Ord.CompareTo(b.Ord);
        }

        /// <summary>
        /// Проверяет равенство аллелей по идентификатору и имени
        /// </summary>
        /// <param name="a">Первая аллель</param>
        /// <param name="a1">Второя аллель</param>
        /// <returns>True - если оба аллеля одинаковы, false - если различны</returns>
        public static bool Equal(Allele a, Allele a1)
        {
            return a.Id == a1.Id && a.Name == a1.Name;
        }

    }

    /// <summary>
    /// Структура содержащая поля локуса для передачи в качестве параметра в методы Add и Update
    /// </summary>
    public class PopAllele
    {
        public int PopId { get; set; }
        public int AlleleId { get; set; }
        public double Freq { get; set; } = 1;
        public bool Unknown { get; set; } = false;
    }

    /// <summary>
    /// Сравнивает аллели только по имени, применяется для сравнения аллелей только внутри одного локуса, 
    /// при загрузке профиля из файла, т.е. когда идентификатор локуса и аллеля не известен
    /// </summary>
    public class AlleleNameComparer : IEqualityComparer<Allele>
    {
        public bool Equals(Allele x, Allele y)
        {
            if (Object.ReferenceEquals(x, y)) return true;
            if (x is null || y is null)
                return false;
            return x.Name == y.Name;
        }
        public int GetHashCode(Allele obj)
        {
            if (obj is null) return 0;
            int hashLocusName = obj.Name == null ? 0 : obj.Name.GetHashCode();

            return hashLocusName;
        }
    }

    public class CheckedAlleleNameComparer : IEqualityComparer<CheckedAllele>
    {
        public bool Equals(CheckedAllele x, CheckedAllele y)
        {
            if (Object.ReferenceEquals(x, y)) return true;
            if (x is null || y is null)
                return false;
            return x.Name == y.Name;
        }
        public int GetHashCode(CheckedAllele obj)
        {
            if (obj is null) return 0;
            int hashLocusName = obj.Name == null ? 0 : obj.Name.GetHashCode();

            return hashLocusName;
        }
    }

    /// <summary>
    /// Сравнивает аллели только по имени, применяется для сравнения аллелей только внутри одного локуса, 
    /// при загрузке профиля из файла, т.е. когда идентификатор локуса и аллеля не известен
    /// </summary>
    public class AlleleLocusIdNameComparer : IEqualityComparer<Allele>
    {
        public bool Equals(Allele x, Allele y)
        {
            if (Object.ReferenceEquals(x, y)) return true;
            if (x is null || y is null)
                return false;
            return x.Id == y.Id && x.Name == y.Name;
        }
        public int GetHashCode(Allele obj)
        {
            if (obj is null) return 0;
            int hasAlleleId = obj.Id.GetHashCode();
            int hashAlleleName = obj.Name == null ? 0 : obj.Name.GetHashCode();

            return hasAlleleId ^ hashAlleleName;
        }
    }

    public class AlleleIdNameComparer : IEqualityComparer<Allele>
    {
        public bool Equals(Allele x, Allele y)
        {
            if (Object.ReferenceEquals(x, y)) return true;
            if (x is null || y is null)
                return false;
            return x.LocusId == y.LocusId && x.Name == y.Name;
        }
        public int GetHashCode(Allele obj)
        {
            if (obj is null) return 0;
            int hasAlleleId = obj.LocusId.GetHashCode();
            int hashAlleleName = obj.Name == null ? 0 : obj.Name.GetHashCode();

            return hasAlleleId ^ hashAlleleName;
        }
    }

    public class CheckedAllele : Allele
    {
        public CheckedAllele() { }
        public CheckedAllele(Allele allele)
        {
            Id = allele.Id;
            Name = allele.Name;
            Freq = allele.Freq;
            LocusId = allele.LocusId;
            IsChecked = false;
            Unknown = allele.Unknown;
            Ord = allele.Ord;
        }

        private bool _IsChecked = false;
        public bool IsChecked { get => _IsChecked; set { _IsChecked = value; OnPropertyChanged("IsChecked"); } }
    }

    /// <summary>
    /// Comparer for allele for Linq extention
    /// </summary>
    public class SortAlleleLinq : IComparer<Allele>
    {
        public int Compare(Allele x, Allele y)
        {
            return Allele.Ordering(x, y);
        }
    }

    /// <summary>
    /// Comparer for ordering locuses in ListCollectionView
    /// </summary>
    public class SortAlleleView : IComparer
    {
        public int Compare(object x, object y)
        {
            return Allele.Ordering((Allele)x, (Allele)y);
        }
    }
}


