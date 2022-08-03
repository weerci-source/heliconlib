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
    public class ProfileFromFile3VM : BaseVM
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

        private AllwaysExecCommand<string> revertCommand;
        public AllwaysExecCommand<string> RevertCommand =>
            revertCommand ?? (revertCommand = new AllwaysExecCommand<string>(
            s =>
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

            }));

        private ActionCommand<string> deSelectAllCommand;
        public ActionCommand<string> DeSelectAllCommand =>
            deSelectAllCommand ?? (deSelectAllCommand = new ActionCommand<string>(this,
            s =>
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

                IsEnabled = false;
            },
            obj => ProfilesDNA.Union(ProfilesIK2).Union(ProfilesIKL).Any(n => n.IsChecked)
        ));

        private ActionCommand<string> selectAllCommand;
        public ActionCommand<string> SelectAllCommand =>
            selectAllCommand ?? (selectAllCommand = new ActionCommand<string>(this,
            s =>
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

                IsEnabled = true;
            },
            obj => ProfilesDNA.Union(ProfilesIKL).Union(ProfilesIK2).Any(n => !n.IsChecked)
        ));

        /// <summary>
        /// Изменяет доступность кнопки OK на IsEnabled = true, если есть выбранные профили
        /// </summary>
        private AllwaysExecCommand<object> selectLocusCommand;
        public AllwaysExecCommand<object> SelectLocusCommand => 
            selectLocusCommand ?? (selectLocusCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                IsEnabled = ProfilesDNA.Union(ProfilesIKL).Union(ProfilesIK2).Any(n => n.IsChecked);
            }));

        /// <summary>
        /// Получение справки о форме загрузки профилей из файла
        /// </summary>
        private AllwaysExecCommand<object> helpCommand;
        public AllwaysExecCommand<object> HelpCommand => 
            helpCommand ?? (helpCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                System.Windows.Forms.Help.ShowHelp(null, Common.Help.File, HelpNavigator.Topic, Common.Help.SelectProfile3m);
            }));

        #endregion
    }
}
