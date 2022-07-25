using LIteGL.Core.MVVM;
using LiteGL.CommonSet;
using LiteGL.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LiteGL.ViewModels
{
    public class ProfileFromFile3VM : CustomDialogVM
    {
        #region Constructor && Properties

        public ProfileFromFile3VM(IEnumerable<Profile> profiles, bool isModal = true) : base(isModal)
        {
            _ProfilesIKL = new ObservableCollection<CheckedProfile>(profiles.Select(n => new CheckedProfile(n)));
            _ProfilesIK2 = new ObservableCollection<CheckedProfile>(profiles.Select(n => new CheckedProfile(n)));
            _ProfilesDNA = new ObservableCollection<CheckedProfile>(profiles.Select(n => new CheckedProfile(n)));
        }

        private ObservableCollection<CheckedProfile> _ProfilesIKL;
        public ObservableCollection<CheckedProfile> ProfilesIKL
        {
            get => _ProfilesIKL;
            set { _ProfilesIKL = value; OnPropertyChanged("ProfilesIKL"); }
        }
        
        private ObservableCollection<CheckedProfile> _ProfilesIK2;
        public ObservableCollection<CheckedProfile> ProfilesIK2
        {
            get => _ProfilesIK2;
            set { _ProfilesIK2 = value; OnPropertyChanged("ProfilesIK2"); }
        }

        private ObservableCollection<CheckedProfile> _ProfilesDNA;
        public ObservableCollection<CheckedProfile> ProfilesDNA
        {
            get => _ProfilesDNA;
            set { _ProfilesDNA = value; OnPropertyChanged("ProfilesDNA"); }
        }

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

        private RelayCommand revertCommand;
        public RelayCommand RevertCommand => revertCommand ?? (revertCommand = new RelayCommand(
            obj =>
            {
                if (obj is string s)
                {
                    switch (s)
                    {
                        case "IK2":
                            ProfilesIK2.ToList().ForEach(n => n.IsChecked = !n.IsChecked);
                            break;
                        case "DNA":
                            ProfilesDNA.ToList().ForEach(n => n.IsChecked = !n.IsChecked);
                            break;
                        case "IKL":
                            ProfilesIKL.ToList().ForEach(n => n.IsChecked = !n.IsChecked);
                            break;
                    }
                    IsEnabled = _ProfilesIK2.Union(_ProfilesDNA).Union(ProfilesIKL).Any(n => n.IsChecked);
                }
            }));

        private RelayCommand deSelectAllCommand;
        public RelayCommand DeSelectAllCommand => deSelectAllCommand ?? (deSelectAllCommand = new RelayCommand(
            obj =>
            {
                if (obj is string s)
                {
                    switch (s)
                    {
                        case "DNA":
                            ProfilesDNA.ToList().ForEach(n => n.IsChecked = false);
                            break;
                        case "IK2":
                            ProfilesIK2.ToList().ForEach(n => n.IsChecked = false);
                            break;
                        case "IKL":
                            ProfilesIKL.ToList().ForEach(n => n.IsChecked = false);
                            break;
                    }
                }
                IsEnabled = false;
            },
            obj => ProfilesDNA.Union(ProfilesIK2).Union(ProfilesIKL).Any(n => n.IsChecked)
        ));

        private RelayCommand selectAllCommand;
        public RelayCommand SelectAllCommand => selectAllCommand ?? (selectAllCommand = new RelayCommand(
            obj =>
            {
                if (obj is string s)
                {
                    switch (s)
                    {
                        case "DNA":
                            ProfilesDNA.ToList().ForEach(n => n.IsChecked = true);
                            break;
                        case "IKL":
                            ProfilesIKL.ToList().ForEach(n => n.IsChecked = true);
                            break;
                        case "IK2":
                            ProfilesIK2.ToList().ForEach(n => n.IsChecked = true);
                            break;
                    }
                }
                IsEnabled = true;
            },
            obj => ProfilesDNA.Union(ProfilesIKL).Union(ProfilesIK2).Any(n => !n.IsChecked)
        ));

        /// <summary>
        /// Изменяет доступность кнопки OK на IsEnabled = true, если есть выбранные профили
        /// </summary>
        private RelayCommand selectLocusCommand;
        public RelayCommand SelectLocusCommand => selectLocusCommand ?? (selectLocusCommand = new RelayCommand(
            obj =>
            {
                IsEnabled = ProfilesDNA.Union(ProfilesIKL).Union(ProfilesIK2).Any(n => n.IsChecked);
            }));

        /// <summary>
        /// Получение справки о форме загрузки профилей из файла
        /// </summary>
        private RelayCommand helpCommand;
        public RelayCommand HelpCommand => helpCommand ?? (helpCommand = new RelayCommand(
            obj =>
            {
                System.Windows.Forms.Help.ShowHelp(null, Common.Help.File, HelpNavigator.Topic, Common.Help.SelectProfile3m);
            }));

        #endregion
    }
}
