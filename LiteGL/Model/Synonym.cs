using LiteGL.CommonSet;
using LiteGL.Core.Environment;
using System.Collections;
using System.Collections.Generic;

namespace LiteGL.Model
{
    public class Synonym : BaseNotify
    {

        /// <summary>
        /// Shallow copying of a class object
        /// </summary>
        public Synonym ShallowCopy => (Synonym)this.MemberwiseClone();

        public Synonym() { }

        public Synonym(Synonym synonym)
        {
            Id = synonym.Id;
            Name = synonym.Name;
            LocusName = synonym.LocusName;
            LocusId = synonym.LocusId;
            Ord = synonym.Ord;
            AllowCalc = synonym.AllowCalc;
        }

        /// <summary>
        /// Уникальный идентификатор синонима
        /// </summary>
        private int _Id;
        public int Id { get => _Id; set { _Id = value; OnPropertyChanged("Id"); } }

        /// <summary>
        /// Наименование синонима
        /// </summary>
        private string _Name;
        public string Name
        {
            get => _Name;
            set
            {
                if (value != _Name)
                {
                    _Name = value;
                    OnPropertyChanged("Name");
                }
            }
        }

        /// <summary>
        /// Идентификатор локуса
        /// </summary>
        private int _LocusId;
        public int LocusId
        {
            get => _LocusId;
            set
            {
                if (value != _LocusId)
                {
                    _LocusId = value;
                    OnPropertyChanged("LocusId");
                }
            }
        }

        /// <summary>
        /// Наименование локуса для которого создается синоним
        /// </summary>
        private string _LocusName;
        public string LocusName
        {
            get => _LocusName; set
            {
                if (value != _LocusName)
                {
                    _LocusName = value;
                    OnPropertyChanged("LocusName");
                }
            }
        }

        /// <summary>
        /// Поля для сортировки
        /// </summary>
        private int _Ord;
        public int Ord
        {
            get => _Ord;
            set
            {
                if (value != _Ord)
                {
                    _Ord = value;
                    OnPropertyChanged("Ord");
                }
            }
        }

        /// <summary>
        /// Поле для сортировки
        /// </summary>
        private bool allowCalc;
        public bool AllowCalc
        {
            get => PEnviron.AllowCalc(new Locus { Id = this.LocusId});
            set
            {
                if (value != allowCalc)
                {
                    //allowCalc = value;
                    OnPropertyChanged("AllowCalc");
                }
            }
        }

        public static int Ordering(Synonym a, Synonym b)
        {
            int result = b.AllowCalc.CompareTo(a.AllowCalc); //OrderByDescending - first b, then a
            if (result == 0)
                result = a.Ord.CompareTo(b.Ord);
            return result;
        }

    }

    /// <summary>
    /// Comparer for locus for Linq extention
    /// </summary>
    public class SortSynonymLinq : IComparer<Synonym>
    {
        public int Compare(Synonym x, Synonym y)
        {
            return Synonym.Ordering(x, y);
        }
    }

    /// <summary>
    /// Comparer for ordering locuses in ListCollectionView
    /// </summary>
    public class SortSynonymView : IComparer
    {
        public int Compare(object x, object y)
        {
            return Synonym.Ordering((Synonym)x, (Synonym)y);
        }
    }
}
