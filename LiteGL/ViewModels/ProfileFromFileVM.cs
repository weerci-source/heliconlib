using LIteGL.Core.MVVM;
using LiteGL.CommonSet;
using LiteGL.Data;
using LiteGL.Model;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Input;

namespace LiteGL.ViewModels
{
    public class ProfileFromFileVM : CustomDialogVM
    {
        public ProfileFromFileVM(string fileName)
        {
            Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;
            try
            {
                _Profiles = new ObservableCollection<CheckedProfile>(Fb.Profile.LoadFromFile(fileName).ProfileOrder().Select(n => new CheckedProfile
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

        /// <summary>
        /// Задает доступность кнопки Ok
        /// </summary>
        private bool isEnabled;
        public bool IsEnabled
        {
            get => isEnabled;
            set
            {
                if (isEnabled != value)
                {
                    isEnabled = value;
                    OnPropertyChanged("IsEnabled");
                }
            }
        }

        #endregion

        #region Command
        /// <summary>
        /// Выбранные профили становятся не выбранными и наоборот
        /// </summary>
        private RelayCommand revertCommand;
        public RelayCommand RevertCommand => revertCommand ?? (revertCommand = new RelayCommand(
            obj =>
            {
                Profiles.ToList().ForEach(n => n.IsChecked = !n.IsChecked);
                IsEnabled = _Profiles.Any(n => n.IsChecked);
            }, obj => _Profiles.Count() > 0
        ));

        /// <summary>
        /// Для всех профилей устанавливает состояние checkbox в false
        /// </summary>
        private RelayCommand deSelectAllCommand;
        public RelayCommand DeSelectAllCommand => deSelectAllCommand ?? (deSelectAllCommand = new RelayCommand(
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
        private RelayCommand selectAllCommand;
        public RelayCommand SelectAllCommand => selectAllCommand ?? (selectAllCommand = new RelayCommand(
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
        private RelayCommand selectLocusCommand;
        public RelayCommand SelectLocusCommand => selectLocusCommand ?? (selectLocusCommand = new RelayCommand(
            obj =>
            {
                IsEnabled = _Profiles.Any(n => n.IsChecked);
            }));

        /// <summary>
        /// Получение справки о форме загрузки профилей из файла
        /// </summary>
        private RelayCommand helpCommand;
        public RelayCommand HelpCommand => helpCommand ?? (helpCommand = new RelayCommand(
            obj =>
            {
                System.Windows.Forms.Help.ShowHelp(null, Common.Help.File, HelpNavigator.Topic, Common.Help.SelectProfile);
            }));

        #endregion

    }
}
