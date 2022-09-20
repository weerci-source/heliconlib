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
using LIteGL.Core.Observer;

namespace LiteGL.ViewModels
{
    public class ProfileVM : BaseVM
    {


        public ProfileVM(System.Collections.IList list = null) : base(true)
        {

            ViewProfiles = new ListCollectionView(Profiles);
            ViewProfiles.CurrentChanged += (object sender, EventArgs e) => { IsSelectedProfile = ViewProfiles.CurrentItem != null; };
            ViewProfiles.CustomSort = new SystemAlphaNumberComparer();
            ViewProfiles.SortDescriptions.Add(new SortDescription("TypeId", ListSortDirection.Ascending));
            ViewProfiles.SortDescriptions.Add(new SortDescription("Name", ListSortDirection.Ascending));

            if (list != null && list.Count > 0)
                ProfileHandler.Item.AddProfileFromFile(list.Cast<Profile>());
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
        public AllwaysExecCommand<object> ImportCommand => _ImportCommand ?? (_ImportCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                Dialog = new OpenFileDialogVM
                {
                    Title = Common.Res.OpenGenotypeFile_Title,
                    Filter = "Experts files (*.exp)|*.exp|All files (*.*)|*.*",
                    Multiselect = false
                };

                if (Dialog is OpenFileDialogVM dlg && dlg.Result == true)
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

                                CloseDialog();
                            }
                            finally
                            {
                                Mouse.OverrideCursor = Cursors.Arrow;
                            }
                        },

                        OnCancel = (sender) =>
                        {
                            CloseDialog();
                        }
                    });
                }
            }));

        private ActionCommand<object> _ExportCommand;
        public ActionCommand<object> ExportCommand => _ExportCommand ?? (_ExportCommand = new ActionCommand<object>(this,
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
                                IEnumerable<CheckedProfile> notUnloaded = pvm.Profiles.Where(n => n.TypeId == 0);

                                if (notUnloaded.Count() > 0 &&
                                    UserMessage.Get.SendAndWait(String.Format(
                                        PluggersRes.profile_not_all_files_import,
                                        notUnloaded.Select(n => n.Name).Aggregate((n, next) => $"{n}, {next}"))) == MessageBoxResult.Cancel)
                                    return;

                                var unloaded = pvm.Profiles.Where(n => n.IsChecked && n.TypeId != 0);

                                if (unloaded.Count() == 0)
                                {
                                    UserMessage.Get.SendSilence(PluggersRes.profile_not_loaded_profiles);
                                    return;
                                };

                                Dialog = new SaveFileDialogVM
                                {
                                    Title = Common.Res.OpenGenotypeFile_Title,
                                    Filter = "Experts files (*.exp)|*.exp|All files (*.*)|*.*",
                                    Multiselect = false,
                                    FileName = $"exp_{DateTime.Now:dd.MM.yyyy}"
                                };

                                if (Dialog is SaveFileDialogVM dlg && dlg.Result == true)
                                {
                                    ProfileStore.Save(new ProfileStore
                                    {
                                        Name = dlg.FileName,
                                        Profiles = pvm.Profiles.Where(n => n.IsChecked && n.TypeId != 0).Select(n => new Profile(n)).ToArray()
                                    }, dlg.FileName);

                                    UserMessage.Get.Send(string.Format(PluggersRes.message_profilies_loaded, dlg.FileName), MessageBoxImage.Information);
                                    //Caption = $"{Common.Res.MainWindow_Title}";
                                }
                            }
                            CloseDialog();
                        }
                        finally
                        {
                            Mouse.OverrideCursor = Cursors.Arrow;
                        }
                    },

                    OnCancel = (sender) =>
                    {
                        CloseDialog();
                    }
                });
            }, obj => ViewProfiles.Count > 0));

        /// <summary>
        /// Загрузка профилией из файла
        /// </summary>
        private AllwaysExecCommand<object> _LoadProfileCommand;
        public AllwaysExecCommand<object> LoadProfileCommand => _LoadProfileCommand ?? (_LoadProfileCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                Dialog = new OpenFileDialogVM
                {
                    Title = Common.Res.OpenGenotypeFile_Title,
                    Filter = $"{string.Format(PluggersRes.win_open_files_filter, "(*.txt; *.csv; *.mgc) | *.txt;*csv;*mgc")}{PluggersRes.win_open_files_filter_all}",
                    Multiselect = false
                };

                if (Dialog is OpenFileDialogVM dlg && dlg.Result == true)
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
                                {
                                    IEnumerable<CheckedProfile> loadedProfiles = pvm.Profiles.Where(n => n.IsChecked);
                                    loadedProfiles.ToList().ForEach(n => n.Name = n.Name + PluggersRes.profile_not_saved_profile);
                                    
                                    ProfileHandler.Item.AddProfileFromFile(pvm.Profiles.Where(n => n.IsChecked));
                                };

                                CloseDialog();
                            }
                            finally
                            {
                                Mouse.OverrideCursor = Cursors.Arrow;
                            }
                        },

                        OnCancel = (sender) =>
                        {
                            CloseDialog();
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
                            CloseDialog();
                        }
                        finally
                        {
                            Mouse.OverrideCursor = Cursors.Arrow;
                        }
                    },

                    OnCancel = (sender) =>
                    {
                        CloseDialog();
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

                                // Удаляем суффикс о не сохраненности профиля
                                if (p.Name.Contains(PluggersRes.profile_not_saved_profile))
                                    p.Name = p.Name.Replace(PluggersRes.profile_not_saved_profile, "").Trim();
                                
                                ProfileHandler.Item.Add(p);
                                
                                // Удаляем профиль, на основе которого создан новый, из списка профилей
                                ViewProfiles.Remove(ViewProfiles.CurrentItem);
                            }
                            else
                            {
                                p.Id = (ViewProfiles.CurrentItem as Profile).Id;
                                ProfileHandler.Item.Edit(p);
                            }

                            CloseDialog();
                        }
                        finally
                        {
                            Mouse.OverrideCursor = Cursors.Arrow;
                        }
                    },

                    OnCancel = (sender) =>
                    {
                        CloseDialog();
                    }
                });
            },
            obj => ViewProfiles.CurrentItem != null));

        /// <summary>
        /// Удаление существующего локуса
        /// </summary>
        private AllwaysExecCommand<System.Collections.IList> _DeleteProfileCommand;
        public AllwaysExecCommand<System.Collections.IList> DeleteProfileCommand => _DeleteProfileCommand ?? (_DeleteProfileCommand = new AllwaysExecCommand<System.Collections.IList>(
            obj =>
            {
                List<Profile> profiles = obj.Cast<Profile>().ToList();
                string msg = profiles.Count > 1 ? String.Format(Common.Res.MessageDeleteProfiles, profiles.Select(n => n.Name).Aggregate((n, next) => $"{n}, {next}"))
                            : String.Format(Common.Res.MessageDeleteProfile, profiles[0].Name);
                if (Routine.Confirm(msg, Common.Settings.EnableConfirmProfileDelete) == ConfirmResult.No)
                    return;
                else
                    ProfileHandler.Item.Delete(profiles);
            }));


        #endregion

        #region Observer

        public override void OnNext(SysMessageInfo value)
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

        private void importExperts(SysMessageInfo value)
        {
            if (value.obj is IEnumerable<Profile> iep)
            {
                List<Profile> lp = new List<Profile>(iep);
                foreach (var item in lp)
                    Profiles.Add(item);
                ViewProfiles.Refresh();
            }

        }
        private void addProfile(SysMessageInfo value)
        {
            Profile profile = new Profile((Profile)value.obj);

            Profiles.Add(profile);
            ViewProfiles.Refresh();
            ViewProfiles.MoveCurrentTo(profile);
        }
        private void editProfile(SysMessageInfo value)
        {
            Profile eProfile = new Profile((Profile)value.obj);
            Profile p = _Profiles.Where(n => n.Id == eProfile.Id).FirstOrDefault();
            p.Name = eProfile.Name;
            p.TypeId = eProfile.TypeId;
            p.Locuses = eProfile.Locuses;
            ViewProfiles.Refresh();
            ViewProfiles.MoveCurrentTo(p);
        }
        private void deleteProfile(SysMessageInfo value)
        {
            int idx = ViewProfiles.CurrentPosition;
            Profile profile = _Profiles.Where(n => n.Id == ((Profile)value.obj).Id).FirstOrDefault();
            _Profiles.Remove(profile);
            ViewProfiles.Refresh();
            if (idx > 1)
                ViewProfiles.MoveCurrentToPosition(idx - 1);
        }
        private void addLocusToProfile(SysMessageInfo value)
        {
            Profile profile = (Profile)value.obj;
            Locus locus = (Locus)value.obj1;

            _Profiles.Where(n => n.Id == profile.Id).FirstOrDefault().Locuses.Add(locus);
            ViewProfiles.Refresh();
        }
        private void deleteLocusFromProfile(SysMessageInfo value)
        {
            Profile profile = (Profile)value.obj;
            Locus locus = (Locus)value.obj1;
            Locus dLocus = _Profiles.Where(n => n.Id == profile.Id).First().Locuses.Where(n => n.Id == locus.Id).FirstOrDefault();

            _Profiles.Where(n => n.Id == profile.Id).First().Locuses.Remove(dLocus);
        }
        private void deleteAlleleFromProfile(SysMessageInfo value)
        {
            Profile profile = (Profile)value.obj;
            Allele allele = (Allele)value.obj1;
            Allele dAllele = _Profiles.Where(n => n.Id == profile.Id).First().Locuses.SelectMany(n => n.Allelies).Where(n => n.Id == allele.Id).FirstOrDefault();

            _Profiles.Where(n => n.Id == profile.Id).First()
                .Locuses.Where(n => n.Id == allele.LocusId).First().Allelies.Remove(dAllele);
        }
        private void addAlleleToProfile(SysMessageInfo value)
        {
            Profile profile = (Profile)value.obj;
            Allele allele = (Allele)value.obj1;

            _Profiles.Where(n => n.Id == profile.Id).First()
                .Locuses.Where(n => n.Id == allele.LocusId).First()
                .Allelies.Add(allele);
        }
        private void addProfileFromFile(SysMessageInfo value)
        {
            IEnumerable<Profile> collection = (IEnumerable<Profile>)value.obj;
            foreach (var item in collection)
                _Profiles.Add(item);
        }
        private void editLocus(SysMessageInfo value)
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
        private void deleteLocus(SysMessageInfo value)
        {
            Locus locus = (Locus)value.obj;
            foreach (var item in _Profiles.Where(n => n.Locuses.Any(l => l.Id == locus.Id)))
                item.Locuses.Remove(item.Locuses.Where(n => n.Id == locus.Id).FirstOrDefault());
        }
        private void deleteAllele(SysMessageInfo value)
        {
            Allele allele = (Allele)value.obj;
            foreach (var item in _Profiles.SelectMany(n => n.Locuses).Where(n => n.Allelies.Any(a => a.Id == allele.Id)))
                item.Allelies.Remove(item.Allelies.Where(n => n.Id == allele.Id).FirstOrDefault());
        }
        private void editAllele(SysMessageInfo value)
        {
            Allele allele = (Allele)value.obj;
            foreach (var item in _Profiles.SelectMany(n => n.Locuses).SelectMany(n => n.Allelies).Where(n => n.Id == allele.Id))
            {
                item.Name = allele.Name;
                item.Freq = allele.Freq;
            }
        }
        private void orderLocus(SysMessageInfo value)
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
