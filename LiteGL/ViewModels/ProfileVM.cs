using LIteGL.Core.MVVM;
using LiteGL.CommonSet;
using LiteGL.Data;
using LiteGL.Handlers;
using LiteGL.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using System.Windows.Forms;
using System.Windows.Input;
using Cursors = System.Windows.Input.Cursors;
using MessageBox = System.Windows.MessageBox;
using WarningException = LiteGL.CommonSet.WarningException;
using LIteGL.Core.Ordinary;

namespace LiteGL.ViewModels
{
    public class ProfileVM : BaseVM, IObserverLg<MessageInfo>
    {

        public ProfileVM(bool isModal = true) : base(isModal)
        {
            ViewProfiles = new ListCollectionView(Profiles);
            ViewProfiles.CurrentChanged += (object sender, EventArgs e) => { IsSelectedProfile = ViewProfiles.CurrentItem != null; };
            ViewProfiles.CustomSort = new SystemAlphaNumberComparer();
            ViewProfiles.SortDescriptions.Add(new SortDescription("TypeId", ListSortDirection.Ascending));
            ViewProfiles.SortDescriptions.Add(new SortDescription("Name", ListSortDirection.Ascending));
        }

        #region Properties

        public string Title => Common.Res.ProfileWindow_Title;

        /// <summary>
        /// Список профилей
        /// </summary>
        private ObservableCollection<Profile> _Profiles = new ObservableCollection<Profile>(Fb.Profile.Load());
        public ObservableCollection<Profile> Profiles
        {
            get => _Profiles;
            set { _Profiles = value; OnPropertyChanged("Profile"); }
        }

        public ListCollectionView ViewProfiles { get; }

        private bool _IsSelectedProfile = false;
        public bool IsSelectedProfile { get => _IsSelectedProfile; set { _IsSelectedProfile = value; OnPropertyChanged("IsSelectedProfile"); } }

        #endregion

        #region Command

        private AllwaysExecCommand<object> _ImportCommand;
        public AllwaysExecCommand<object> ImportCommand => 
            _ImportCommand ?? (_ImportCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                var dlg = new OpenFileDialogVM
                {
                    Title = Common.Res.OpenGenotypeFile_Title,
                    Filter = "Experts files (*.exp)|*.exp|All files (*.*)|*.*",
                    Multiselect = false
                };

                if (dlg.Show(Dialog))
                {
                    ProfileStore ps = ProfileStore.Load(dlg.FileName);

                    CreateDialog(new ProfileFromFileVM(ps.Profiles)
                    {
                        Caption = Common.Res.ProfileFromFileWindow_Title,

                        OnOk = (sender) =>
                        {
                            Mouse.OverrideCursor = Cursors.Wait;
                            try
                            {
                                if (sender is ProfileFromFileVM pvm)
                                    ProfileHandler.Item.ImprotExpertFromFile(Profile.CheckAndRenameControlExperts(_Profiles, pvm.Profiles.Where(n => n.IsChecked)));

                                sender.CloseDialog();
                            }
                            finally
                            {
                                Mouse.OverrideCursor = Cursors.Arrow;
                            }
                        },

                        OnCancel = (sender) =>
                        {
                            sender.CloseDialog();
                        }
                    });
                }
            }));

        private AllwaysExecCommand<object> _ExportCommand;
        public AllwaysExecCommand<object> ExportCommand => 
            _ExportCommand ?? (_ExportCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                CreateDialog(new ProfileFromFileVM(_Profiles)
                {
                    Caption = Common.Res.ProfileFromFileWindow_Title,

                    OnOk = (sender) =>
                    {
                        Mouse.OverrideCursor = Cursors.Wait;
                        try
                        {
                            if (sender is ProfileFromFileVM pvm)
                            {
                                var dlg = new SaveFileDialogVM
                                {
                                    Title = Common.Res.OpenGenotypeFile_Title,
                                    Filter = "Experts files (*.exp)|*.exp|All files (*.*)|*.*",
                                    Multiselect = false,
                                    FileName = $"exp_{DateTime.Now:dd.MM.yyyy}"
                                };

                                if (dlg.Show(Dialog))
                                {
                                    ProfileStore.Save(new ProfileStore
                                    {
                                        Name = dlg.FileName,
                                        Profiles = pvm.Profiles.Where(n => n.IsChecked).Select(n => new Profile(n)).ToArray()
                                    }, dlg.FileName);

                                    Caption = $"{Common.Res.MainWindow_Title}";
                                }
                            }
                            sender.CloseDialog();
                        }
                        finally
                        {
                            Mouse.OverrideCursor = Cursors.Arrow;
                        }
                    },

                    OnCancel = (sender) =>
                    {
                        sender.CloseDialog();
                    }
                });
            }));

        /// <summary>
        /// Загрузка профилией из файла
        /// </summary>
        private AllwaysExecCommand<object> _LoadProfileCommand;
        public AllwaysExecCommand<object> LoadProfileCommand => 
            _LoadProfileCommand ?? (_LoadProfileCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                var dlg = new OpenFileDialogVM
                {
                    Title = Common.Res.OpenGenotypeFile_Title,
                    Filter = Common.Routing.GetFilterForFiles(FileStruct.GetFileExt()),
                    Multiselect = false
                };

                if (dlg.Show(Dialog))
                {
                    CreateDialog(new ProfileFromFileVM(dlg.FileName)
                    {
                        Caption = Common.Res.ProfileFromFileWindow_Title,

                        OnOk = (sender) =>
                        {
                            Mouse.OverrideCursor = Cursors.Wait;
                            try
                            {
                                if (sender is ProfileFromFileVM pvm)
                                    ProfileHandler.Item.AddProfileFromFile(pvm.Profiles.Where(n => n.IsChecked));

                                sender.CloseDialog();
                            }
                            finally
                            {
                                Mouse.OverrideCursor = Cursors.Arrow;
                            }
                        },

                        OnCancel = (sender) =>
                        {
                            sender.CloseDialog();
                        }
                    });
                }
            }));

        /// <summary>
        /// Добавление нового профиля
        /// </summary>
        private AllwaysExecCommand<object> _AddProfileCommand;
        public AllwaysExecCommand<object> AddProfileCommand => 
            _AddProfileCommand ?? (_AddProfileCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                CreateDialog(new ProfileDialogVM
                {
                    Caption = Common.Res.ProfileWindow_AddProfile,
                    IsEnabled = false,

                    OnOk = (sender) =>
                    {
                        Mouse.OverrideCursor = Cursors.Wait;
                        try
                        {
                            if (sender is ProfileDialogVM profileDialog)
                            {
                                Profile profile = new Profile()
                                {
                                    Name = profileDialog.Name,
                                    Locuses = profileDialog.Profile.Locuses,
                                    TypeId = profileDialog.SelectedProfileType.Id
                                };

                                if (!Common.Routing.AbilitySave(profile))
                                    return;


                                ProfileHandler.Item.Add(profile);
                            }
                            sender.CloseDialog();
                        }
                        finally
                        {
                            Mouse.OverrideCursor = Cursors.Arrow;
                        }
                    },

                    OnCancel = (sender) =>
                    {
                        sender.CloseDialog();
                    }
                });
            }));

        /// <summary>
        /// Редкатирование существующего профиля
        /// </summary>
        private ActionCommand<object> _EditProfileCommand;
        public ActionCommand<object> EditProfileCommand => 
            _EditProfileCommand ?? (_EditProfileCommand = new ActionCommand<object>(this,
            obj =>
            {
                CreateDialog(new ProfileDialogVM(ViewProfiles.CurrentItem as Profile)
                {
                    Caption = Common.Res.ProfileWindow_EditProfile,
                    IsEnabled = false,

                    OnOk = (sender) =>
                    {
                        Mouse.OverrideCursor = Cursors.Wait;
                        try
                        {
                            ProfileDialogVM pd = sender as ProfileDialogVM;

                            Profile p = new Profile()
                            {
                                Name = pd.Name,
                                Locuses = pd.Profile.Locuses,
                                TypeId = pd.SelectedProfileType.Id
                            };


                            if (!Common.Routing.AbilitySave(p))
                                return;

                            // Если это профиль вязытый из файла, то его нужно сохранить в базе данных
                            if ((ViewProfiles.CurrentItem as Profile).TypeId == ProfileType.ID_FROM_FILE)
                            {
                                // Проверяем возможность сохранения профиля
                                if (!Common.Routing.AbilitySave(p))
                                    return;

                                ProfileHandler.Item.Add(p);
                            }
                            else
                            {
                                p.Id = (ViewProfiles.CurrentItem as Profile).Id;
                                ProfileHandler.Item.Edit(p);
                            }

                            sender.CloseDialog();
                        }
                        finally
                        {
                            Mouse.OverrideCursor = Cursors.Arrow;
                        }
                    },

                    OnCancel = (sender) =>
                    {
                        sender.CloseDialog();
                    }
                });
            }, 
            obj => ViewProfiles.CurrentItem != null));

        /// <summary>
        /// Удаление существующего локуса
        /// </summary>
        private AllwaysExecCommand<List<Profile>> _DeleteProfileCommand;
        public AllwaysExecCommand<List<Profile>> DeleteProfileCommand => 
            _DeleteProfileCommand ?? (_DeleteProfileCommand = new AllwaysExecCommand<List<Profile>>(
            profile =>
            {
                if (Routine.Confirm(
                    profile.Count > 1 ? String.Format(Common.Res.MessageDeleteProfiles, profile.Select(n => n.Name).Aggregate((n, next) => $"{n}, {next}"))
                            : String.Format(Common.Res.MessageDeleteProfile, profile[0].Name),
                    Common.Settings.EnableConfirmProfileDelete) == ConfirmResult.None)
                    return;
                else
                    ProfileHandler.Item.Delete(profile);
                
            }));

        /// <summary>
        /// Получение справки о форме экспертов/контролей
        /// </summary>
        private AllwaysExecCommand<object> helpCommand;
        public AllwaysExecCommand<object> HelpCommand => helpCommand ?? (helpCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                System.Windows.Forms.Help.ShowHelp(null, Common.Help.File, HelpNavigator.Topic, Common.Help.WorkWithBase);
            }));

        #endregion

        #region Observer

        public void OnCompleted()
        {
            //throw new NotImplementedException();
        }
        public void OnError(Exception error)
        {
            //throw new NotImplementedException();
        }
        public void OnNext(MessageInfo value)
        {
            switch (value.MessageType)
            {
                case MessageType.AddProfileFromFile:
                    addProfileFromFile(value);
                    break;
                case MessageType.AddProfile:
                    addProfile(value);
                    break;
                case MessageType.DeleteProfile:
                    deleteProfile(value);
                    break;
                case MessageType.EditProfile:
                    editProfile(value);
                    break;
                case MessageType.AddProfileLocus:
                    addLocusToProfile(value);
                    break;
                case MessageType.DeleteProfileLocus:
                    deleteLocusFromProfile(value);
                    break;
                case MessageType.DeleteAlleleFromProfile:
                    deleteAlleleFromProfile(value);
                    break;
                case MessageType.AddAlleleToProfile:
                    addAlleleToProfile(value);
                    break;
                case MessageType.EditLocus:
                    editLocus(value);
                    break;
                case MessageType.DeleteLocus:
                    deleteLocus(value);
                    break;
                case MessageType.EditAllele:
                    editAllele(value);
                    break;
                case MessageType.DeleteAllele:
                    deleteAllele(value);
                    break;
                case MessageType.OrderLocus:
                    orderLocus(value);
                    break;
                case MessageType.ImportExpertFromFile:
                    importExperts(value);
                    break;
                default:
                    break;
            }
        }

        private void importExperts(MessageInfo value)
        {
            if (value.obj is IEnumerable<Profile> iep)
            {
                List<Profile> lp = new List<Profile>(iep);
                foreach (var item in lp)
                    Profiles.Add(item);
                ViewProfiles.Refresh();
            }

        }
        private void addProfile(MessageInfo value)
        {
            Profile profile = new Profile((Profile)value.obj);

            Profiles.Add(profile);
            ViewProfiles.Refresh();
            ViewProfiles.MoveCurrentTo(profile);
        }
        private void editProfile(MessageInfo value)
        {
            Profile eProfile = new Profile((Profile)value.obj);
            Profile p = _Profiles.Where(n => n.Id == eProfile.Id).FirstOrDefault();
            p.Name = eProfile.Name;
            p.TypeId = eProfile.TypeId;
            p.Locuses = eProfile.Locuses;
            ViewProfiles.Refresh();
            ViewProfiles.MoveCurrentTo(p);
        }
        private void deleteProfile(MessageInfo value)
        {
            int idx = ViewProfiles.CurrentPosition;
            Profile profile = _Profiles.Where(n => n.Id == ((Profile)value.obj).Id).FirstOrDefault();
            _Profiles.Remove(profile);
            ViewProfiles.Refresh();
            if (idx > 1)
                ViewProfiles.MoveCurrentToPosition(idx - 1);
        }
        private void addLocusToProfile(MessageInfo value)
        {
            Profile profile = (Profile)value.obj;
            Locus locus = (Locus)value.obj1;

            _Profiles.Where(n => n.Id == profile.Id).FirstOrDefault().Locuses.Add(locus);
            ViewProfiles.Refresh();
        }
        private void deleteLocusFromProfile(MessageInfo value)
        {
            Profile profile = (Profile)value.obj;
            Locus locus = (Locus)value.obj1;
            Locus dLocus = _Profiles.Where(n => n.Id == profile.Id).First().Locuses.Where(n => n.Id == locus.Id).FirstOrDefault();

            _Profiles.Where(n => n.Id == profile.Id).First().Locuses.Remove(dLocus);
        }
        private void deleteAlleleFromProfile(MessageInfo value)
        {
            Profile profile = (Profile)value.obj;
            Allele allele = (Allele)value.obj1;
            Allele dAllele = _Profiles.Where(n => n.Id == profile.Id).First().Locuses.SelectMany(n => n.Allelies).Where(n => n.Id == allele.Id).FirstOrDefault();

            _Profiles.Where(n => n.Id == profile.Id).First()
                .Locuses.Where(n => n.Id == allele.LocusId).First().Allelies.Remove(dAllele);
        }
        private void addAlleleToProfile(MessageInfo value)
        {
            Profile profile = (Profile)value.obj;
            Allele allele = (Allele)value.obj1;

            _Profiles.Where(n => n.Id == profile.Id).First()
                .Locuses.Where(n => n.Id == allele.LocusId).First()
                .Allelies.Add(allele);
        }
        private void addProfileFromFile(MessageInfo value)
        {
            IEnumerable<Profile> collection = (IEnumerable<Profile>)value.obj;
            foreach (var item in collection)
                _Profiles.Add(item);
        }
        private void editLocus(MessageInfo value)
        {
            Locus locus = (Locus)value.obj;
            foreach (var item in _Profiles.SelectMany(n => n.Locuses).Where(n => n.Id == locus.Id))
            {
                item.Name = locus.Name;
                item.AllowCalc = locus.AllowCalc;
                item.Ord = locus.Ord;
                item.MinFreq = locus.MinFreq;
            }
            ViewProfiles.Refresh();
        }
        private void deleteLocus(MessageInfo value)
        {
            Locus locus = (Locus)value.obj;
            foreach (var item in _Profiles.Where(n => n.Locuses.Any(l => l.Id == locus.Id)))
                item.Locuses.Remove(item.Locuses.Where(n => n.Id == locus.Id).FirstOrDefault());
        }
        private void deleteAllele(MessageInfo value)
        {
            Allele allele = (Allele)value.obj;
            foreach (var item in _Profiles.SelectMany(n => n.Locuses).Where(n => n.Allelies.Any(a => a.Id == allele.Id)))
                item.Allelies.Remove(item.Allelies.Where(n => n.Id == allele.Id).FirstOrDefault());
        }
        private void editAllele(MessageInfo value)
        {
            Allele allele = (Allele)value.obj;
            foreach (var item in _Profiles.SelectMany(n => n.Locuses).SelectMany(n => n.Allelies).Where(n => n.Id == allele.Id))
            {
                item.Name = allele.Name;
                item.Freq = allele.Freq;
            }
        }
        private void orderLocus(MessageInfo value)
        {
            Locus l = (Locus)value.obj;
            Locus l1 = (Locus)value.obj1;
            int l_ord = l.Ord;
            int l1_ord = l1.Ord;

            foreach (var item in _Profiles)
            {
                Locus locus = item.Locuses.Where(n => n.Id == l.Id).FirstOrDefault();
                Locus locus1 = item.Locuses.Where(n => n.Id == l1.Id).FirstOrDefault();

                if (locus != null)
                    locus.Ord = l_ord;
                if (locus1 != null)
                    locus1.Ord = l1_ord;
            }
        }

        #endregion
    }
}
