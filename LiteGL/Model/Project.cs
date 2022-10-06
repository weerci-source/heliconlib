using LiteGL.Search;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;

namespace LiteGL.Model
{
    /// <summary>
    /// Класс реализует функционал "Проект" в системе. 
    /// Проект - это загруженные в основное окно программы профили лиц или смесей для сопоставления расчетов и подготовки отчетности. Набор этих профилей задается
    /// рамками решаемой экспертом задачи. Поскольку задача может быть решаема в течении неопределенного количества времени и итераций, промежуточные итоги должны сохранятся.
    /// Этот функционал и реализуется данным классом.
    /// 
    /// 1.  В отдельный момент времени активен только один проект, поэтому реалезуем Singleton.
    /// 2.  Проект состоит из набора профилей.
    /// 3.  Проект имеет два состояния "Изменен", "Не изменен". При изменении:
    ///     - имени профиля
    ///     - набора профилей
    ///     - набора локусов в профиле
    ///     - набора аллелей в локусах профиля,
    ///     проект переводится в состояние - "Изменен"
    /// 4.  Проект сохраняется и загружается из файла. В файле сохраняются:
    ///     - имя проекта
    ///     - id проекта
    ///     - id профилей
    ///     - id локусов
    ///     - id аллелей
    ///     
    /// issue 33 https://gitlab.com/weerci/heliconlib/-/issues/33#note_840613889
    ///     В файле сохраненного проекта должны содержаться следующие поля:
    ///     - id проекта
    ///     - имя проекта
    ///     - имена локусов
    ///     - имена аллелей
    /// Все остальные данные должны подтягиваться из базы данных, особенно частоты аллелей, что бы избежать несогласованности при 
    /// вычислениях вероятностей
    ///     
    /// </summary>
    public class Project
    {

        private static readonly object syncRoot = new Object();
        private static Project _Project;
        public static Project Get => new Project();
        //{
        //    get
        //    {
        //        lock (syncRoot)
        //        {
        //            if (_Project == null)
        //            {
        //                _Project = new Project();
        //            }
        //        }
        //        return _Project;
        //    }
        //}

        #region Отслеживание изменений локусов и аллелей

        private void _SetObserver(ComparerProfile profile)
        {
            profile.PropertyChanged += _SetPropertyChange;
        }

        private void _SetPropertyChange(object sender, PropertyChangedEventArgs e)
        {
            IsChanged = true;
        }

        #endregion

        /// <summary>
        /// Список профилей проекта
        /// </summary>
        public List<ComparerProfile> Profiles { get; private set; } = new List<ComparerProfile>();


        /// <summary>
        /// Показывает был ли изменен проект
        /// </summary>
        public bool IsChanged { get; set; } = false;

        /// <summary>
        /// Количество профилей в проекте
        /// </summary>
        public int Count => Profiles.Count;

        /// <summary>
        /// В проект добавляется профиль
        /// </summary>
        /// <param name="profile">Добавляемый профиль</param>
        public void Add(ComparerProfile profile)
        {
            _SetObserver(profile);
            Profiles.Add(profile);
            IsChanged = true;
        }

        /// <summary>
        /// Добавляются профили
        /// </summary>
        /// <param name="profiles">Добавляемые профиля</param>
        public void AddRange(IEnumerable<ComparerProfile> profiles)
        {
            foreach (var item in profiles)
            {
                _SetObserver(item);

                ///!!!! Метод AddRange удаляет ссылку на событие PropertyChanged
                Profiles.Add(item);
            }
            IsChanged = true;
        }

        /// <summary>
        /// Удаляется профиль из проекта
        /// </summary>
        /// <param name="profile">Удаляемый профиль</param>
        public void Remove(ComparerProfile profile)
        {
            Profiles.Remove(profile);
            IsChanged = true;
        }

        /// <summary>
        /// Удаляются все профили проекта
        /// </summary>
        public void Clear()
        {
            Profiles.Clear();
            IsChanged = true;
        }

        /// <summary>
        /// Установка вручную состаяния изменения проекта
        /// </summary>
        /// <param name="flag"></param>
        public void SetChange(bool flag)
        {
            IsChanged = flag;
        }

        /// <summary>
        /// Проект загуражется из файла
        /// </summary>
        public void LoadFromFile(string fileName)
        {
            List<ComparerProfile> list = ProfileStore.Load(fileName).Profiles.Select(n => new ComparerProfile(n)).ToList();
            foreach (var item in list)
                _SetObserver(item);

            Profiles.AddRange(list);
        }

        /// <summary>
        /// Сохраняет проект в файл
        /// </summary>
        public void SaveToFile(string fileName)
        {
            ProfileStore.Save(new ProfileStore
            {
                Name = fileName,
                Profiles = Profiles.Select(n => new Profile
                {
                    Id = n.Id,
                    Name = n.Name,
                    TypeId = n.TypeId,
                    Locuses = new ObservableCollection<Locus>(n.Locuses)
                }).ToArray()
            }, fileName);

            IsChanged = false;
        }

    }
}
