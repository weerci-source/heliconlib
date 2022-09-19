using LiteGL.CommonSet;
using LiteGL.Data;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text.RegularExpressions;

namespace LiteGL.Model
{

    // ID_FROM_FILE = 0;
    // ID_EXPERT = 1;
    // ID_CONTROL = 2;
    // ID_PROFILE = 3; 

    public class Profile : BaseNotify
    {
        #region Constructors

        /// <summary>
        /// Копирующий конструктор
        /// </summary>
        /// <param name="profile">Профиль, который нужно скопировать</param>
        public Profile(Profile profile) : this()
        {
            Id = profile.Id;
            Name = profile.Name;
            TypeId = profile.TypeId;
            Locuses = new ObservableCollection<Locus>(
                from l in profile.Locuses
                select new Locus()
                {
                    Id = l.Id,
                    Name = l.Name,
                    Ord = l.Ord,
                    AllowCalc = l.AllowCalc,
                    MinFreq = l.MinFreq,
                    //Mutant = l.Mutant,
                    Panel = l.Panel,
                    Run = l.Run,
                    Allelies = new ObservableCollection<Allele>(
                        from a in l.Allelies
                        select new Allele
                        {
                            Id = a.Id,
                            Name = a.Name,
                            Freq = a.Freq,
                            LocusId = a.LocusId,
                            Unknown = a.Unknown
                        })
                }); ;
        }

        public Profile() { }

        #endregion

        #region Properties

        /// <summary>
        /// Идентификатор профиля в базе данных
        /// </summary>
        public string Id { get; set; } = Profile.NewId;
        public string SId => Id;

        public static string NewId => Guid.NewGuid().ToString();

        /// <summary>
        /// Имя профиля
        /// </summary>
        private string name = String.Empty;
        public string Name
        {
            get => name;
            set
            {
                if (value != name)
                {
                    name = value;
                    OnPropertyChanged("Name");
                }
            }
        }

        /// <summary>
        /// Тип профиля 
        /// </summary>
        private int typeId;
        public int TypeId { get => typeId; set { typeId = value; OnPropertyChanged("TypeId"); } }

        /// <summary>
        /// Список локусов профиля
        /// </summary>
        private ObservableCollection<Locus> locuses = new ObservableCollection<Locus>();
        public ObservableCollection<Locus> Locuses
        {
            get => locuses;
            set
            {
                locuses = value;
                OnPropertyChanged("Locuses");
            }
        }

        /// <summary>
        /// Количество генотипов в профиле
        /// </summary>
        public CountPerson CountPerson 
        {
            get {
                switch (this.Locuses.Select(n=>n.Allelies.Count()).Max())
                {
                    case 0:
                        return CountPerson.None;
                    case 1:
                    case 2:
                        return CountPerson.One;
                    case 3:
                    case 4:
                        return CountPerson.Two;
                    case 5:
                    case 6:
                        return CountPerson.Three;
                    case 7:
                    case 8:
                        return CountPerson.Four;
                    case 9:
                    case 10:
                        return CountPerson.Five;
                    case 11:
                    case 12:
                        return CountPerson.Six;
                    default:
                        return CountPerson.Lot;
                }
            }
        }

        /// <summary>
        /// Максимальное количество аллелей в профиле
        /// </summary>
        public int NumberOfPerson => Locuses.Select(n => n.Allelies.Count()).Max();

        /// <summary>
        /// Показывает, что в профиле есть локусы с количеством аллелей больше двух
        /// </summary>
        public bool IsSmes => Locuses.Select(n => n.Allelies.Count()).Max() > 2;

        public bool IsMediumSmes => Locuses.Select(n => n.Allelies.Count()).Max() > 4;

        public bool IsLageSmes => Locuses.Select(n => n.Allelies.Count()).Max() > 6;
        #endregion

        private static string IncName(IEnumerable<Profile> profiles, string name, int i = 1)
        {
            if (profiles.Where(n => n.Name == name).Count() > 0)
            {
                name = i == 1 ? $"{name}_{i}" : $"{new Regex(@"\d+$").Replace(name, i.ToString())}";
                name = IncName(profiles, name, ++i);
            }
            return name;
        }

        public static IEnumerable<Profile> CheckAndRenameControlExperts(IEnumerable<Profile> exist, IEnumerable<Profile> added)
        {
            List<Profile> result = new List<Profile>();
            List<Profile> new_exist = exist.ToList();
            foreach (Profile item in added)
            {
                // Check type of profile
                if (!ProfileType.IsExpertControl(item.TypeId))
                    throw new WarningException(string.Format(Common.Res.ExceptionNotExpertControl, item.Name));

                Profile profile = new Profile(item);
                // if exist name profile change name to name_i++
                if (new_exist.Where(n => n.Name == item.Name).Count() > 0)
                {
                    profile.Id = Profile.NewId;
                    profile.Name = IncName(new_exist, item.name);
                    result.Add(profile);
                }
                else
                    result.Add(profile);

                new_exist.Add(profile);
            }

            return result;
        }

        public static int Ordering(Profile a, Profile b)
        {
            string x = a.Name;
            string y = b.Name;

            var a1 = Regex.Replace(x, @"\W", ";").Split(';');
            var a2 = Regex.Replace(y, @"\W", ";").Split(';');

            var min = Math.Min(a1.Length, a2.Length);
            int res = 0;

            for (int i = 0; i < min; i++)
            {
                bool firstIsNumber = double.TryParse(a1[i], out double firstNumber);
                bool secondIsNumber = double.TryParse(a2[i], out double secondNumber);

                if (firstIsNumber)
                {
                    // If they're both numbers, compare them; otherwise first comes first
                    res = secondIsNumber ? firstNumber.CompareTo(secondNumber) : -1;
                    if (res == 0)
                        continue;

                    return res;
                }

                // If second is a number, that should come first; otherwise compare
                // as strings
                res = secondIsNumber ? 1 : x.CompareTo(y);
                if (res == 0)
                    continue;
                return res;
            }
            return res;
        }

    }

    /// <summary>
    /// Comparer for profile for Linq extention
    /// </summary>
    public class SortProfileLinq : IComparer<Profile>
    {
        public int Compare(Profile x, Profile y)
        {
            return Profile.Ordering(x, y);
        }
    }
    
    /// <summary>
    /// Comparer for ordering locuses in ListCollectionView
    /// </summary>
    public class SortProfileView : System.Collections.IComparer
    {
        public int Compare(object x, object y)
        {
            return Profile.Ordering((Profile)x, (Profile)y);
        }
    }

    public enum CountPerson { None, One, Two, Three, Four, Five, Six, Lot}

    public class ProfileNameComparer : IEqualityComparer<Profile>
    {
        public bool Equals(Profile x, Profile y)
        {
            if (Object.ReferenceEquals(x, y)) return true;
            if (x is null || y is null)
                return false;
            return x.Name == y.Name;
        }
        public int GetHashCode(Profile profile)
        {
            if (profile is null) return 0;
            int hashProfileName = profile.Name.GetHashCode();

            return hashProfileName;
        }
    }

    public class ProfileIdComparer : IEqualityComparer<Profile>
    {
        public bool Equals(Profile x, Profile y)
        {
            if (Object.ReferenceEquals(x, y)) return true;
            return x is null
                || y is null ? false : x.Id == y.Id;
        }
        public int GetHashCode(Profile profile)
        {
            if (profile is null) return 0;
            int hashProfileName = profile.Id.GetHashCode();

            return hashProfileName;
        }
    }

    public class ProfileComparerForOrder : IComparer<string>
    {
        public int Compare(string x, string y)
        {
            var a1 = Regex.Replace(x, @"\W", ";").Split(';');
            var a2 = Regex.Replace(y, @"\W", ";").Split(';');

            var min = Math.Min(a1.Length, a2.Length);
            int res = 0;

            for (int i = 0; i < min; i++)
            {
                bool firstIsNumber = double.TryParse(a1[i], out double firstNumber);
                bool secondIsNumber = double.TryParse(a2[i], out double secondNumber);

                if (firstIsNumber)
                {
                    // If they're both numbers, compare them; otherwise first comes first
                    res = secondIsNumber ? firstNumber.CompareTo(secondNumber) : -1;
                    if (res == 0)
                        continue;

                    return res;
                }

                // If second is a number, that should come first; otherwise compare
                // as strings
                res = secondIsNumber ? 1 : x.CompareTo(y);
                if (res == 0)
                    continue;
                return res;
            }

            return res;
        }
    }

    public class CheckedProfile : Profile
    {
        public CheckedProfile() { }
        public CheckedProfile(Profile profile)
        {
            Id = profile.Id;
            Name = profile.Name;
            TypeId = profile.TypeId;
            Locuses = profile.Locuses;
            IsChecked = false;
        }

        private bool _IsChecked = false;
        public bool IsChecked { get => _IsChecked; set { _IsChecked = value; OnPropertyChanged("IsChecked"); } }

    }
}
