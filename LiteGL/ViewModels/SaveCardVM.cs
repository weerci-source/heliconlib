using LIteGL.Core.MVVM;
using LiteGL.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiteGL.ViewModels
{
    public class SaveCardVM : CustomDialogVM
    {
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

        private ObservableCollection<CheckedProfile> _ProfilesDNK;
        public ObservableCollection<CheckedProfile> ProfilesDNK
        {
            get => _ProfilesDNK;
            set { _ProfilesDNK = value; OnPropertyChanged("ProfilesDNK"); }
        }

        private bool _IsEnabled;
        public bool IsEnabled { get => _IsEnabled; private set { _IsEnabled = value; OnPropertyChanged("IsEnabled"); } }

        public SaveCardVM(IEnumerable<Profile> profiles, bool isModal = true) : base(isModal)
        {
            _ProfilesIKL = new ObservableCollection<CheckedProfile>(profiles.Select(n => new CheckedProfile(n)));
            _ProfilesIK2 = new ObservableCollection<CheckedProfile>(profiles.Select(n => new CheckedProfile(n)));
            _ProfilesDNK = new ObservableCollection<CheckedProfile>(profiles.Select(n => new CheckedProfile(n)));
        }

        /// <summary>
        /// Для всех карточек устнавливает состояние выбран
        /// </summary>
        private AllwaysExecCommand _CheckAllCommand;
        public AllwaysExecCommand CheckAllCommand => _CheckAllCommand ?? (_CheckAllCommand = new AllwaysExecCommand(
            obj =>
            {
                if (obj is string s)
                {
                    switch (s)
                    {
                        case "ikl":
                            ProfilesIKL.ToList().ForEach(n => n.IsChecked = true);
                            break;
                        case "ik2":
                            ProfilesIK2.ToList().ForEach(n => n.IsChecked = true);
                            break;
                        case "dnk":
                            ProfilesDNK.ToList().ForEach(n => n.IsChecked = true);
                            break;
                    }
                    IsEnabled = true;
                }
            }
        ));

        /// <summary>
        /// Для всех карточек устанавливает состояние checkbox в false
        /// </summary>
        private AllwaysExecCommand _UncheckAllCommand;
        public AllwaysExecCommand UncheckAllCommand => _UncheckAllCommand ?? (_UncheckAllCommand = new AllwaysExecCommand(
            obj =>
            {
                if (obj is string s)
                {
                    switch (s)
                    {
                        case "ikl":
                            ProfilesIKL.ToList().ForEach(n => n.IsChecked = false);
                            break;
                        case "ik2":
                            ProfilesIK2.ToList().ForEach(n => n.IsChecked = false);
                            break;
                        case "dnk":
                            ProfilesDNK.ToList().ForEach(n => n.IsChecked = false);
                            break;
                    }
                    IsEnabled = CheckSelectedProfile();
                }
            }
        ));

        /// <summary>
        /// Выбранные карточки становятся не выбранными и наоборот
        /// </summary>
        private AllwaysExecCommand _ReverseCommand;
        public AllwaysExecCommand ReverseCommand => _ReverseCommand ?? (_ReverseCommand = new AllwaysExecCommand(
            obj =>
            {
                if (obj is string s)
                {
                    switch (s)
                    {
                        case "ikl":
                            ProfilesIKL.ToList().ForEach(n => n.IsChecked = !n.IsChecked);
                            break;
                        case "ik2":
                            ProfilesIK2.ToList().ForEach(n => n.IsChecked = !n.IsChecked);
                            break;
                        case "dnk":
                            ProfilesDNK.ToList().ForEach(n => n.IsChecked = !n.IsChecked);
                            break;
                    }
                    IsEnabled = CheckSelectedProfile();
                }
            }));

        /// <summary>
        /// Обработка выбора (снятия выбора) одного из профилей
        /// </summary>
        private AllwaysExecCommand _CheckProfileCommand;
        public AllwaysExecCommand CheckProfileCommand => _CheckProfileCommand ?? (_CheckProfileCommand = new AllwaysExecCommand(
            obj =>
            {
                if (obj is bool isChecked)
                {
                    IsEnabled = isChecked || CheckSelectedProfile();
                }
            }
         ));

        private bool CheckSelectedProfile()
        {
            return ProfilesIKL.Concat(ProfilesIK2).Concat(ProfilesDNK).Any(n => n.IsChecked);
        }

    }
}
