using LiteGL.CommonSet;
using LiteGL.Data;
using LiteGL.Model;
using LiteGL.Search;
using LIteGL.Core.MVVM;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Input;
using static System.Net.Mime.MediaTypeNames;

namespace LiteGL.ViewModels
{
    public class ProfileFromFileVM : BaseVM
    {

        #region Constructors

        public ProfileFromFileVM(string fileName)
        {
            Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;
            try
            {
                string fileExt = Path.GetExtension(fileName);
                switch (fileExt)
                {
                    case ".mgc":
                        {
                            // Загружается через сериализацию, тип файла не задается
                            _Profiles = new ObservableCollection<CheckedProfile>(ProfileStore.Load(fileName).Profiles.ProfileOrder().Select(n => new CheckedProfile
                            {
                                Id = n.Id,
                                IsChecked = false,
                                Locuses = n.Locuses,
                                Name = n.Name,
                            }));
                            break;
                        }
                    case ".exp":
                        {
                            // Файл экспорта - проставляется тип профиля

                            try
                            {
                                List<Profile> fromFile = new FileStructEx(fileName).Profiles;
                                var nonSavedProfiles = fromFile.Where(n => n.TypeId != 0);

                                if (nonSavedProfiles.Count() > 0)
                                {
                                    LIteGL.Core.Common.UserMessage.SendAsync(
                                        string.Format(PluggersRes.message_profilies_non_loaded_export,
                                        nonSavedProfiles.Select(n => n.Name).Aggregate((n, next) => $@"{n};\r\n{next}")), MessageBoxImage.Error);
                                }

                                _Profiles = new ObservableCollection<CheckedProfile>(Fb.Profile.LoadFromFile(fileName).ProfileOrder().Select(n => new CheckedProfile
                                {
                                    Id = n.Id,
                                    IsChecked = false,
                                    Locuses = n.Locuses,
                                    Name = n.Name,
                                    TypeId = n.TypeId
                                }));
                            }
                            catch (System.Exception)
                            {
                                LIteGL.Core.Common.UserMessage.SendAsync(string.Format(PluggersRes.message_profilies_from_file, fileName), MessageBoxImage.Error);
                            }
                            break;
                        }
                    default:
                        {
                            _Profiles = new ObservableCollection<CheckedProfile>(Fb.Profile.LoadFromFile(fileName).ProfileOrder().Select(n => new CheckedProfile
                            {
                                Id = n.Id,
                                IsChecked = false,
                                Locuses = n.Locuses,
                                Name = n.Name
                            }));
                            break;
                        }
                }
            }
            finally
            {
                Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
            }
        }

        public ProfileFromFileVM(IEnumerable<Profile> profiles)
        {
            Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;
            try
            {
                _Profiles = new ObservableCollection<CheckedProfile>(profiles.ProfileOrder().Select(n => new CheckedProfile
                {
                    Id = n.Id,
                    IsChecked = false,
                    Locuses = n.Locuses,
                    Name = n.Name,
                    TypeId = n.TypeId
                }));
            }
            finally
            {
                Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
            }
        }

        public ProfileFromFileVM() { }

        #endregion


        #region Propertes

        /// <summary>
        /// Полный список аллелей возможных для выбранного локуса
        /// </summary>
        private ObservableCollection<CheckedProfile> _Profiles;
        public ObservableCollection<CheckedProfile> Profiles
        {
            get => _Profiles;
            set { _Profiles = value; OnPropertyChanged("Profiles"); }
        }

        #endregion

        #region Command
        /// <summary>
        /// Выбранные профили становятся не выбранными и наоборот
        /// </summary>
        private ActionCommand<object> revertCommand;
        public ActionCommand<object> RevertCommand => revertCommand ?? (revertCommand = new ActionCommand<object>(this,
            obj =>
            {
                Profiles.ToList().ForEach(n => n.IsChecked = !n.IsChecked);
                IsEnabled = _Profiles.Any(n => n.IsChecked);
            }, obj => _Profiles.Count() > 0
        ));

        /// <summary>
        /// Для всех профилей устанавливает состояние checkbox в false
        /// </summary>
        private ActionCommand<object> deSelectAllCommand;
        public ActionCommand<object> DeSelectAllCommand => deSelectAllCommand ?? (deSelectAllCommand = new ActionCommand<object>(this,
            obj =>
            {
                Profiles.ToList().ForEach(n => n.IsChecked = false);
                IsEnabled = false;
            },
            obj => _Profiles.Any(n => n.IsChecked)
        ));

        /// <summary>
        /// Для всех профилей устанавливает состояние checkbox в true
        /// </summary>
        private ActionCommand<object> selectAllCommand;
        public ActionCommand<object> SelectAllCommand => selectAllCommand ?? (selectAllCommand = new ActionCommand<object>(this,
            obj =>
            {
                Profiles.ToList().ForEach(n => n.IsChecked = true);
                IsEnabled = true;
            },
            obj => _Profiles.Any(n => !n.IsChecked)
        ));

        /// <summary>
        /// Изменяет доступность кнопки OK на IsEnabled = true, если есть выбранные профили
        /// </summary>
        private AllwaysExecCommand<object> selectLocusCommand;
        public AllwaysExecCommand<object> SelectLocusCommand => selectLocusCommand ?? (selectLocusCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                IsEnabled = _Profiles.Any(n => n.IsChecked);
            }, this));

        #endregion

    }
}
