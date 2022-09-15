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
using LiteGL.Reports;
using System.Windows;
using core = LIteGL.Core;
using System.IO;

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

        public ObservableCollection<LoadedCard> LoadedCards { get; set; } = new ObservableCollection<LoadedCard>();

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
        public ActionCommand<string> SelectAllCommand => selectAllCommand ?? (selectAllCommand = new ActionCommand<string>(this,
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

        private ActionCommand<object> _SelectAllCardCommand;
        public ActionCommand<object> SelectAllCardCommand => _SelectAllCardCommand ?? (_SelectAllCardCommand = new ActionCommand<object>(this,
           s =>
           {
               LoadedCards.ToList().ForEach(n => n.IsChecked = true);

               IsEnabled = true;
           },
           obj => LoadedCards.Any(n => !n.IsChecked)
       ));

        private ActionCommand<object> _DeSelectAllCardCommand;
        public ActionCommand<object> DeSelectAllCardCommand => _DeSelectAllCardCommand ?? (_DeSelectAllCardCommand = new ActionCommand<object>(this,
            s =>
            {
                LoadedCards.ToList().ForEach(n => n.IsChecked = false);

                IsEnabled = false;
            },
            obj => LoadedCards.Any(n => n.IsChecked)
        ));

        private ActionCommand<object> _RevertCardCommand;
        public ActionCommand<object> RevertCardCommand => _RevertCardCommand ?? (_RevertCardCommand = new ActionCommand<object>(this,
            obj =>
            {
                LoadedCards.ToList().ForEach(n => n.IsChecked = !n.IsChecked);

                IsEnabled = LoadedCards.Any(n => n.IsChecked);

            },
            obj => LoadedCards.Count() > 0
         ));

        private AllwaysExecCommand<object> _LoadCardCommand;
        public AllwaysExecCommand<object> LoadCardCommand => _LoadCardCommand ?? (_LoadCardCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                Dialog = new OpenFolderDialogVM
                {
                    ShowNewFolderButton = true,
                    RootFolder = Environment.SpecialFolder.Desktop,
                    Description = Common.Res.MainWindow_UnloadCardExcel,
                };

                if (Dialog is OpenFolderDialogVM dlg && dlg.Result == true)
                {
                    LoadedCards.Clear();
                    foreach (string cardPath in Directory.GetFiles(dlg.SelectedPath))
                    {
                        string cardName = Path.GetFileNameWithoutExtension(cardPath);
                        bool matched = false;
                        bool isSmes = false;
                        bool isMediumSmes = false;
                        bool isLargeSmes = false;
                        Profile p = null;
                        foreach (Profile profile in ProfilesDNA.Union(ProfilesIKL).Union(ProfilesIK2))
                        {
                            if (cardName.Contains(profile.Name))
                            {
                                matched = true;
                                isLargeSmes = profile.IsLageSmes;
                                isMediumSmes = profile.IsMediumSmes;
                                isSmes = profile.IsSmes;
                                p = profile;
                                break;
                            }
                        }
                        LoadedCards.Add(
                            new LoadedCard
                            {
                                Name = cardName,
                                IsChecked = false,
                                Path = cardPath,
                                IsMatched = matched,
                                IsSmes = isSmes,
                                IsMediumSmes = isMediumSmes,
                                IsLageSmes = isLargeSmes,
                                Profile = p
                            });
                    };
                }

            }, this));

        /// <summary>
        /// Изменяет доступность кнопки OK на IsEnabled = true, если есть выбранные профили
        /// </summary>
        private AllwaysExecCommand<object> selectLocusCommand;
        public AllwaysExecCommand<object> SelectLocusCommand =>
            selectLocusCommand ?? (selectLocusCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                IsEnabled = ProfilesDNA.Union(ProfilesIKL).Union(ProfilesIK2).Any(n => n.IsChecked) || LoadedCards.Any(n=>n.IsChecked);
            }, this));

        #endregion
    }
}
