using LiteGL.CommonSet;
using LiteGL.Compute;
using LiteGL.Data;
using LiteGL.Frames;
using LiteGL.Handlers;
using LiteGL.mdi;
using LiteGL.Model;
using LiteGL.Reports;
using LiteGL.Search;
using LIteGL.Core.MVVM;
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
using core = LIteGL.Core;
using LIteGL.Core.Ordinary;
using ctrl = System.Windows.Controls;
using System.IO;
using System.Security.Cryptography;
using MdiLayout = LiteGL.mdi.MdiLayout;
using LIteGL.Core.Observer;

namespace LiteGL.ViewModels
{
    public class MainVM : BaseVM
    {
        private readonly MdiContainer _MdiContainer;

        public MainVM(MdiContainer mdiContainer)
        {
            _MdiContainer = mdiContainer;
            ProfileView = CollectionViewSource.GetDefaultView(_Profiles);
            ProfileView.SortDescriptions.Add(new SortDescription("TypeId", ListSortDirection.Ascending));
            ProfileView.SortDescriptions.Add(new SortDescription("Name", ListSortDirection.Ascending));
            ProfileView.Filter += (obj) => { Profile profile = obj as Profile; return Common.Routing.GetProfileTypeVisible(profile.TypeId); };

            ProjectProfileView = CollectionViewSource.GetDefaultView(Project.Profiles.ProfileOrder());
            ProjectProfileView.CurrentChanged += (object sender, EventArgs e) => { IsSelectedProfile = ProjectProfileView.CurrentItem != null; };

            SysMessage.Get.Subscribe(this);

        }

        #region Properties

#if TRIAL
        /// <summary>
        /// Заголовок основной формы, включает в себя название загруженного проекта
        /// </summary>
        private string _Caption = $"Trial version";
#else
        private string _Caption = null;
#endif

        // Профили контролей и экпертов
        private readonly List<Profile> _Profiles = Fb.Profile.Load();
        private Profile _CurrentExpertControl => (Profile)ProfileView.CurrentItem;
        public ICollectionView ProfileView { get; }

        // Профили проекта
        private static Project Project { get; } = Project.Get;

        private ComparerProfile _CurrentProjectProfile => (ComparerProfile)ProjectProfileView.CurrentItem;
        public ICollectionView ProjectProfileView { get; }

        /// <summary>
        /// Определяет видимость кнопки Удалить
        /// </summary>
        private bool _IsSelectedProfile = false;
        public bool IsSelectedProfile { get => _IsSelectedProfile; set { _IsSelectedProfile = value; OnPropertyChanged("IsSelectedProfile"); } }

        /// <summary>
        /// Определяет видимость локусов
        /// </summary>
        private Visibility _LocusVisible = Visibility.Collapsed;
        public Visibility LocusVisible { get => _LocusVisible; set { _LocusVisible = value; OnPropertyChanged("LocusVisible"); } }

        /// <summary>
        /// True - если нет загруженных профилей
        /// </summary>
        public bool ProjectNotEmpty => ProjectProfileView.Cast<Profile>().Concat(ProfileView.Cast<Profile>()).Count() > 0;

        /// <summary>
        /// Список загруженных проектов
        /// </summary>
        public IEnumerable<Profile> LoadedProjects => ProjectProfileView.Cast<Profile>().Concat(ProfileView.Cast<Profile>());

        /// <summary>
        /// Список загруженных методов вычисления родства
        /// </summary>
        public ObservableCollection<IComputeMethod> RelativePlugs { get; set; } = new ObservableCollection<IComputeMethod>();

        /// <summary>
        /// Список загруженных методов вычисления смесей
        /// </summary>
        public ObservableCollection<IComputeMethod> BlendPluggs { get; set; } = new ObservableCollection<IComputeMethod>();
        public int IsReseacheable => RelativePlugs.Count + BlendPluggs.Count;

        #endregion

        #region Command

        /// <summary>
        /// Unload profiles to excel cards
        /// </summary>
        private ActionCommand<object> _ExportToExcelCommand;
        public ActionCommand<object> ExportToExcelCommand => _ExportToExcelCommand ?? (_ExportToExcelCommand = new ActionCommand<object>(this,
            obj =>
            {
                CreateDialog(new ProfileFromFile3VM(Project.Profiles.Cast<Profile>().ProfileOrder())
                {
                    Caption = PluggersRes.main_menu_actions_export_cards,

                    OnOk = (sender) =>
                    {
                        Mouse.OverrideCursor = Cursors.Wait;
                        try
                        {
                            if (sender is ProfileFromFile3VM pvm)
                            {
                                Dialog = new OpenFolderDialogVM
                                {
                                    ShowNewFolderButton = true,
                                    RootFolder = Environment.SpecialFolder.Desktop,
                                    Description = Common.Res.MainWindow_UnloadCardExcel,
                                };

                                if (Dialog is OpenFolderDialogVM dlg && dlg.Result == true)
                                {
                                    MarkerReport.ToGeneMarkerExcel(dlg.SelectedPath,
                                        pvm.ProfilesIKL.Where(n => n.IsChecked).Cast<Profile>(),
                                        pvm.ProfilesDNA.Where(n => n.IsChecked).Cast<Profile>(),
                                        pvm.ProfilesIK2.Where(n => n.IsChecked).Cast<Profile>(),
                                        pvm.LoadedCards.Where(n => n.IsChecked));
                                    CloseDialog();

                                    core.Common.UserMessage.Send(string.Format(PluggersRes.message_export_card_down, dlg.SelectedPath), MessageBoxImage.Information);
                                }
                                else
                                    CloseDialog();
                            }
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
            }, obj => ProjectNotEmpty));

        /// <summary>
        /// Открывается форма сохранения профилей в виде карт в формате Gene Maker
        /// </summary>
        private ActionCommand<object> _ExportToFileCommand;
        public ActionCommand<object> ExportToFileCommand => _ExportToFileCommand ?? (_ExportToFileCommand = new ActionCommand<object>(this,
            obj =>
            {
                CreateDialog(new ProfileFromFileVM(Project.Profiles.Cast<Profile>())
                {
                    Caption = PluggersRes.main_menu_actions_export_profile,

                    OnOk = (sender) =>
                    {
                        Mouse.OverrideCursor = Cursors.Wait;
                        try
                        {
                            if (sender is ProfileFromFileVM pvm)
                            {
                                Dialog = new SaveFileDialogVM
                                {
                                    Title = Common.Res.OpenGenotypeFile_Title,
                                    Filter = "Profiles files (*.txt)|*.exp|All files (*.*)|*.*",
                                    Multiselect = false,
                                    FileName = $"exp_{DateTime.Now:ddMMyyyy}.txt"
                                };

                                if (Dialog is SaveFileDialogVM dlg && dlg.Result == true)
                                {
                                    MarkerReport.ToGeneMarkerFile(pvm.Profiles.Where(n => n.IsChecked).Cast<Profile>().ToList(), dlg.FileName);
                                    CloseDialog();

                                    core.Common.UserMessage.Send(string.Format(PluggersRes.message_export_profile_down, dlg.FileName), MessageBoxImage.Information);

                                }
                                else
                                    CloseDialog();
                            }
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
            }, obj => ProjectNotEmpty));

        /// <summary>
        /// Открывается форма исследования смеси
        /// </summary>
        private ActionCommand<object> _OpenBlendCommand;
        public ActionCommand<object> OpenBlendCommand =>
            _OpenBlendCommand ?? (_OpenBlendCommand = new ActionCommand<object>(this,
            obj =>
            {
                IHelMenu v = Pluggers.HelMenus.FirstOrDefault(n => n.GetType().Name == "BlendMenu");
                if (v == null)
                {
                    core.Common.UserMessage.Send(PluggersRes.error_plugg_mixed_not_found, MessageBoxImage.Information);
                    return;
                }

                v.Command.Execute(null);
            }, obj => ProjectNotEmpty));

        /// <summary>
        /// Открывается форма исследования родства
        /// </summary>
        private ActionCommand<object> _OpenCognationVMCommand;
        public ActionCommand<object> OpenCognationVMCommand => _OpenCognationVMCommand ?? (_OpenCognationVMCommand = new ActionCommand<object>(this,
            obj =>
            {
                IHelMenu v = Pluggers.HelMenus.FirstOrDefault(n => n.GetType().Name == "RelativeMenu");
                if (v == null)
                {
                    core.Common.UserMessage.Send(PluggersRes.error_plugg_relative_not_found, MessageBoxImage.Information);
                    return;
                }

                v.Command.Execute(null);

            }, obj => ProjectNotEmpty));

        private AllwaysExecCommand<object> _OpenLocusViewCommand;
        public AllwaysExecCommand<object> OpenLocusViewCommand => _OpenLocusViewCommand ?? (_OpenLocusViewCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                IHelMenu v = Pluggers.HelMenus.FirstOrDefault(n => n.GetType().Name == "LocusMenu");
                if (v == null)
                {
                    core.Common.UserMessage.Send(PluggersRes.error_plugg_locus_not_found, MessageBoxImage.Information);
                    return;
                }

                v.Command.Execute(null);
            }));

        /// <summary>
        /// Открывается форма таблицы генотипов
        /// </summary>
        private ActionCommand<object> _OpenGeneTableCommand;
        public ActionCommand<object> OpenGeneTableCommand => _OpenGeneTableCommand ?? (_OpenGeneTableCommand = new ActionCommand<object>(this,
            obj =>
            {
                CreateDialog(new GeneTableVM(ProjectProfileView.Cast<Profile>().Concat(ProfileView.Cast<Profile>()))
                {
                    Caption = Common.Res.GeneTable_Title,

                    OnOk = OnCancel = (sender) =>
                    {
                        CloseDialog();
                    }
                });
            },
            obj => ProjectNotEmpty));

        /// <summary>
        /// Открывается форма сравнения
        /// </summary>
        private ActionCommand<object> _OpenCompareCommand;
        public ActionCommand<object> OpenCompareCommand => _OpenCompareCommand ?? (_OpenCompareCommand = new ActionCommand<object>(this,
            obj =>
            {
                CreateDialog(new CompareVM()
                {
                    Caption = Common.Res.MainWindow_Compare,
                    Profiles = new ObservableCollection<Profile>(ProjectProfileView.Cast<Profile>().Concat(ProfileView.Cast<Profile>())),
                    OnCancel = (o) => CloseDialog()
                });
            },
            obj => ProjectNotEmpty));

        /// <summary>
        /// Команда открывает форму настроек программы
        /// </summary>
        private AllwaysExecCommand<object> _ShowSettingsWindowCommand;
        public AllwaysExecCommand<object> ShowSettingsWindowCommand => _ShowSettingsWindowCommand ?? (_ShowSettingsWindowCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                IHelMenu v = Pluggers.HelMenus.FirstOrDefault(n => n.GetType().Name == "SettingsMenu");
                if (v == null)
                {
                    core.Common.UserMessage.Send(PluggersRes.error_plugg_settings_not_found, MessageBoxImage.Information);
                    return;
                }

                v.Command.Execute(null);
            }));

        /// <summary>
        /// Открывается форма редактирования экспертов
        /// </summary>
        private AllwaysExecCommand<System.Collections.IList> _ShowExpertWindowCommand;
        public AllwaysExecCommand<System.Collections.IList> ShowExpertWindowCommand => _ShowExpertWindowCommand ?? (_ShowExpertWindowCommand = new AllwaysExecCommand<System.Collections.IList>(
            list =>
            {
                CreateDialog(new ProfileVM(list));
                //ProfileVM pvm = new ProfileVM();

                //if (list != null && list.Count > 0)
                //{
                //    List<Profile> profiles = list.Cast<Profile>().Select(n=>new Profile(n)).ToList();
                //    //profiles.ForEach(n => { n.TypeId = 0; n.Name += PluggersRes.profile_not_saved_profile; });
                //    foreach (Profile item in profiles)
                //        pvm.Profiles.Add(item);

                //    pvm.ViewProfiles.Refresh();
                //    pvm.ViewProfiles.MoveCurrentTo(profiles.Last());
                //}

                //CreateDialog(pvm);

            }));

        /// <summary>
        /// Закрывается основное окно приложения
        /// </summary>
        private AllwaysExecCommand<object> _CloseMainWindowCommand;
        public AllwaysExecCommand<object> CloseMainWindowCommand =>
            _CloseMainWindowCommand ?? (_CloseMainWindowCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                App.Current.MainWindow.Close();
            }));

        /// <summary>
        /// Показывается окно "О программе"
        /// </summary>  
        private AllwaysExecCommand<object> _OpenAboutBoxCommand;
        public AllwaysExecCommand<object> OpenAboutBoxCommand =>
            _OpenAboutBoxCommand ?? (_OpenAboutBoxCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                CreateDialog(new AboutVM() { OnCancel = (o) => CloseDialog() });
            }));

        /// <summary>
        /// Открывается окно mdi с локусами выбранного профиля эксперта/контроля
        /// </summary>
        private AllwaysExecCommand<object> _OpenProfileForm;
        public AllwaysExecCommand<object> OpenProfileForm => _OpenProfileForm ?? (_OpenProfileForm = new AllwaysExecCommand<object>(
            obj =>
            {
                Profile profile = _CurrentExpertControl;
                if (profile == null)
                    return;

                _MdiContainer.Children.Add(new MdiChild()
                {
                    Title = Common.Routing.TitleMdiForm(profile),
                    Content = new FrameProfile(profile),
                    Profile = profile
                });
            }));

        /// <summary>
        /// Открывается окно mdi с локусами выбранного профиля
        /// </summary>
        private ActionCommand<object> _OpenProjectProfileForm;
        public ActionCommand<object> OpenProjectProfileForm => _OpenProjectProfileForm ?? (_OpenProjectProfileForm = new ActionCommand<object>(this,
            obj =>
            {
                Profile profile = _CurrentProjectProfile;
                if (profile == null)
                    return;

                string profileName = Common.Routing.TitleMdiForm(profile);
                _MdiContainer.Children.Add(new MdiChild()
                {
                    Title = profileName,
                    Content = new FrameProfile(profile),
                    Profile = profile
                });

            },
            obj => _CurrentProjectProfile != null));

        /// <summary>
        /// Команда загрузки проекта из файла
        /// </summary>
        private AllwaysExecCommand<object> loadProjectCommand;
        public AllwaysExecCommand<object> LoadProjectCommand => loadProjectCommand ?? (loadProjectCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                Dialog = new OpenFileDialogVM
                {
                    Title = Common.Res.OpenGenotypeFile_Title,
                    Filter = "Project files (*.mgc)|*.mgc|All files (*.*)|*.*",
                    Multiselect = false,
                    DialogType = DialogType.Modal,
                };
                if (Dialog is OpenFileDialogVM ofd && ofd.Result == true)
                {
                    NewProjectCommand.Execute(null);
                    Project.LoadFromFile(ofd.FileName);
                    Caption = $"{ofd.FileName}";

                    ProjectProfileView.Refresh();
                }
            }, this));

        /// <summary>
        /// Команда сохранения проекта
        /// </summary>
        private ActionCommand<object> saveProjectCommand;
        public ActionCommand<object> SaveProjectCommand => saveProjectCommand ?? (saveProjectCommand = new ActionCommand<object>(this,
            obj =>
            {
                saveProjectCommand.Tag = true;

                Dialog = new SaveFileDialogVM
                {
                    Title = Common.Res.OpenGenotypeFile_Title,
                    Filter = "Project files (*.mgc)|*.mgc|All files (*.*)|*.*",
                    Multiselect = false
                };

                if (Dialog is SaveFileDialogVM sfd && sfd.Result == true)
                {
                    Project.SaveToFile(sfd.FileName);
                    saveProjectCommand.Tag = false;
                    Caption = $"{sfd.FileName}";
                    core.Common.UserMessage.Send(String.Format(PluggersRes.project_is_saved, sfd.FileName), MessageBoxImage.Information);
                }

            },
            obj => Project.Count > 0 && Project.IsChanged));

        private ActionCommand<object> _ArrangeCascadeCommand;
        public ActionCommand<object> ArrangeCascadeCommand => _ArrangeCascadeCommand ?? (_ArrangeCascadeCommand = new ActionCommand<object>(this,
           obj =>
           {
               _MdiContainer.MdiLayout = MdiLayout.Cascade;
           },
           obj => _MdiContainer.Children.Count > 0));

        private ActionCommand<object> _ArrangeHCommand;
        public ActionCommand<object> ArrangeHCommand => _ArrangeHCommand ?? (_ArrangeHCommand = new ActionCommand<object>(this,
           obj =>
           {
               _MdiContainer.MdiLayout = MdiLayout.TileHorizontal;
           },
           obj => _MdiContainer.Children.Count > 0));

        private ActionCommand<object> _ArrangeVCommand;
        public ActionCommand<object> ArrangeVCommand => _ArrangeVCommand ?? (_ArrangeVCommand = new ActionCommand<object>(this,
           obj =>
           {
               _MdiContainer.MdiLayout = MdiLayout.TileVertical;
           },
           obj => _MdiContainer.Children.Count > 0));

        #region Add, edit, delete profile from file

        /// <summary>
        /// Добавление нового профиля
        /// </summary>
        private AllwaysExecCommand<object> _AddProfileCommand;
        public AllwaysExecCommand<object> AddProfileCommand => _AddProfileCommand ?? (_AddProfileCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                CreateDialog(new ProfileDialogVM(null, PROFILE_TYPE_WINDOW.handle)
                {
                    Caption = Common.Res.ProfileWindow_AddProfile,
                    IsEnabled = false,
                    TypeVisibility = Visibility.Hidden,
                    WithHandleAddAllele = true,

                    OnOk = (sender) =>
                    {
                        Mouse.OverrideCursor = Cursors.Wait;
                        try
                        {
                            if (sender is ProfileDialogVM profileDialog)
                            {
                                ComparerProfile profile = new ComparerProfile()
                                {
                                    Name = profileDialog.Name,
                                    Locuses = profileDialog.Profile.Locuses,
                                    TypeId = ProfileType.ID_PROFILE,
                                };

                                Project.Add(profile);
                                ProjectProfileView.Refresh();
                                ProjectProfileView.MoveCurrentTo(profile);

                                if (ComparerProfile.Match(ProjectProfileView.Cast<ComparerProfile>(), ProfileView.Cast<Profile>()))
                                    ComparerProfile.ShowMatchedProfile(Project.Profiles);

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
            }, this));

        /// <summary>
        /// Редкатирование существующего профиля
        /// </summary>
        private ActionCommand<object> _EditProfileCommand;
        public ActionCommand<object> EditProfileCommand => _EditProfileCommand ?? (_EditProfileCommand = new ActionCommand<object>(this,
            obj =>
            {
                CreateDialog(new ProfileDialogVM(_CurrentProjectProfile, PROFILE_TYPE_WINDOW.fromFile)
                {
                    Caption = Common.Res.ProfileWindow_EditProfile,
                    IsEnabled = false,
                    TypeVisibility = Visibility.Hidden,

                    OnOk = (sender) =>
                    {
                        Mouse.OverrideCursor = Cursors.Wait;
                        try
                        {
                            ProfileDialogVM pd = sender as ProfileDialogVM;

                            _CurrentProjectProfile.Name = pd.Name;
                            _CurrentProjectProfile.Locuses = pd.Profile.Locuses;

                            ProfileHandler.Item.EditProfileFromFile(_CurrentProjectProfile);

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
            }, obj => _CurrentProjectProfile != null));

        /// <summary>
        /// Удаление существующего профиля
        /// </summary>
        private AllwaysExecCommand<System.Collections.IList> _DeleteProfileCommand;
        public AllwaysExecCommand<System.Collections.IList> DeleteProfileCommand => _DeleteProfileCommand ?? (_DeleteProfileCommand = new AllwaysExecCommand<System.Collections.IList>(
            obj =>
            {
                List<ComparerProfile> profile = obj.Cast<ComparerProfile>().ToList();

                int curPos = ProjectProfileView.CurrentPosition;

                if (Routine.Confirm(
                    profile.Count > 1 ?
                        String.Format(Common.Res.MessageDeleteProfiles, profile.Select(n => n.Name).Aggregate((n, next) => $"{n}, {next}"))
                        : String.Format(Common.Res.MessageDeleteProfile, profile[0].Name),
                        Common.Settings.EnableConfirmProfileDelete) == ConfirmResult.No)
                    return;
                else
                    innerProfileDelete(profile);

                Common.Routing.SetListPosition(curPos, ProjectProfileView);
            }, this));
        private void innerProfileDelete(IList<ComparerProfile> profiles)
        {
            if (profiles.Count > 0)
            {
                ProfileHandler.Item.Delete(profiles.Cast<Profile>().ToList());
                foreach (var item in profiles)
                    Project.Remove(item);
                ProjectProfileView.Refresh();
            }
        }

        /// <summary>
        /// Профили загружаются из файла
        /// </summary>
        private AllwaysExecCommand<object> loadProfileCommand;
        public AllwaysExecCommand<object> LoadProfileCommand => loadProfileCommand ?? (loadProfileCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                Dialog = new OpenFileDialogVM
                {
                    Title = Common.Res.OpenGenotypeFile_Title,
                    Filter = $"{string.Format(PluggersRes.win_open_files_filter, "(*.txt; *.csv; *.mgc) | *.txt;*csv;*mgc")}{PluggersRes.win_open_files_filter_all}",
                    Multiselect = false
                };

                if (Dialog is OpenFileDialogVM ofd && ofd.Result == true)
                {
                    CreateDialog(new ProfileFromFileVM(ofd.FileName)
                    {
                        Caption = Common.Res.ProfileFromFileWindow_Title,

                        OnOk = (sender) =>
                        {
                            Mouse.OverrideCursor = Cursors.Wait;
                            try
                            {
                                ProfileFromFileVM pvm = sender as ProfileFromFileVM;

                                IEnumerable<ComparerProfile> collection = pvm.Profiles.Where(n => n.IsChecked).Select(n => new ComparerProfile
                                {
                                    Id = n.Id,
                                    Name = n.Name,
                                    Locuses = n.Locuses,
                                    TypeId = n.TypeId
                                });

                                Project.AddRange(collection);
                                ProjectProfileView.Refresh();

                                if (ComparerProfile.Match(ProjectProfileView.Cast<ComparerProfile>(), ProfileView.Cast<Profile>()))
                                    ComparerProfile.ShowMatchedProfile(Project.Profiles);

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

            }, this));

        /// <summary>
        /// Команда создания нового проекта
        /// </summary>
        private AllwaysExecCommand<object> newProjectCommand;
        public AllwaysExecCommand<object> NewProjectCommand => newProjectCommand ?? (newProjectCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                // Проверяем сохранность изменений проекта
                if (Routine.Confirm(Common.Res.MainWindow_SaveProjectDialog, Project.IsChanged) == ConfirmResult.Yes)
                    SaveProjectCommand.Execute(null);

                // Очищаем список проектов
                Project.Clear();

                // Закрываем открытые формы
                _MdiContainer.Children.Clear();

                // Заглавие с новым проектом
                Caption = null;

                // Сбрасываем флаг наличия изменений в проекте
                Project.SetChange(false);

                ProjectProfileView.Refresh();



            }, this));

        /// <summary>
        /// Команда открытия формы сравнения для совпавших профилей
        /// </summary>
        private AllwaysExecCommand<ComparerProfile> _OpenEqualProfileCommand;
        public AllwaysExecCommand<ComparerProfile> OpenEqualProfileCommand =>
            _OpenEqualProfileCommand ?? (_OpenEqualProfileCommand = new AllwaysExecCommand<ComparerProfile>(
            cp =>
            {
                List<Profile> list = new List<Profile>(cp.EqualPrifiles);
                list.Insert(0, cp as Profile);
                CompareVM compareVM = new CompareVM()
                {
                    Caption = Common.Res.MainWindow_Compare,
                    Profiles = new ObservableCollection<Profile>(list)
                };
                compareVM.SelectProfile(list);
                CreateDialog(compareVM);
            }));

        #endregion

        #endregion

        private AllwaysExecCommand<object> helpCommand;
        public AllwaysExecCommand<object> HelpCommand =>
            helpCommand ?? (helpCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                if (obj is string o && o == "about")
                    System.Windows.Forms.Help.ShowHelp(null, Common.Help.File, HelpNavigator.Topic, Common.Help.HelpAbout);
                else
                    System.Windows.Forms.Help.ShowHelp(null, Common.Help.File, HelpNavigator.Topic, Common.Help.Main);
            }));
        public bool CancelCloseProject()
        {
            if (Routine.Confirm(Common.Res.MainWindow_SaveProjectDialog, Project.IsChanged) == ConfirmResult.Yes)
                SaveProjectCommand.Execute(null);
            return false;
        }

        #region Observer

        public override void OnNext(SysMessageInfo value)
        {
            switch (value.MessageType)
            {
                case MessageType.AddSynonym:
                case MessageType.EditSynonym:
                    addEditSynonym(value);
                    break;
                case MessageType.AddProfile:
                    addProfile(value);
                    break;
                case MessageType.ImportExpertFromFile:
                    importExperts(value);
                    break;
                case MessageType.DeleteProfile:
                    deleteProfile(value);
                    break;
                case MessageType.EditProfile:
                    editProfile(value);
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
                case MessageType.EditProfileFromFile:
                    editProfileFromFile(value);
                    break;
                case MessageType.ChangeVisibleProfilies:
                    changeVisibleProfilies();
                    break;
                case MessageType.ActivateModerator:
                    changeVisibleLocus(value);
                    break;
                case MessageType.LoadedDataFromOtherDb:
                    clearMainForm();
                    break;
                default:
                    break;
            }
        }

        private void addEditSynonym(SysMessageInfo value)
        {
            Synonym eSyn = (Synonym)value.obj;
            foreach (var item in Project.Profiles.SelectMany(n => n.Locuses).Where(n => n.Id == 0))
            {
                if (item.Name == eSyn.Name)
                {
                    Locus locus = Fb.Locus.Load(eSyn.LocusId).FirstOrDefault();
                    if (locus != null)
                    {
                        item.Allelies = new ObservableCollection<Allele>(locus.Allelies.Intersect(item.Allelies, new AlleleNameComparer()));
                        item.AllowCalc = locus.AllowCalc;
                        item.Id = locus.Id;
                        item.MinFreq = locus.MinFreq;
                        item.Name = locus.Name;
                        item.Ord = locus.Ord;
                    }
                }
            }
        }
        private void clearMainForm()
        {
            _MdiContainer.Children.Clear();
            _Profiles.Clear();
            foreach (var item in Fb.Profile.Load())
                _Profiles.Add(item);
            ProfileView.Refresh();
        }
        private void changeVisibleLocus(SysMessageInfo value)
        {
            if (value.obj is bool v)
                LocusVisible = v ? Visibility.Visible : Visibility.Collapsed;
        }
        private void addProfile(SysMessageInfo value)
        {
            Profile profile = new Profile((Profile)value.obj);
            _Profiles.Add(profile);

            if (Common.Routing.GetProfileTypeVisible(profile.TypeId))
            {
                ProfileView.Refresh();
                ProfileView.MoveCurrentTo(profile);
            }
        }
        private void importExperts(SysMessageInfo value)
        {
            if (value.obj is IEnumerable<Profile> iep)
            {
                List<Profile> lp = new List<Profile>(iep);
                foreach (var item in lp)
                    _Profiles.Add(item);

                ProfileView.Refresh();
            }
        }
        private void editProfile(SysMessageInfo value)
        {
            Profile eProfile = new Profile((Profile)value.obj);
            Profile p = _Profiles.Where(n => n.Id == eProfile.Id).FirstOrDefault();

            p.Name = eProfile.Name;
            p.TypeId = eProfile.TypeId;
            p.Locuses.Clear();
            foreach (var item in eProfile.Locuses)
                p.Locuses.Add(item);

            ProfileView.Refresh();
            if (Common.Routing.GetProfileTypeVisible(eProfile.TypeId))
            {
                ProfileView.MoveCurrentTo(p);
            }

        }
        /// <summary>
        /// Метод удаляет профиль сохраненный в базе данных. Профиль загруженный из файла удаляется в
        /// вызывающем методе
        /// </summary>
        /// <param name="value"></param>
        private void deleteProfile(SysMessageInfo value)
        {
            if (value.obj.GetType() == typeof(ComparerProfile))
                return;

            Profile profile = _Profiles.Where(n => n.Id == ((Profile)value.obj).Id).FirstOrDefault();
            if (profile == null)
                return;

            int idx = _Profiles.IndexOf(profile);
            _Profiles.Remove(profile);

            if (Common.Routing.GetProfileTypeVisible(profile.TypeId))
            {
                ProfileView.Refresh();
                if (idx > 1)
                    ProfileView.MoveCurrentToPosition(idx - 1);
            }

        }
        private void editLocus(SysMessageInfo value)
        {
            Locus locus = (Locus)value.obj;

            foreach (var item in _Profiles.SelectMany(n => n.Locuses).Where(n => n.Id == locus.Id))
            {
                item.Name = locus.Name;
                item.AllowCalc = locus.AllowCalc;
                item.MinFreq = locus.MinFreq;
                item.Ord = locus.Ord;
                foreach (var i1 in item.Allelies.Where(n => n.Unknown == true))
                    i1.Freq = locus.MinFreq;
            }

            foreach (var item in Project.Profiles.SelectMany(n => n.Locuses).Where(n => n.Id == locus.Id))
            {
                item.Name = locus.Name;
                item.AllowCalc = locus.AllowCalc;
                item.MinFreq = locus.MinFreq;
                item.Ord = locus.Ord;
                foreach (var i1 in item.Allelies.Where(n => n.Unknown == true))
                    i1.Freq = locus.MinFreq;
            }

        }
        private void deleteLocus(SysMessageInfo value)
        {
            Locus dLocus = (Locus)value.obj;
            foreach (var item in _Profiles)
            {
                Locus locus = item.Locuses.Where(n => n.Id == dLocus.Id).FirstOrDefault();
                if (locus != null)
                    item.Locuses.Remove(locus);
            }

            foreach (var item in Project.Profiles)
            {
                Locus locus = item.Locuses.Where(n => n.Id == dLocus.Id).FirstOrDefault();
                if (locus != null)
                    item.Locuses.Remove(locus);
            }

        }
        private void deleteAllele(SysMessageInfo value)
        {
            Allele dAllele = (Allele)value.obj;
            foreach (var item in _Profiles.SelectMany(n => n.Locuses).Where(n => n.Id == dAllele.LocusId))
            {
                Allele allele = item.Allelies.Where(n => n.Id == dAllele.Id).FirstOrDefault();
                if (allele != null)
                    item.Allelies.Remove(allele);
            }

            foreach (var item in Project.Profiles.SelectMany(n => n.Locuses).Where(n => n.Id == dAllele.LocusId))
            {
                Allele allele = item.Allelies.Where(n => n.Id == dAllele.Id).FirstOrDefault();
                if (allele != null)
                    item.Allelies.Remove(allele);
            }

        }
        private void editAllele(SysMessageInfo value)
        {
            Allele eAllele = (Allele)value.obj;
            foreach (var item in _Profiles.SelectMany(n => n.Locuses).SelectMany(n => n.Allelies).Where(n => n.Id == eAllele.Id))
            {
                item.Name = eAllele.Name;
                item.Freq = eAllele.Freq;
            }

            foreach (var item in Project.Profiles.SelectMany(n => n.Locuses).SelectMany(n => n.Allelies).Where(n => n.Id == eAllele.Id))
            {
                item.Name = eAllele.Name;
                item.Freq = eAllele.Freq;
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

            foreach (var item in Project.Profiles)
            {
                Locus locus = item.Locuses.Where(n => n.Id == l.Id).FirstOrDefault();
                Locus locus1 = item.Locuses.Where(n => n.Id == l1.Id).FirstOrDefault();

                if (locus != null)
                    locus.Ord = l_ord;
                if (locus1 != null)
                    locus1.Ord = l1_ord;
            }

        }
        private void editProfileFromFile(SysMessageInfo value)
        {
            if (ComparerProfile.Match(ProjectProfileView.Cast<ComparerProfile>(), ProfileView.Cast<Profile>()))
                ComparerProfile.ShowMatchedProfile(Project.Profiles);

        }
        private void changeVisibleProfilies()
        {
            var v = Common.Routing.GetListVisibleProfile();
            int cnt = _MdiContainer.Children.Count;
            for (int i = cnt - 1; i >= 0; i--)
            {
                var item = _MdiContainer.Children[i];
                if (!v.Contains(item.Profile.TypeId))
                    item.Close();
            }
            ProfileView.Refresh();
        }

        #endregion

    }
}
