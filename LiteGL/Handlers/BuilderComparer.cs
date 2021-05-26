using LiteGL.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LiteGL.Handlers
{
    public class BuilderComparer
    {
        /// <summary>
        /// Список профилей для отображения
        /// </summary>
        private Profile profile1;
        private Profile profile2;
        private Profile profile3;
        private Profile profile4;

        #region Methods
        /// <summary>
        /// Добавляется новый профиль в спиосок профилей для отображения
        /// </summary>
        /// <param name="i">Номер профиля отображения от 1 до 4</param>
        /// <param name="profile">Профиль</param>
        public void Add(int i, Profile profile)
        {
            switch (i)
            {
                case 1:
                    profile1 = profile;
                    break;
                case 2:
                    profile2 = profile;
                    break;
                case 3:
                    profile3 = profile;
                    break;
                case 4:
                    profile4 = profile;
                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// Удаляется профиль из списка профилей для отображения
        /// </summary>
        /// <param name="i">Порядковый номер профиля</param>
        public void Remove(int[] i)
        {

            foreach (int item in i)
            {
                switch (item)
                {
                    case 1:
                        profile1 = null;
                        break;
                    case 2:
                        profile2 = null;
                        break;
                    case 3:
                        profile3 = null;
                        break;
                    case 4:
                        profile4 = null;
                        break;
                    default:
                        break;
                }
            }
        }

        /// <summary>
        /// На основе списка профилей возвращает список элементов ComparePresenter
        /// для отображения на форме сравнения
        /// </summary>
        public void Build(IList<ComparePresenter> presenter)
        {
            presenter.Clear();
            List<Profile> profiles = new List<Profile>() { profile1, profile2, profile3, profile4 };

            var locuses = profiles.OfType<Profile>().SelectMany(n => n.Locuses).Distinct(new LocusIdNameComparer()).OrderBy(n => n.Ord);
            foreach (Locus p in locuses)
            {
                ComparePresenter cp = new ComparePresenter(p)
                {

                    //Добавляем профили
                    ProfileName1 = profiles[0]?.Name ?? "",
                    ProfileName2 = profiles[1]?.Name ?? "",
                    ProfileName3 = profiles[2]?.Name ?? "",
                    ProfileName4 = profiles[3]?.Name ?? "",

                    // Добавляем аллели
                    Alleles1 = profiles[0]?.Locuses?.Where(n => n.Name == p.Name).SelectMany(n => n.Allelies).Select(n => new ComparePresenter.Allele(n.Name, n.Freq, n.Ord)).ToList() ?? new List<ComparePresenter.Allele>(),
                    Alleles2 = profiles[1]?.Locuses?.Where(n => n.Name == p.Name).SelectMany(n => n.Allelies).Select(n => new ComparePresenter.Allele(n.Name, n.Freq, n.Ord)).ToList() ?? new List<ComparePresenter.Allele>()
                };
                ;
                cp.Alleles3 = profiles[2]?.Locuses?.Where(n => n.Name == p.Name).SelectMany(n => n.Allelies).Select(n => new ComparePresenter.Allele(n.Name, n.Freq, n.Ord)).ToList() ?? new List<ComparePresenter.Allele>(); ;
                cp.Alleles4 = profiles[3]?.Locuses?.Where(n => n.Name == p.Name).SelectMany(n => n.Allelies).Select(n => new ComparePresenter.Allele(n.Name, n.Freq, n.Ord)).ToList() ?? new List<ComparePresenter.Allele>(); ;

                var q = cp.Alleles1.Concat(cp.Alleles2).Concat(cp.Alleles3).Concat(cp.Alleles4)
                    .GroupBy(x => x.Name).Where(g => g.Count() > 1).Select(n => n.Key);

                foreach (String item in q)
                {
                    if (cp.Alleles1.Where(n => n.Name == item).Count() > 0)
                        cp.Alleles1.Where(n => n.Name == item).First().IsUnique = false;

                    if (cp.Alleles2.Where(n => n.Name == item).Count() > 0)
                        cp.Alleles2.Where(n => n.Name == item).First().IsUnique = false;

                    if (cp.Alleles3.Where(n => n.Name == item).Count() > 0)
                        cp.Alleles3.Where(n => n.Name == item).First().IsUnique = false;

                    if (cp.Alleles4.Where(n => n.Name == item).Count() > 0)
                        cp.Alleles4.Where(n => n.Name == item).First().IsUnique = false;
                }

                presenter.Add(cp);
            }
        }

        #endregion

        /// <summary>
        /// Класс для отображения элемента списка в списке формы сравнения профилей
        /// </summary>
        public class ComparePresenter
        {
            public ComparePresenter(Locus locus)
            {
                Name = locus.Name;
                Ord = locus.Ord;
                AllowCalc = locus.AllowCalc;
            }

            public string Name { get; private set; }
            public int Ord { get; private set; }
            public bool AllowCalc { get; private set; }

            public string ProfileName1 { get; set; }
            public string ProfileName2 { get; set; }
            public string ProfileName3 { get; set; }
            public string ProfileName4 { get; set; }

            private List<Allele> _Alleles1;
            public List<Allele> Alleles1 { get => _Alleles1.OrderBy(n => n.Ord).ToList(); set { _Alleles1 = value; } }

            private List<Allele> _Alleles2;
            public List<Allele> Alleles2 { get => _Alleles2.OrderBy(n => n.Ord).ToList(); set { _Alleles2 = value; } }

            private List<Allele> _Alleles3;
            public List<Allele> Alleles3 { get => _Alleles3.OrderBy(n => n.Ord).ToList(); set { _Alleles3 = value; } }

            private List<Allele> _Alleles4;
            public List<Allele> Alleles4 { get => _Alleles4.OrderBy(n => n.Ord).ToList(); set { _Alleles4 = value; } }

            /// <summary>
            /// Класс для отображаения повторяющихся аллелей в локусе
            /// </summary>
            public class Allele
            {

                public Allele() { }
                public Allele(string name, double freq, double ord, bool isUnique = true)
                {
                    Name = name;
                    Ord = ord;
                    IsUnique = isUnique;
                    Freq = freq;
                }
                public Allele(Model.Allele allele)
                {
                    Name = allele.Name;
                    Ord = allele.Ord;
                    Freq = allele.Freq;
                }

                /// <summary>
                /// Имя аллеля
                /// </summary>
                public string Name { get; set; }

                /// <summary>
                /// True - если аллель в локусе не повторяется
                /// </summary>
                public bool IsUnique { get; set; } = true;

                /// <summary>
                /// Порядок сортировки в локусе
                /// </summary>
                public double Ord { get; set; }

                /// <summary>
                /// Частота встречаемости аллели
                /// </summary>
                public double Freq { get; set; }

                public bool Equals(ComparePresenter.Allele other)
                {
                    if (other is null) return false;
                    if (Object.ReferenceEquals(this, other)) return true;

                    return Name.Equals(other.Name);
                }
                public override int GetHashCode()
                {
                    int hashName = Name == null ? 0 : Name.GetHashCode();
                    return hashName;
                }
                public override bool Equals(object obj)
                {
                    if (obj is ComparePresenter.Allele other)
                        return Equals(other);
                    else
                        return false;
                }
            }
        }
    }
}
