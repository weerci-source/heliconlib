using LIteGL.Core.MVVM;
using LiteGL.CommonSet;
using LiteGL.Data;
using LiteGL.Handlers;
using LiteGL.Model;
using MegaC.Reports;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using LIteGL.Core.Ordinary;
using LIteGL.Core.Observer;

namespace LiteGL.ViewModels
{
    public class SettingsVM : BaseVM, IDataErrorInfo
    {
        public SettingsVM()
        {
            Common.Settings.IsEnabledAdminButton = false;
            LangView = Fb.Dictionary.LoadLang();
            CurrentLang = LangView.Where(n => n.Id == Common.Settings.Lang).FirstOrDefault();

#if NACCESS
            AdminVisible = Visibility.Visible;
            ModeratorVisible = Visibility.Visible;
#endif
#if TRIAL
            ModeratorVisible = Visibility.Visible;
#endif
        }

        private int _CurrIndex = 0;
        public int CurrIndex { get => _CurrIndex; set { _CurrIndex = value; OnPropertyChanged("CurrIndex"); } }

        #region Properties

        /// <summary>
        /// Заголовок формы
        /// </summary>
        public string Title => Common.Res.SettingsWindow_Title;

        /// <summary>
        /// Определяет видимость функционала администратора
        /// </summary>
        private Visibility _AdminVisible = Visibility.Collapsed;
        public Visibility AdminVisible { get => _AdminVisible; set { _AdminVisible = value; OnPropertyChanged("AdminVisible"); } }

        /// <summary>
        /// Определяет видимость функционала модератора
        /// </summary>
        private Visibility _ModeratorVisible = Visibility.Collapsed;
        public Visibility ModeratorVisible { get => _ModeratorVisible; set { _ModeratorVisible = value; OnPropertyChanged("ModeratorVisible"); } }

        #endregion

        #region Confirms command settings

        /// <summary>
        /// Установка отображения окна подтверждения удаления локуса
        /// </summary>
        private AllwaysExecCommand<bool> comfirmDeleteLocusAllCommand;
        public AllwaysExecCommand<bool> ComfirmDeleteLocusAllCommand =>
            comfirmDeleteLocusAllCommand ?? (comfirmDeleteLocusAllCommand = new AllwaysExecCommand<bool>(
            isChecked =>
            {
                Common.Settings.EnableConfirmLocusAllDelete = isChecked;
                Common.Settings.Save();

            }));

        /// <summary>
        /// Установка отображения окна подтверждения удаления аллели для всех пользователей
        /// </summary>
        private AllwaysExecCommand<bool> comfirmDeleteAlleleAllCommand;
        public AllwaysExecCommand<bool> ComfirmDeleteAlleleAllCommand =>
            comfirmDeleteAlleleAllCommand ?? (comfirmDeleteAlleleAllCommand = new AllwaysExecCommand<bool>(
            isChecked =>
            {
                Common.Settings.EnableConfirmAlleleAllDelete = isChecked;
                Common.Settings.Save();

            }));

        /// <summary>
        /// Установка отображения окна подтверждения удаления локуса для всех пользователей
        /// </summary>
        private AllwaysExecCommand<bool> comfirmDeleteLocusCommand;
        public AllwaysExecCommand<bool> ComfirmDeleteLocusCommand => comfirmDeleteLocusCommand ?? (comfirmDeleteLocusCommand = new AllwaysExecCommand<bool>(
            isChecked =>
            {
                Common.Settings.EnableConfirmLocusDelete = isChecked;
                Common.Settings.Save();

            }));

        /// <summary>
        /// Установка отображения окна подтверждения удаления аллели
        /// </summary>
        private AllwaysExecCommand<bool> comfirmDeleteAlleleCommand;
        public AllwaysExecCommand<bool> ComfirmDeleteAlleleCommand => comfirmDeleteAlleleCommand ?? (comfirmDeleteAlleleCommand = new AllwaysExecCommand<bool>(
            isChecked =>
            {
                Common.Settings.EnableConfirmAlleleDelete = isChecked;
                Common.Settings.Save();

            }));

        /// <summary>
        /// Установка отображения окна подтверждения удаления профиля
        /// </summary>
        private AllwaysExecCommand<bool> comfirmDeleteProfileCommand;
        public AllwaysExecCommand<bool> ComfirmDeleteProfileCommand => comfirmDeleteProfileCommand ?? (comfirmDeleteProfileCommand = new AllwaysExecCommand<bool>(
            isChecked =>
            {
                Common.Settings.EnableConfirmProfileDelete = isChecked;
                Common.Settings.Save();

            }));

        private AllwaysExecCommand<bool> comfirmDeleteSynonymCommand;
        /// <summary>
        /// Установка отображения окна подтверждения удаления синонима
        /// </summary>
        public AllwaysExecCommand<bool> ComfirmDeleteSynonymCommand => comfirmDeleteSynonymCommand ?? (comfirmDeleteSynonymCommand = new AllwaysExecCommand<bool>(
            isChecked =>
            {
                Common.Settings.EnableConfirmSynonymDelete = isChecked;
                Common.Settings.Save();

            }));

        #endregion

        #region Colors

        private bool IsChanged;

        /// <summary>
        /// Цвет для профиля загруженного из файла
        /// </summary>
        private SolidColorBrush pFromFile = new SolidColorBrush();
        public SolidColorBrush PFromFile { get => pFromFile; set { pFromFile = value; OnPropertyChanged("PFromFile"); } }

        /// <summary>
        /// Цвет для профиля созданного вручную
        /// </summary>
        private SolidColorBrush pCreated = new SolidColorBrush();
        public SolidColorBrush PCreated { get => pCreated; set { pCreated = value; OnPropertyChanged("PCreated"); } }

        /// <summary>
        /// Цвет для пофиля эксперта
        /// </summary>
        private SolidColorBrush pExpert = new SolidColorBrush();
        public SolidColorBrush PExpert { get => pExpert; set { pExpert = value; OnPropertyChanged("PExpert"); } }

        /// <summary>
        /// Цвет для контроля
        /// </summary>
        private SolidColorBrush pControl = new SolidColorBrush();
        public SolidColorBrush PControl { get => pControl; set { pControl = value; OnPropertyChanged("PControl"); } }

        /// <summary>
        /// Цвет для совпавших профилей
        /// </summary>
        private SolidColorBrush pEqualProfile = new SolidColorBrush();
        public SolidColorBrush PEqualProfile { get => pEqualProfile; set { pEqualProfile = value; OnPropertyChanged("PEqualProfile"); } }

        /// <summary>
        /// Цвет для совпавших аллелей
        /// </summary>
        private SolidColorBrush pEqualAllele = new SolidColorBrush();
        public SolidColorBrush PEqualAllele { get => pEqualAllele; set { pEqualAllele = value; OnPropertyChanged("PEqualAllele"); } }

        /// <summary>
        /// Цвет для совпавших не совпавших аллелей
        /// </summary>
        private SolidColorBrush pNotEqualAllele = new SolidColorBrush();
        public SolidColorBrush PNotEqualAllele { get => pNotEqualAllele; set { pNotEqualAllele = value; OnPropertyChanged("PNotEqualAllele"); } }

        /// <summary>
        /// Цвет для неправильных локусов и аллелей
        /// </summary>
        private SolidColorBrush pWrongLocusAllele = new SolidColorBrush();
        public SolidColorBrush PWrongLocusAllele { get => pWrongLocusAllele; set { pWrongLocusAllele = value; OnPropertyChanged("PWrongLocusAllele"); } }

        /// <summary>
        /// Цвет для не расчетных локусов
        /// </summary>
        private SolidColorBrush pNotCalcLocus = new SolidColorBrush();
        public SolidColorBrush PNotCalcLocus { get => pNotCalcLocus; set { pNotCalcLocus = value; OnPropertyChanged("PNotCalcLocus"); } }

        /// <summary>
        /// Вызывается окно выбора цвета для элемента
        /// </summary>
        private AllwaysExecCommand<string> loadColorBoxCommand;
        public AllwaysExecCommand<string> LoadColorBoxCommand => loadColorBoxCommand ?? (loadColorBoxCommand = new AllwaysExecCommand<string>(
            name =>
            {
                var dlg = new ColorBoxDialogVM
                {
                    Color = getSB(name)
                };

                if (dlg.Show(Dialog))
                {
                    getSB(name).Color = dlg.Color.Color;
                    IsChanged = true;
                }
            }));
        private SolidColorBrush getSB(string name)
        {
            switch (name)
            {
                case "btnCreated":
                    return pCreated;
                case "btnExpert":
                    return pExpert;
                case "btnControl":
                    return pControl;
                case "btnEqualProfile":
                    return pEqualProfile;
                case "btnEqualAllele":
                    return pEqualAllele;
                case "btnNotEqualAllele":
                    return pNotEqualAllele;
                case "btnWrongLocusAllele":
                    return pWrongLocusAllele;
                case "btnNotCalcLocus":
                    return pNotCalcLocus;
                default:
                    return pFromFile;
            }
        }

        /// <summary>
        /// Вызывается окно выбора цвета для элемента
        /// </summary>
        private ActionCommand<object> saveColorCommand;
        public ActionCommand<object> SaveColorCommand => saveColorCommand ?? (saveColorCommand = new ActionCommand<object>(this,
            obj =>
            {
                // Color
                Common.Settings.PFromFile = pFromFile;
                Common.Settings.PCreated = pCreated;
                Common.Settings.PControl = pControl;
                Common.Settings.PExpert = pExpert;
                Common.Settings.PEqualProfile = pEqualProfile;
                Common.Settings.PEqualAllele = pEqualAllele;
                Common.Settings.PNotEqualAllele = pNotEqualAllele;
                Common.Settings.PWrongLocusAllele = pWrongLocusAllele;
                Common.Settings.PNotCalcLocus = pNotCalcLocus;

                Common.Settings.Save();
                IsChanged = false;
            },
            obj => IsChanged));

        /// <summary>
        /// Восстанавливаются установки цветов из класса Common.Settings
        /// </summary>
        private ActionCommand<object> cancelColorCommand;
        public ActionCommand<object> CancelColorCommand => cancelColorCommand ?? (cancelColorCommand = new ActionCommand<object>(this,
            obj =>
            {
                // Color
                PFromFile.Color = Common.Settings.PFromFile.Color;
                PCreated.Color = Common.Settings.PCreated.Color;
                PControl.Color = Common.Settings.PControl.Color;
                PExpert.Color = Common.Settings.PExpert.Color;
                PEqualProfile.Color = Common.Settings.PEqualProfile.Color;
                PEqualAllele.Color = Common.Settings.PEqualAllele.Color;
                PNotEqualAllele.Color = Common.Settings.PNotEqualAllele.Color;
                PWrongLocusAllele.Color = Common.Settings.PWrongLocusAllele.Color;
                PNotCalcLocus.Color = Common.Settings.PNotCalcLocus.Color;

                IsChanged = false;
            }, obj => IsChanged
            ));

        /// <summary>
        /// Вызывается окно выбора цвета для элемента
        /// </summary>
        private AllwaysExecCommand<object> restoreColorCommand;
        public AllwaysExecCommand<object> RestoreColorCommand => restoreColorCommand ?? (restoreColorCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                if (Routine.Confirm(String.Format(Common.Res.MessageRestoreColor), true) == ConfirmResult.No)
                    return;
                else
                {
                    Common.Settings.RestoreColor();
                    Common.Settings.Save();
                    CancelColorCommand.Execute(null);
                    IsChanged = false;
                }
            }));

        #endregion

        #region View

        /// <summary>
        /// Установка отображения профиля типа Control на основной форме
        /// </summary>
        private AllwaysExecCommand<bool> _SetVisibleControlCommand;
        public AllwaysExecCommand<bool> SetVisibleControlCommand => _SetVisibleControlCommand ?? (_SetVisibleControlCommand = new AllwaysExecCommand<bool>(
            isChecked =>
            {
                Common.Settings.VisibleControl = isChecked;
                Common.Settings.Save();
                ProfileHandler.Item.ChangeVisibleProfilies();
            }));

        /// <summary>
        /// Установка отображения профиля типа Expert на основной форме
        /// </summary>
        private AllwaysExecCommand<bool> _SetVisibleExpertCommand;
        public AllwaysExecCommand<bool> SetVisibleExpertCommand => _SetVisibleExpertCommand ?? (_SetVisibleExpertCommand = new AllwaysExecCommand<bool>(
            isChecked =>
            {
                Common.Settings.VisibleExpert = isChecked;
                Common.Settings.Save();
                ProfileHandler.Item.ChangeVisibleProfilies();

            }));

        /// <summary>
        /// Установка отображения профиля типа Profile на основной форме
        /// </summary>
        private AllwaysExecCommand<bool> _SetVisibleProfileCommand;
        public AllwaysExecCommand<bool> SetVisibleProfileCommand => _SetVisibleProfileCommand ?? (_SetVisibleProfileCommand = new AllwaysExecCommand<bool>(
            isChecked =>
            {
                Common.Settings.VisibleProfile = isChecked;
                Common.Settings.Save();
                ProfileHandler.Item.ChangeVisibleProfilies();

            }));

        #endregion

        #region Interface

        /// <summary>
        /// Список языков поддерживаемый системой
        /// </summary>
        private List<Lang> _LangView;
        public List<Lang> LangView { get => _LangView; set { _LangView = value; OnPropertyChanged("LangView"); } }

        private Lang _CurrentLang;
        public Lang CurrentLang { get => _CurrentLang; set { _CurrentLang = value; OnPropertyChanged("CurrentLang"); } }

        private AllwaysExecCommand<bool> _SetPminCommand;
        public AllwaysExecCommand<bool> SetPminCommand => _SetPminCommand ?? (_SetPminCommand = new AllwaysExecCommand<bool>(
            isChecked =>
            {
                Common.Settings.Pmin = isChecked;
                Common.Settings.Save();
            }));

        private AllwaysExecCommand<Lang> _SetLang;
        public AllwaysExecCommand<Lang> SetLang => _SetLang ?? (_SetLang = new AllwaysExecCommand<Lang>(
            lg =>
            {
                CurrentLang = lg;
                Common.Settings.Lang = CurrentLang.Id;
                Common.Settings.Save();
                Common.Res.Load();
            }));

        /// <summary>
        /// Установка отображения меню
        /// </summary>
        private AllwaysExecCommand<bool> _SetShowMenuCommand;
        public AllwaysExecCommand<bool> SetShowMenuCommand => _SetShowMenuCommand ?? (_SetShowMenuCommand = new AllwaysExecCommand<bool>(
            isChecked =>
            {
                Common.Settings.VisibleMenu = isChecked;
                Common.Settings.Save();
            }));

        private AllwaysExecCommand<bool> _SetShowToolBarCommand;
        /// <summary>
        /// Установка отображения панели инструментов
        /// </summary>
        public AllwaysExecCommand<bool> SetShowToolBarCommand => _SetShowToolBarCommand ?? (_SetShowToolBarCommand = new AllwaysExecCommand<bool>(
            isChecked =>
            {
                Common.Settings.VisibleToolBar = isChecked;
                Common.Settings.Save();
            }));


        private AllwaysExecCommand<bool> _SetShowStatusBarCommand;
        /// <summary>
        /// Установка отображения строки состояния
        /// </summary>
        public AllwaysExecCommand<bool> SetShowStatusBarCommand => _SetShowStatusBarCommand ?? (_SetShowStatusBarCommand = new AllwaysExecCommand<bool>(
            isChecked =>
            {
                Common.Settings.VisibleStatusBar = isChecked;
                Common.Settings.Save();
            }));


        private AllwaysExecCommand<CheckBox> _SetVisibleButtonCommand;
        /// <summary>
        /// Отображение кнопок ToolBar
        /// </summary>
        public AllwaysExecCommand<CheckBox> SetVisibleButtonCommand => _SetVisibleButtonCommand ?? (_SetVisibleButtonCommand = new AllwaysExecCommand<CheckBox>(
            cb =>
            {
                switch (cb.Name)
                {
                    case "cbNewProject":
                        Common.Settings.VisibleNewProject = Common.Routing.BoolToCollapsed((bool)cb.IsChecked);
                        break;
                    case "cbLoadProject":
                        Common.Settings.VisibleLoadProject = Common.Routing.BoolToCollapsed((bool)cb.IsChecked);
                        break;
                    case "cbSaveProject":
                        Common.Settings.VisibleSaveProject = Common.Routing.BoolToCollapsed((bool)cb.IsChecked);
                        break;
                    case "cbOpenProfile":
                        Common.Settings.VisibleOpenProfile = Common.Routing.BoolToCollapsed((bool)cb.IsChecked);
                        break;
                    case "cbLoadProfile":
                        Common.Settings.VisibleLoadProfile = Common.Routing.BoolToCollapsed((bool)cb.IsChecked);
                        break;
                    case "cbAddProfile":
                        Common.Settings.VisibleAddProfile = Common.Routing.BoolToCollapsed((bool)cb.IsChecked);
                        break;
                    case "cbEditProfile":
                        Common.Settings.VisibleEditProfile = Common.Routing.BoolToCollapsed((bool)cb.IsChecked);
                        break;
                    case "cbDeleteProfile":
                        Common.Settings.VisibleDeleteProfile = Common.Routing.BoolToCollapsed((bool)cb.IsChecked);
                        break;
                    case "cbGenTable":
                        Common.Settings.VisibleGenTable = Common.Routing.BoolToCollapsed((bool)cb.IsChecked);
                        break;
                    case "cbCompare":
                        Common.Settings.VisibleCompare = Common.Routing.BoolToCollapsed((bool)cb.IsChecked);
                        break;
                    case "cbCognation":
                        Common.Settings.VisibleCognation = Common.Routing.BoolToCollapsed((bool)cb.IsChecked);
                        break;
                    case "cbBlend":
                        Common.Settings.VisibleBlend = Common.Routing.BoolToCollapsed((bool)cb.IsChecked);
                        break;
                    case "cbSettings":
                        Common.Settings.VisibleSettings = Common.Routing.BoolToCollapsed((bool)cb.IsChecked);
                        break;
                    case "cbLocus":
                        Common.Settings.VisibleLocus = Common.Routing.BoolToCollapsed((bool)cb.IsChecked);
                        break;
                    case "cbExpert":
                        Common.Settings.VisibleExpertButton = Common.Routing.BoolToCollapsed((bool)cb.IsChecked);
                        break;
                    case "cbHelp":
                        Common.Settings.VisibleHelp = Common.Routing.BoolToCollapsed((bool)cb.IsChecked);
                        break;
                    default:
                        break;
                }
                Common.Settings.Save();

            }));

        #endregion

        #region Import/Export

        private AllwaysExecCommand<object> _ImportExpert;
        public AllwaysExecCommand<object> ImportExpert => _ImportExpert ?? (_ImportExpert = new AllwaysExecCommand<object>(
            obj =>
            {
#if TRIAL
                new MessageBoxVM { Message = Common.Res.TrialWindow_DontSave1, Caption = Common.Res.MainWindow_Title, Image = MessageBoxImage.Warning }.Show(Dialogs);
#endif
            }));

        private AllwaysExecCommand<object> _ExportExpert;
        public AllwaysExecCommand<object> ExportExpert => _ExportExpert ?? (_ExportExpert = new AllwaysExecCommand<object>(
            obj =>
            {
#if TRIAL
                new MessageBoxVM { Message = Common.Res.TrialWindow_DontSave1, Caption = Common.Res.MainWindow_Title, Image = MessageBoxImage.Warning }.Show(Dialogs);
#endif
            }));

        private AllwaysExecCommand<object> _ImportLocusLibrary;
        public AllwaysExecCommand<object> ImportLocusLibrary => _ImportLocusLibrary ?? (_ImportLocusLibrary = new AllwaysExecCommand<object>(
            obj =>
            {
#if TRIAL
                new MessageBoxVM { Message = Common.Res.TrialWindow_DontSave1, Caption = Common.Res.MainWindow_Title, Image = MessageBoxImage.Warning }.Show(Dialogs);
#endif
            }));

        private AllwaysExecCommand<object> _ExportLocusLibrary;
        public AllwaysExecCommand<object> ExportLocusLibrary => _ExportLocusLibrary ?? (_ExportLocusLibrary = new AllwaysExecCommand<object>(
            obj =>
            {
#if TRIAL
                new MessageBoxVM { Message = Common.Res.TrialWindow_DontSave1, Caption = Common.Res.MainWindow_Title, Image = MessageBoxImage.Warning }.Show(Dialogs);
#endif
            }));

        #endregion

        #region Admin

        /// <summary>
        /// Новый пароль пользователя
        /// </summary>
        private string _NewAdminPswd;
        public string NewAdminPswd
        {
            get => _NewAdminPswd;
            set
            {
                _NewAdminPswd = value;
                if (!string.IsNullOrEmpty(value))
                    CheckAdminConfirm();
                OnPropertyChanged("NewAdminPswd");
            }
        }

        /// <summary>
        /// Подтверждение пароля
        /// </summary>
        private string _ConfirmAdminPswd;
        public string ConfirmAdminPswd
        {
            get => _ConfirmAdminPswd;
            set
            {
                _ConfirmAdminPswd = value;
                CheckAdminConfirm();
                OnPropertyChanged("ConfirmAdminPswd");
            }
        }

        /// <summary>
        /// Именяется пароль пользователя, время сокрытия от пользователя функционала администратора и длина пароля
        /// </summary>
        private AllwaysExecCommand<object> _SavePasswordAdminCommand;
        public AllwaysExecCommand<object> SavePasswordAdminCommand => _SavePasswordAdminCommand ?? (_SavePasswordAdminCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                ScPswd.SaveAdminPswd(NewAdminPswd);
                new MessageBoxVM(Common.Res.SettingsWindows_NewPswdMessage, Common.Res.SettingsWindows_NewPswd) { Image = System.Windows.MessageBoxImage.Warning }.Show(Dialog);
                NewAdminPswd = string.Empty;
                ConfirmAdminPswd = string.Empty;
            }));

        /// <summary>
        /// Сбрасывается пароль администратора и привязка к диску
        /// </summary>
        private AllwaysExecCommand<object> _ClearAdminCommand;
        public AllwaysExecCommand<object> ClearAdminCommand => _ClearAdminCommand ?? (_ClearAdminCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                Mouse.OverrideCursor = Cursors.Wait;
                try
                {
                    ScPswd.Clear();
                    new MessageBoxVM(Common.Res.SettingsWindows_ClearPswdMessage, Common.Res.SettingsWindows_NewPswd) { Image = System.Windows.MessageBoxImage.Warning }.Show(Dialog);
                }
                finally
                {
                    Mouse.OverrideCursor = Cursors.Arrow;
                }
            }));

        /// <summary>
        /// Вкладка с настройками для администратора закрывается
        /// </summary>
        private AllwaysExecCommand<object> _CloseAdminCommand;
        public AllwaysExecCommand<object> CloseAdminCommand => _CloseAdminCommand ?? (_CloseAdminCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                SCHandler.Item.ActivateAdmin(false);
            }));

        private bool _ButtonAdminIsEnabled;
        public bool ButtonAdminIsEnabled
        {
            get => _ButtonAdminIsEnabled;
            set { _ButtonAdminIsEnabled = value; OnPropertyChanged("ButtonAdminIsEnabled"); }
        }

        private void CheckAdminConfirm()
        {
            if (String.IsNullOrEmpty(NewAdminPswd) || String.IsNullOrEmpty(ConfirmAdminPswd))
                ButtonAdminIsEnabled = false;
            else
            {
                ScPswd.CheckAdminPswd(NewAdminPswd);
                ButtonAdminIsEnabled = NewAdminPswd == ConfirmAdminPswd;
            }
        }

        /// <summary>
        /// Копирование данных из другой базы данных
        /// </summary>
        private AllwaysExecCommand<object> _CopyDbCommand;
        public AllwaysExecCommand<object> CopyDbCommand => _CopyDbCommand ?? (_CopyDbCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                var dlg = new OpenFileDialogVM
                {
                    Title = Common.Res.CopyDb_Title,
                    Filter = "Database files (*.fdb)|*.fdb|All files (*.*)|*.*",
                    Multiselect = false
                };

                if (dlg.Show(Dialog))
                {
                    LoadFromDb loadFrom = new LoadFromDb(dlg.FileName);
                    List<GroupTable> groupTables = loadFrom.LoadGroup(TargetBase.otherDb);
                    List<CopyTable> copyTables = loadFrom.LoadCopyTable(groupTables, TargetBase.otherDb);
                    loadFrom.Load(copyTables);
                    MessageBox.Show(Common.Res.SettingsWindows_CopySaved, Common.Res.MainWindow_Title,
                        MessageBoxButton.OK, MessageBoxImage.Information);

                    // Refresh main form
                    SCHandler.Item.LoadedOtherDb();
                }
            }));

        #endregion

        #region Moderator

        /// <summary>
        /// Команда запускает новое диалоговое окно для редактирования локусов, аллелей и их частот
        /// </summary>
        private AllwaysExecCommand<object> _OpenLocusViewCommand;
        public AllwaysExecCommand<object> OpenLocusViewCommand => _OpenLocusViewCommand ?? (_OpenLocusViewCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                //CreateDialog(new LocusVM());
            }));

        /// <summary>
        /// Новый пароль модератора
        /// </summary>
        private string _NewModeratorPswd;
        public string NewModeratorPswd
        {
            get => _NewModeratorPswd;
            set
            {
                _NewModeratorPswd = value;
                if (!string.IsNullOrEmpty(value))
                    CheckConfirmModerator();
                OnPropertyChanged("NewModeratorPswd");
            }
        }

        /// <summary>
        /// Подтверждение нового пароля модератора
        /// </summary>
        private string _ConfirmModeratorPswd;
        public string ConfirmModeratorPswd
        {
            get => _ConfirmModeratorPswd;
            set
            {
                _ConfirmModeratorPswd = value;
                CheckConfirmModerator();
                OnPropertyChanged("ConfirmModeratorPswd");
            }
        }

        /// <summary>
        /// Возвращает ture - если новый пароль модератора совпадает с его подтверждением
        /// </summary>
        private bool _ButtonModeratorIsEnabled;
        public bool ButtonModeratorIsEnabled
        {
            get => _ButtonModeratorIsEnabled;
            set { _ButtonModeratorIsEnabled = value; OnPropertyChanged("ButtonModeratorIsEnabled"); }
        }

        private void CheckConfirmModerator()
        {
            if (String.IsNullOrEmpty(NewModeratorPswd) || String.IsNullOrEmpty(ConfirmModeratorPswd))
                ButtonModeratorIsEnabled = false;
            else
            {
                ScPswd.CheckModeratorPswd(NewModeratorPswd);
                ButtonModeratorIsEnabled = NewModeratorPswd == ConfirmModeratorPswd;
            }
        }

        private AllwaysExecCommand<string> _SetTimeElapsed;
        public AllwaysExecCommand<string> SetTimeElapsed => _SetTimeElapsed ?? (_SetTimeElapsed = new AllwaysExecCommand<string>(
            elapsed =>
            {
                try
                {
                    Convert.ToInt32(elapsed);
                    Common.Settings.Save();
                    new MessageBoxVM(Common.Res.SettingsWindow_ElapsedSet, Common.Res.MainWindow_Settings) { Image = MessageBoxImage.Information }.Show(Dialog);
                }
                catch (Exception err)
                {
                    new MessageBoxVM(err.Message, Common.Res.ModeratorUser) { Image = MessageBoxImage.Error }.Show(Dialog);
                }
            }));

        /// <summary>
        /// Задается новый пароль для модератора
        /// </summary>
        private AllwaysExecCommand<object> _NewModeratorPswdCommand;
        public AllwaysExecCommand<object> SaveModeratorPswdCommand => _NewModeratorPswdCommand ?? (_NewModeratorPswdCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                ScPswd.SaveModeratorPswd(NewModeratorPswd);
                new MessageBoxVM(Common.Res.SettingsWindows_NewPswdMessage, Common.Res.SettingsWindows_NewPswd) { Image = System.Windows.MessageBoxImage.Warning }.Show(Dialog);
                NewModeratorPswd = string.Empty;
                ConfirmModeratorPswd = string.Empty;

            }));

        private AllwaysExecCommand<PasswordBox> _CheckModeratorCommand;
        public AllwaysExecCommand<PasswordBox> CheckModeratorCommand => _CheckModeratorCommand ?? (_CheckModeratorCommand = new AllwaysExecCommand<PasswordBox>(
            ps =>
            {
                if (ps != null && ps.Password.Length > 0 && SC.Item.CheckModeratorPassword(ps.Password))
                    SCHandler.Item.ActivateModerator(true);
                else
                    SCHandler.Item.ActivateModerator(false);

                ps.Clear();
            }));

        #endregion

        #region Report

        /// <summary>
        /// Вызывает диалог выбора файла для загрузки шаблона отчета
        /// </summary>
        private AllwaysExecCommand<string> _LoadReportCommand;
        public AllwaysExecCommand<string> LoadReportCommand => _LoadReportCommand ?? (_LoadReportCommand = new AllwaysExecCommand<string>(
            name =>
            {
                string fileName;
                switch (name)
                {
                    case "btnLoadDirW":
                        fileName = GetFileName(Common.Res.ProfileWindow_DirectIdentification, Common.Settings.FILE_WORD);
                        SaveWordToDb(Settings.ToWord(NC.direct), fileName);
                        break;
                    case "btnLoadDirE":
                        fileName = GetFileName(Common.Res.ProfileWindow_DirectIdentification, Common.Settings.FILE_EXCEL);
                        SaveExcelToDb(Settings.ToExcel(NC.direct), fileName);
                        break;
                    case "btnLoadGeneW":
                        fileName = GetFileName(Common.Res.GeneTable_Title, Common.Settings.FILE_WORD);
                        SaveWordToDb(Settings.ToWord(NC.genetable), fileName);
                        break;
                    case "btnLoadGeneE":
                        fileName = GetFileName(Common.Res.GeneTable_Title, Common.Settings.FILE_EXCEL);
                        SaveExcelToDb(Settings.ToExcel(NC.genetable), fileName);
                        break;
                    case "btnLoad_CH_1S_PR_W":
                        fileName = GetFileName(Common.Res.CognationPresenter_MethodOneParent, Common.Settings.FILE_WORD);
                        SaveWordToDb(Settings.ToWord(NC.cognition_s), fileName);
                        break;
                    case "btnLoad_CH_1S_PR_E":
                        fileName = GetFileName(Common.Res.CognationPresenter_MethodOneParent, Common.Settings.FILE_EXCEL);
                        SaveExcelToDb(Settings.ToExcel(NC.cognition_s), fileName);
                        break;
                    case "btnLoad_2S_PR_W":
                        fileName = GetFileName(Common.Res.CognationPresenter_MethodTwoTwoProspective, Common.Settings.FILE_WORD);
                        SaveWordToDb(Settings.ToWord(NC.cognition_ss), fileName);
                        break;
                    case "btnLoad_2S_PR_E":
                        fileName = GetFileName(Common.Res.CognationPresenter_MethodTwoTwoProspective, Common.Settings.FILE_EXCEL);
                        SaveExcelToDb(Settings.ToExcel(NC.cognition_ss), fileName);
                        break;
                    case "btnLoad_1KN_1S_PR_W":
                        fileName = GetFileName(Common.Res.CognationPresenter_MethodOneKnownPresumed, Common.Settings.FILE_WORD);
                        SaveWordToDb(Settings.ToWord(NC.cognition_ks), fileName);
                        break;
                    case "btnLoad_1KN_1S_PR_E":
                        fileName = GetFileName(Common.Res.CognationPresenter_MethodOneKnownPresumed, Common.Settings.FILE_EXCEL);
                        SaveExcelToDb(Settings.ToExcel(NC.cognition_ks), fileName);
                        break;
                    case "btnLoad_BL_2_S_W":
                        fileName = GetFileName(Common.Res.BlendWindow_Method1, Common.Settings.FILE_WORD);
                        SaveWordToDb(Settings.ToWord(NC.blend_ss), fileName);
                        break;
                    case "btnLoad_BL_KN_S_W":
                        fileName = GetFileName(Common.Res.BlendWindow_Method2, Common.Settings.FILE_WORD);
                        SaveWordToDb(Settings.ToWord(NC.blend_ks), fileName);
                        break;
                    case "btnLoad_BL_S_U_W":
                        fileName = GetFileName(Common.Res.BlendWindow_Method3, Common.Settings.FILE_WORD);
                        SaveWordToDb(Settings.ToWord(NC.blend_su), fileName);
                        break;
                    case "btnLoad_BL_3S_W":
                        fileName = GetFileName(Common.Res.BlendWindow_Method4, Common.Settings.FILE_WORD);
                        SaveWordToDb(Settings.ToWord(NC.blend_sss), fileName);
                        break;
                    case "btnLoad_BL_K_2S_W":
                        fileName = GetFileName(Common.Res.BlendWindow_Method5, Common.Settings.FILE_WORD);
                        SaveWordToDb(Settings.ToWord(NC.blend_kss), fileName);
                        break;
                    case "btnLoad_BL_K_S_U_W":
                        fileName = GetFileName(Common.Res.BlendWindow_Method6, Common.Settings.FILE_WORD);
                        SaveWordToDb(Settings.ToWord(NC.blend_ksu), fileName);
                        break;
                    case "btnLoad_BL_S_2U_W":
                        fileName = GetFileName(Common.Res.BlendWindow_Method7, Common.Settings.FILE_WORD);
                        SaveWordToDb(Settings.ToWord(NC.blend_suu), fileName);
                        break;
                    case "btnLoad_BL_2S_U_W":
                        fileName = GetFileName(Common.Res.BlendWindow_Method8, Common.Settings.FILE_WORD);
                        SaveWordToDb(Settings.ToWord(NC.blend_ssu), fileName);
                        break;
                    case "btnLoad_ikl":
                        fileName = GetFileName(Common.Res.TemplateIKL, Common.Settings.FILE_EXCEL);
                        SaveExcelToDb(Settings.ToExcel(NC.template_ikl), fileName);
                        break;
                    case "btnLoad_ik2":
                        fileName = GetFileName(Common.Res.TemplateIK2, Common.Settings.FILE_EXCEL);
                        SaveExcelToDb(Settings.ToExcel(NC.template_ik2), fileName);
                        break;
                    case "btnLoad_dnk":
                        fileName = GetFileName(Common.Res.TemplateDNK, Common.Settings.FILE_EXCEL);
                        SaveExcelToDb(Settings.ToExcel(NC.template_dnk), fileName);
                        break;
                    default:
                        break;
                }

            }));
        private string GetFileName(string title, string filter)
        {
            var dlg = new OpenFileDialogVM
            {
                Title = title,
                Filter = filter,
                Multiselect = false
            };

            if (dlg.Show(Dialog))
                return dlg.FileName;
            else
                return String.Empty;
        }
        private void SaveWordToDb(string title, string fileName)
        {
            if (String.IsNullOrEmpty(fileName))
                return;
#if TRIAL
            new MessageBoxVM { Message = Common.Res.TrialWindow_DontSave, Caption = Common.Res.MainWindow_Title, Image = MessageBoxImage.Warning }.Show(Dialogs);
#else
            Fb.Dictionary.SaveSettingToDb(title, title, File.ReadAllText(fileName));
            MessageBox.Show(Common.Res.SettingsWindows_TemplateSaved, Common.Res.MainWindow_Title,
                MessageBoxButton.OK, MessageBoxImage.Information);
#endif
        }
        private void SaveExcelToDb(string title, string fileName)
        {
            if (String.IsNullOrEmpty(fileName))
                return;
#if TRIAL
            new MessageBoxVM { Message = Common.Res.TrialWindow_DontSave, Caption = Common.Res.MainWindow_Title, Image = MessageBoxImage.Warning }.Show(Dialogs);
#else
            byte[] b = File.ReadAllBytes(fileName);
            Fb.Dictionary.SaveSettingToDb(title, title, Convert.ToBase64String(b));
            MessageBox.Show(Common.Res.SettingsWindows_TemplateSaved, Common.Res.MainWindow_Title,
                MessageBoxButton.OK, MessageBoxImage.Information);
#endif
        }

        /// <summary>
        /// Загружает документ шаблона для просмотра
        /// </summary>
        private AllwaysExecCommand<string> _ShowReportCommand;
        public AllwaysExecCommand<string> ShowReportCommand => _ShowReportCommand ?? (_ShowReportCommand = new AllwaysExecCommand<string>(
            name =>
            {
                System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor;
                try
                {
                    switch (name)
                    {
                        case "btnShowDirW":
                            new ReportTemplates().ShowWordReport(NC.direct);
                            break;
                        case "btnShowDirE":
                            new ReportTemplates().ShowExcelReport(NC.direct);
                            break;
                        case "btnShowGeneW":
                            new ReportTemplates().ShowWordReport(NC.genetable);
                            break;
                        case "btnShowGeneE":
                            new ReportTemplates().ShowExcelReport(NC.genetable);
                            break;
                        case "btnShow_CH_1S_PR_W":
                            new ReportTemplates().ShowWordReport(NC.cognition_s);
                            break;
                        case "btnShow_CH_1S_PR_E":
                            new ReportTemplates().ShowExcelReport(NC.cognition_s);
                            break;
                        case "btnShow_2S_PR_W":
                            new ReportTemplates().ShowWordReport(NC.cognition_ss);
                            break;
                        case "btnShow_2S_PR_E":
                            new ReportTemplates().ShowExcelReport(NC.cognition_ss);
                            break;
                        case "btnShow_1KN_1S_PR_W":
                            new ReportTemplates().ShowWordReport(NC.cognition_ks);
                            break;
                        case "btnShow_1KN_1S_PR_E":
                            new ReportTemplates().ShowExcelReport(NC.cognition_ks);
                            break;
                        case "btnShow_BL_2_S_W":
                            new ReportTemplates().ShowWordReport(NC.blend_ss);
                            break;
                        case "btnShow_BL_KN_S_W":
                            new ReportTemplates().ShowWordReport(NC.blend_ks);
                            break;
                        case "btnShow_BL_S_U_W":
                            new ReportTemplates().ShowWordReport(NC.blend_su);
                            break;
                        case "btnShow_BL_3S_W":
                            new ReportTemplates().ShowWordReport(NC.blend_sss);
                            break;
                        case "btnShow_BL_K_2S_W":
                            new ReportTemplates().ShowWordReport(NC.blend_kss);
                            break;
                        case "btnShow_BL_K_S_U_W":
                            new ReportTemplates().ShowWordReport(NC.blend_ksu);
                            break;
                        case "btnShow_BL_S_2U_W":
                            new ReportTemplates().ShowWordReport(NC.blend_suu);
                            break;
                        case "btnShow_BL_2S_U_W":
                            new ReportTemplates().ShowWordReport(NC.blend_ssu);
                            break;
                        case "btnShow_ikl":
                            new ReportTemplates().ShowExcelReport(NC.template_ikl);
                            break;
                        case "btnShow_ik2":
                            new ReportTemplates().ShowExcelReport(NC.template_ik2);
                            break;
                        case "btnShow_dnk":
                            new ReportTemplates().ShowExcelReport(NC.template_dnk);
                            break;
                        default:
                            break;
                    }
                }
                finally
                {
                    System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default;
                }
            }));

        #endregion

        private AllwaysExecCommand<TabControl> _HelpCommand;
        public AllwaysExecCommand<TabControl> HelpCommand => _HelpCommand ?? (_HelpCommand = new AllwaysExecCommand<TabControl>(
            tc =>
            {
                switch (tc.SelectedIndex)
                {
                    case 0:
                        System.Windows.Forms.Help.ShowHelp(null, Common.Help.File, System.Windows.Forms.HelpNavigator.Topic, Common.Help.SettingsInterface);
                        break;
                    case 1:
                        System.Windows.Forms.Help.ShowHelp(null, Common.Help.File, System.Windows.Forms.HelpNavigator.Topic, Common.Help.SettingsReports);
                        break;
                    case 2:
                        System.Windows.Forms.Help.ShowHelp(null, Common.Help.File, System.Windows.Forms.HelpNavigator.Topic, Common.Help.SettingsExport);
                        break;
                    case 3:
                        System.Windows.Forms.Help.ShowHelp(null, Common.Help.File, System.Windows.Forms.HelpNavigator.Topic, Common.Help.SettingsModerator);
                        break;
                    default:
                        System.Windows.Forms.Help.ShowHelp(null, Common.Help.File, System.Windows.Forms.HelpNavigator.Topic, Common.Help.Settings);
                        break;
                }

            }));

        #region Observer
        public override void OnNext(SysMessageInfo value)
        {
            switch (value.MessageType)
            {
                case MessageType.ActivateAdmin:
                    ActivateAdminInterface(value);
                    break;
                case MessageType.ActivateModerator:
                    ActivateModeratorInterface(value);
                    break;
                default:
                    break;
            }
        }
        public void OnError(Exception error)
        {
            //throw new NotImplementedException();
        }
        public void OnCompleted()
        {
            //throw new NotImplementedException();
        }

        private void ActivateAdminInterface(SysMessageInfo value)
        {
            if (value.obj is bool activeAdminInterfase)
            {
                if (AdminVisible == Visibility.Visible && !activeAdminInterfase)
                {
                    AdminVisible = Visibility.Collapsed;
                    CurrIndex = 0;
                    return;
                }
                else
                    AdminVisible = activeAdminInterfase ? Visibility.Visible : Visibility.Collapsed;

            }
        }
        private void ActivateModeratorInterface(SysMessageInfo value)
        {
            if (value.obj is bool v)
            {
                ModeratorVisible = v ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        #endregion

        #region DataError

        public string Error => throw new NotImplementedException();

        public string this[string columnName]
        {
            get
            {
                string error = String.Empty;
                switch (columnName)
                {
                    case "NewModeratorPswd":
                        string check = ScPswd.CheckModeratorPswd(NewModeratorPswd);
                        if (!string.IsNullOrEmpty(check))
                            error = check;
                        break;
                    case "NewAdminPswd":
                        string checkAdmin = ScPswd.CheckAdminPswd(NewAdminPswd);
                        if (!string.IsNullOrEmpty(checkAdmin))
                            error = checkAdmin;
                        break;
                }
                return error;
            }
        }

        #endregion

    }
}
