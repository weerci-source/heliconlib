using LiteGL.CommonSet;
using LiteGL.Model;
using LiteGL.ViewModels;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;

namespace LiteGL.Search
{
    /// <summary>
    /// Класс представляет функциональность профиля содержащего информацию о результатах его 
    /// сравнения с другими профилями
    /// </summary>
    public class ComparerProfile : Profile
    {
        public ComparerProfile() : base() { }
        public ComparerProfile(Profile profile) : this()
        {
            Id = profile.Id;
            Name = profile.Name;
            TypeId = profile.TypeId;
            Locuses = profile.Locuses;
        }

        #region Properties

        /// <summary>
        /// Список совпавших профилей
        /// </summary>
        private readonly List<Profile> _EqualPrifiles = new List<Profile>();
        public List<Profile> EqualPrifiles => _EqualPrifiles;

        /// <summary>
        /// Возвращает true, если профиль уникален
        /// </summary>
        public bool IsUnique => EqualPrifiles.Count == 0 ? true : false;

        /// <summary>
        /// Список совпавших профилей
        /// </summary>
        public string ComparedProfile => _EqualPrifiles.Count == 0 ? null :
            $"{ Name} => { _EqualPrifiles.Select(n => n.Name).Aggregate((n, next) => n + ", " + next)}";

        #endregion

        #region Methods

        public void Clear()
        {
            _EqualPrifiles.Clear();
        }

        #endregion

        /// <summary>
        /// Статический метод ищущий совпадающие профили
        /// </summary>
        /// <param name="comparerProfile">Профили которые надо проверить</param>
        /// <param name="profile">Профили относительно которых проверяются comparerProfile</param>
        /// <returns></returns>
        public static bool Match(IEnumerable<ComparerProfile> comparerProfile, IEnumerable<Profile> profile)
        {
            bool result = false;

            // Сбрасываются резльтаты предыдущих сравнений
            comparerProfile.ToList().ForEach(n => n.Clear());

            foreach (var compared in comparerProfile)
            {
                foreach (var comparer in profile)
                {

                    var locuses = comparer.Locuses.Intersect(compared.Locuses, new LocusNameComparer());
                    if (locuses.Count() == 0)
                        continue;

                    var allele1 = compared.Locuses.Intersect(locuses, new LocusNameComparer()).SelectMany(n => n.Allelies);
                    if (allele1.Count() == 0) // Не сравниваем пустые аллели
                        continue;

                    var allele2 = locuses.SelectMany(n => n.Allelies);
                    int cnt1 = allele1.Except(allele2, new AlleleIdNameComparer()).Count();
                    int cnt2 = allele2.Except(allele1, new AlleleIdNameComparer()).Count();

                    if (cnt1 == 0 || cnt2 == 0)
                    {
                        compared.EqualPrifiles.Add(comparer);
                        result = true;
                    }
                }
            }
            return result;
        }

        /// <summary>
        /// Отображается сообщение о найденных совпадениях
        /// </summary>
        public static void ShowMatchedProfile(IEnumerable<ComparerProfile> comparerProfile, ObservableCollection<IDialogViewModel> dialogs = null)
        {
            StringBuilder sb = new StringBuilder($"Найдены совпадающие профили:\r\n");
            foreach (var item in comparerProfile)
                if (item.EqualPrifiles.Count() > 0)
                    sb.Append($"{ item.Name} => { item.EqualPrifiles.Select(n => n.Name).Aggregate((n, next) => n + ", " + next)}\r\n");

            new MessageBoxVM(sb.ToString(), Common.Res.GeneTable_Title) { Image = System.Windows.MessageBoxImage.Warning }.Show(dialogs);
        }

    }
}
