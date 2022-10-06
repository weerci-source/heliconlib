using LIteGL.Core.MVVM;
using hco = LIteGL.Core.Observer;
using LiteGL.CommonSet;
using LiteGL.Data;
using LiteGL.Handlers;
using LiteGL.Model;
using LiteGL.ViewModels;
using MegaC.Reports;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using cs = LiteGL.CommonSet;
using mvvm = LIteGL.Core.MVVM;
using System.Collections.ObjectModel;

namespace Settings
{
    public class SettingsVM : BaseVM
    {

        public SettingsVM(bool isObserver = true) : base(isObserver)
        {
            DialogType = DialogType.Modal;
            Common.Settings.IsEnabledAdminButton = false;

            LangView = Fb.Dictionary.LoadLang();
            CurrentLang = LangView.FirstOrDefault(n => n.Id == Common.Settings.Lang);

            ViewResult = Fb.Dictionary.LoadViewMethods();
            CurrentViewResult = ViewResult.FirstOrDefault(n => n.Item1 == Common.Settings.ViewResult);

            ViewCalcAvg = Fb.Dictionary.LoadCalcAvg();
            CurrentCalcAvg = ViewCalcAvg.FirstOrDefault(n => n.Item1 == Common.Settings.CalcAvg);

            ViewPopulations = Population.Load();
            CurrentPopulation = ViewPopulations.FirstOrDefault(n=>n.Id == Common.Settings.PopulationId);

#if NACCESS
            AdminVisible = Visibility.Visible;
            ModeratorVisible = Visibility.Visible;
#endif
#if TRIAL
            ModeratorVisible = Visibility.Visible;
#endif
            CancelColorCommand.Execute(null);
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
        private mvvm.AllwaysExecCommand<object> comfirmDeleteLocusAllCommand;
        public mvvm.AllwaysExecCommand<object> ComfirmDeleteLocusAllCommand => comfirmDeleteLocusAllCommand ?? (comfirmDeleteLocusAllCommand = new mvvm.AllwaysExecCommand<object>(
            obj =>
            {
                if (obj is bool isChecked)
                {
                    Common.Settings.EnableConfirmLocusAllDelete = isChecked;
                    Common.Settings.Save();
                }
            }));

        /// <summary>
        /// Установка отображения окна подтверждения удаления аллели для всех пользователей
        /// </summary>
        private mvvm.AllwaysExecCommand<object> comfirmDeleteAlleleAllCommand;
        public mvvm.AllwaysExecCommand<object> ComfirmDeleteAlleleAllCommand => comfirmDeleteAlleleAllCommand ?? (comfirmDeleteAlleleAllCommand = new mvvm.AllwaysExecCommand<object>(
            obj =>
            {
                if (obj is bool isChecked)
                {
                    Common.Settings.EnableConfirmAlleleAllDelete = isChecked;
                    Common.Settings.Save();
                }
            }));

        /// <summary>
        /// Установка отображения окна подтверждения удаления локуса для всех пользователей
        /// </summary>
        private mvvm.AllwaysExecCommand<bool> comfirmDeleteLocusCommand;
        public mvvm.AllwaysExecCommand<bool> ComfirmDeleteLocusCommand => comfirmDeleteLocusCommand ?? (comfirmDeleteLocusCommand = new mvvm.AllwaysExecCommand<bool>(
            isChecked =>
            {
                Common.Settings.EnableConfirmLocusDelete = isChecked;
                Common.Settings.Save();
            }));

        /// <summary>
        /// Установка отображения окна подтверждения удаления аллели
        /// </summary>
        private mvvm.AllwaysExecCommand<bool> comfirmDeleteAlleleCommand;
        public mvvm.AllwaysExecCommand<bool> ComfirmDeleteAlleleCommand => comfirmDeleteAlleleCommand ?? (comfirmDeleteAlleleCommand = new mvvm.AllwaysExecCommand<bool>(
            isChecked =>
            {
                Common.Settings.EnableConfirmAlleleDelete = isChecked;
                Common.Settings.Save();
            }));

        /// <summary>
        /// Установка отображения окна подтверждения удаления профиля
        /// </summary>
        private mvvm.AllwaysExecCommand<bool> comfirmDeleteProfileCommand;
        public mvvm.AllwaysExecCommand<bool> ComfirmDeleteProfileCommand => comfirmDeleteProfileCommand ?? (comfirmDeleteProfileCommand = new mvvm.AllwaysExecCommand<bool>(
            isChecked =>
            {
                Common.Settings.EnableConfirmProfileDelete = isChecked;
                Common.Settings.Save();
            }));

        private mvvm.AllwaysExecCommand<bool> comfirmDeleteSynonymCommand;
        /// <summary>
        /// Установка отображения окна подтверждения удаления синонима
        /// </summary>
        public mvvm.AllwaysExecCommand<bool> ComfirmDeleteSynonymCommand => comfirmDeleteSynonymCommand ?? (comfirmDeleteSynonymCommand = new mvvm.AllwaysExecCommand<bool>(
            isChecked =>
            {
                Common.Settings.EnableConfirmSynonymDelete = isChecked;
                Common.Settings.Save();
            }));

        private mvvm.AllwaysExecCommand<bool> _ComfirmDeletePopulationCommand;
        /// <summary>
        /// Установка отображения поддтверждения на удаление популяции
        /// </summary>
        public mvvm.AllwaysExecCommand<bool> ComfirmDeletePopulationCommand => _ComfirmDeletePopulationCommand ?? (_ComfirmDeletePopulationCommand = new mvvm.AllwaysExecCommand<bool>(
            isChecked =>
            {
                Common.Settings.EnableConfirmPopulationDelete = isChecked;
                Common.Settings.Save();
            }));
        #endregion

        #region Colors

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
        private mvvm.AllwaysExecCommand<object> loadColorBoxCommand;
        public mvvm.AllwaysExecCommand<object> LoadColorBoxCommand => loadColorBoxCommand ?? (loadColorBoxCommand = new mvvm.AllwaysExecCommand<object>(
            obj =>
            {
                string name = obj as string;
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
        private mvvm.ActionCommand<object> saveColorCommand;
        public mvvm.ActionCommand<object> SaveColorCommand => saveColorCommand ?? (saveColorCommand = new mvvm.ActionCommand<object>(this,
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
        private mvvm.ActionCommand<object> cancelColorCommand;
        public mvvm.ActionCommand<object> CancelColorCommand => cancelColorCommand ?? (cancelColorCommand = new mvvm.ActionCommand<object>(this,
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
            },
            obj => IsChanged));

        /// <summary>
        /// Вызывается окно выбора цвета для элемента
        /// </summary>
        private mvvm.AllwaysExecCommand<object> restoreColorCommand;
        public mvvm.AllwaysExecCommand<object> RestoreColorCommand => restoreColorCommand ?? (restoreColorCommand = new mvvm.AllwaysExecCommand<object>(
            obj =>
            {
                if (new MessageBoxVM
                {
                    Caption = Common.Res.MainWindow_Title,
                    Message = String.Format(Common.Res.MessageRestoreColor),
                    Buttons = MessageBoxButton.YesNo,
                    Image = MessageBoxImage.Question
                }
                    .Show(Dialog) == MessageBoxResult.Yes)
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
        private mvvm.AllwaysExecCommand<bool> _SetVisibleControlCommand;
        public mvvm.AllwaysExecCommand<bool> SetVisibleControlCommand => _SetVisibleControlCommand ?? (_SetVisibleControlCommand = new mvvm.AllwaysExecCommand<bool>(
            isChecked =>
            {
                Common.Settings.VisibleControl = isChecked;
                Common.Settings.Save();
                ProfileHandler.Item.ChangeVisibleProfilies();
            }));

        /// <summary>
        /// Установка отображения профиля типа Expert на основной форме
        /// </summary>
        private mvvm.AllwaysExecCommand<bool> _SetVisibleExpertCommand;
        public mvvm.AllwaysExecCommand<bool> SetVisibleExpertCommand => _SetVisibleExpertCommand ?? (_SetVisibleExpertCommand = new mvvm.AllwaysExecCommand<bool>(
            isChecked =>
            {
                Common.Settings.VisibleExpert = isChecked;
                Common.Settings.Save();
                ProfileHandler.Item.ChangeVisibleProfilies();
            }));

        /// <summary>
        /// Установка отображения профиля типа Profile на основной форме
        /// </summary>
        private mvvm.AllwaysExecCommand<bool> _SetVisibleProfileCommand;
        public mvvm.AllwaysExecCommand<bool> SetVisibleProfileCommand => _SetVisibleProfileCommand ?? (_SetVisibleProfileCommand = new mvvm.AllwaysExecCommand<bool>(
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

        private mvvm.AllwaysExecCommand<Lang> _SetLang;
        public mvvm.AllwaysExecCommand<Lang> SetLang => _SetLang ?? (_SetLang = new mvvm.AllwaysExecCommand<Lang>(
            lg =>
            {
                CurrentLang = lg;
                Common.Settings.Lang = CurrentLang.Id;
                Common.Settings.Save();
                Common.Res.Load();

                PluggersRes.LoadResoruces();

            }));

        /// <summary>
        /// Установка отображения меню
        /// </summary>
        private mvvm.AllwaysExecCommand<bool> _SetShowMenuCommand;
        public mvvm.AllwaysExecCommand<bool> SetShowMenuCommand => _SetShowMenuCommand ?? (_SetShowMenuCommand = new mvvm.AllwaysExecCommand<bool>(
            isChecked =>
            {
                Common.Settings.VisibleMenu = isChecked;
                Common.Settings.Save();
            }));

        /// <summary>
        /// Установка отображения панели инструментов
        /// </summary>
        private mvvm.AllwaysExecCommand<bool> _SetShowToolBarCommand;
        public mvvm.AllwaysExecCommand<bool> SetShowToolBarCommand => _SetShowToolBarCommand ?? (_SetShowToolBarCommand = new mvvm.AllwaysExecCommand<bool>(
            isChecked =>
            {
                Common.Settings.VisibleToolBar = isChecked;
                Common.Settings.Save();
            }));

        /// <summary>
        /// Установка отображения строки состояния
        /// </summary>
        private mvvm.AllwaysExecCommand<bool> _SetShowStatusBarCommand;
        public mvvm.AllwaysExecCommand<bool> SetShowStatusBarCommand => _SetShowStatusBarCommand ?? (_SetShowStatusBarCommand = new mvvm.AllwaysExecCommand<bool>(
            isChecked =>
            {
                Common.Settings.VisibleStatusBar = isChecked;
                Common.Settings.Save();
            }));

        /// <summary>
        /// Отображение кнопок ToolBar
        /// </summary>
        private mvvm.AllwaysExecCommand<CheckBox> _SetVisibleButtonCommand;
        public mvvm.AllwaysExecCommand<CheckBox> SetVisibleButtonCommand => _SetVisibleButtonCommand ?? (_SetVisibleButtonCommand = new mvvm.AllwaysExecCommand<CheckBox>(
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

        #region Calculation

        private mvvm.AllwaysExecCommand<bool> _SetPminCommand;
        public mvvm.AllwaysExecCommand<bool> SetPminCommand => _SetPminCommand ?? (_SetPminCommand = new mvvm.AllwaysExecCommand<bool>(
            isChecked =>
            {
                Common.Settings.Pmin = isChecked;
                Common.Settings.Save();
            }));

        /// <summary>
        /// Список методов отображения десятичных значений, поддерживаемый системой
        /// </summary>
        private List<Tuple<int, string>> _ViewResult;
        public List<Tuple<int, string>> ViewResult { get => _ViewResult; set { _ViewResult = value; OnPropertyChanged("ViewResult"); } }

        private Tuple<int, string> _CurrentViewResult;
        public Tuple<int, string> CurrentViewResult { get => _CurrentViewResult; set { _CurrentViewResult = value; OnPropertyChanged("CurrentViewResult"); } }

        private mvvm.AllwaysExecCommand<Tuple<int, string>> _SetViewResult;
        public mvvm.AllwaysExecCommand<Tuple<int, string>> SetViewResult => _SetViewResult ?? (_SetViewResult = new mvvm.AllwaysExecCommand<Tuple<int, string>>(
            vr =>
            {
                CurrentViewResult = vr;
                Common.Settings.ViewResult = CurrentViewResult.Item1;
                Common.Settings.Save();
            }));

        private List<Tuple<int, string>> _ViewCalcAvg;
        /// <summary>
        /// Список методов вычисления среднего значения, поддерживаемый системой
        /// </summary>
        public List<Tuple<int, string>> ViewCalcAvg { get => _ViewCalcAvg; set { _ViewCalcAvg = value; OnPropertyChanged("ViewCalcAvg"); } }

        private Tuple<int, string> _CurrentCalcAvg;
        public Tuple<int, string> CurrentCalcAvg { get => _CurrentCalcAvg; set { _CurrentCalcAvg = value; OnPropertyChanged("CurrentCalcAvg"); } }

        private ObservableCollection<Population> _ViewPopulations;
        public ObservableCollection<Population> ViewPopulations { get => _ViewPopulations; set { _ViewPopulations = value; OnPropertyChanged("ViewPopulations"); } }

        private Population _CurrentPopulation;
        public Population CurrentPopulation { get => _CurrentPopulation; set { _CurrentPopulation = value; OnPropertyChanged("CurrentPopulation"); } }

        private mvvm.AllwaysExecCommand<Tuple<int, string>> _SetCalcAvg;
        public mvvm.AllwaysExecCommand<Tuple<int, string>> SetCalcAvg => _SetCalcAvg ?? (_SetCalcAvg = new mvvm.AllwaysExecCommand<Tuple<int, string>>(
            ca =>
            {
                CurrentCalcAvg = ca;
                Common.Settings.CalcAvg = CurrentCalcAvg.Item1;
                Common.Settings.Save();
            }));

        private mvvm.AllwaysExecCommand<Population> _SetPopulation;
        public mvvm.AllwaysExecCommand<Population> SetPopulation => _SetPopulation ?? (_SetPopulation = new mvvm.AllwaysExecCommand<Population>(
           p =>
           {
               Common.Settings.PopulationId = (CurrentPopulation = p).Id;
               Common.Settings.CalcAvg = CurrentCalcAvg.Item1;
               Common.Settings.Save();
           }));

        private mvvm.AllwaysExecCommand<int> _SetMutationCount;
        public mvvm.AllwaysExecCommand<int> SetMutationCount => _SetMutationCount ?? (_SetMutationCount = new mvvm.AllwaysExecCommand<int>(
            mc =>
            {
                Common.Settings.MutationCount = mc;
                Common.Settings.Save();
            }));

        private mvvm.AllwaysExecCommand<int> _SetDecimalPlaceCount;
        public mvvm.AllwaysExecCommand<int> SetDecimalPlaceCount => _SetDecimalPlaceCount ?? (_SetDecimalPlaceCount = new mvvm.AllwaysExecCommand<int>(
            dpc =>
            {
                Common.Settings.DecimalPlaceCount = dpc;
                Common.Settings.Save();
            }));


        #endregion

        #region Import/Export

        private mvvm.AllwaysExecCommand<object> _ImportExpert;
        public mvvm.AllwaysExecCommand<object> ImportExpert => _ImportExpert ?? (_ImportExpert = new mvvm.AllwaysExecCommand<object>(
            obj =>
            {
#if TRIAL
                new MessageBoxVM { Message = Common.Res.TrialWindow_DontSave1, Caption = Common.Res.MainWindow_Title, Image = MessageBoxImage.Warning }.Show(Dialogs);
#endif
            }));

        private mvvm.AllwaysExecCommand<object> _ExportExpert;
        public mvvm.AllwaysExecCommand<object> ExportExpert => _ExportExpert ?? (_ExportExpert = new mvvm.AllwaysExecCommand<object>(
            obj =>
            {
#if TRIAL
                new MessageBoxVM { Message = Common.Res.TrialWindow_DontSave1, Caption = Common.Res.MainWindow_Title, Image = MessageBoxImage.Warning }.Show(Dialogs);
#endif
            }));

        private mvvm.AllwaysExecCommand<object> _ImportLocusLibrary;
        public mvvm.AllwaysExecCommand<object> ImportLocusLibrary => _ImportLocusLibrary ?? (_ImportLocusLibrary = new mvvm.AllwaysExecCommand<object>(
            obj =>
            {
#if TRIAL
                new MessageBoxVM { Message = Common.Res.TrialWindow_DontSave1, Caption = Common.Res.MainWindow_Title, Image = MessageBoxImage.Warning }.Show(Dialogs);
#endif
            }));

        private mvvm.AllwaysExecCommand<object> _ExportLocusLibrary;
        public mvvm.AllwaysExecCommand<object> ExportLocusLibrary => _ExportLocusLibrary ?? (_ExportLocusLibrary = new mvvm.AllwaysExecCommand<object>(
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
        private mvvm.AllwaysExecCommand<object> _SavePasswordAdminCommand;
        public mvvm.AllwaysExecCommand<object> SavePasswordAdminCommand => _SavePasswordAdminCommand ?? (_SavePasswordAdminCommand = new mvvm.AllwaysExecCommand<object>(
            obj =>
            {
                ScPswd.SaveAdminPswd(NewAdminPswd);
                new MessageBoxVM(Common.Res.SettingsWindows_NewPswdMessage, Common.Res.SettingsWindows_NewPswd) { Image = System.Windows.MessageBoxImage.Warning }
                .Show(Dialog);
                NewAdminPswd = string.Empty;
                ConfirmAdminPswd = string.Empty;
            }));

        /// <summary>
        /// Сбрасывается пароль администратора и привязка к диску
        /// </summary>
        private mvvm.AllwaysExecCommand<object> _ClearAdminCommand;
        public mvvm.AllwaysExecCommand<object> ClearAdminCommand => _ClearAdminCommand ?? (_ClearAdminCommand = new mvvm.AllwaysExecCommand<object>(
            obj =>
            {
                Mouse.OverrideCursor = Cursors.Wait;
                try
                {
                    ScPswd.Clear();
                    new MessageBoxVM(Common.Res.SettingsWindows_ClearPswdMessage, Common.Res.SettingsWindows_NewPswd) { Image = System.Windows.MessageBoxImage.Warning }
                    .Show(Dialog);
                }
                finally
                {
                    Mouse.OverrideCursor = Cursors.Arrow;
                }
            }));

        /// <summary>
        /// Вкладка с настройками для администратора закрывается
        /// </summary>
        private mvvm.AllwaysExecCommand<object> _CloseAdminCommand;
        public mvvm.AllwaysExecCommand<object> CloseAdminCommand => _CloseAdminCommand ?? (_CloseAdminCommand = new mvvm.AllwaysExecCommand<object>(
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
        private mvvm.AllwaysExecCommand<object> _CopyDbCommand;
        public mvvm.AllwaysExecCommand<object> CopyDbCommand => _CopyDbCommand ?? (_CopyDbCommand = new mvvm.AllwaysExecCommand<object>(
            obj =>
            {
                Dialog = new OpenFileDialogVM
                {
                    Title = Common.Res.CopyDb_Title,
                    Filter = "Database files (*.fdb)|*.fdb|All files (*.*)|*.*",
                    Multiselect = false
                };

                if (Dialog is OpenFileDialogVM dlg && dlg.Result == true)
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
        private mvvm.AllwaysExecCommand<object> _OpenLocusViewCommand;
        public mvvm.AllwaysExecCommand<object> OpenLocusViewCommand => _OpenLocusViewCommand ?? (_OpenLocusViewCommand = new mvvm.AllwaysExecCommand<object>(
            obj =>
            {
                Common.Routing.StartPluggin("LocusMenu");// GetMainVM().Dialogs.Add(new LocusVM());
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

        private mvvm.AllwaysExecCommand<string> _SetTimeElapsed;
        public mvvm.AllwaysExecCommand<string> SetTimeElapsed => _SetTimeElapsed ?? (_SetTimeElapsed = new mvvm.AllwaysExecCommand<string>(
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
        private mvvm.AllwaysExecCommand<object> _NewModeratorPswdCommand;
        public mvvm.AllwaysExecCommand<object> SaveModeratorPswdCommand => _NewModeratorPswdCommand ?? (_NewModeratorPswdCommand = new mvvm.AllwaysExecCommand<object>(
            obj =>
            {
                ScPswd.SaveModeratorPswd(NewModeratorPswd);
                new MessageBoxVM(Common.Res.SettingsWindows_NewPswdMessage, Common.Res.SettingsWindows_NewPswd) { Image = System.Windows.MessageBoxImage.Warning }.Show(Dialog);
                NewModeratorPswd = string.Empty;
                ConfirmModeratorPswd = string.Empty;

            }));

        private mvvm.AllwaysExecCommand<PasswordBox> _CheckModeratorCommand;
        public mvvm.AllwaysExecCommand<PasswordBox> CheckModeratorCommand => _CheckModeratorCommand ?? (_CheckModeratorCommand = new mvvm.AllwaysExecCommand<PasswordBox>(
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

        private string _SelectedTemplate = "";
        /// <summary>
        /// Текущий набор шаблонов отчета выбранный в treeview
        /// </summary>
        public string SelectedTemplate { get => _SelectedTemplate; set { _SelectedTemplate = value; OnPropertyChanged("SelectedTemplate"); } }

        /// <summary>
        /// Сохранение шаблона отчета в базе данных
        /// </summary>
        private mvvm.AllwaysExecCommand<string> _LoadReportCommand;
        public mvvm.AllwaysExecCommand<string> LoadReportCommand => _LoadReportCommand ?? (_LoadReportCommand = new mvvm.AllwaysExecCommand<string>(
            name =>
            {
                string fileName;
                switch (name)
                {
                    case "btnLoadKAA_LR":
                        fileName = GetFileName(PluggersRes.settings_temp_blend_kaa_lr, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.settings_temp_blend_kaa_lr, fileName);
                        break;
                    case "btnLoadCCCAA_P":
                        fileName = GetFileName(PluggersRes.settings_temp_relative_cccaa_p, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.settings_temp_relative_cccaa_p, fileName);
                        break;
                    case "btnLoadCCAA_P":
                        fileName = GetFileName(PluggersRes.settings_temp_relative_ccaa_p, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.settings_temp_relative_ccaa_p, fileName);
                        break;
                    case "btnLoadCCCA_P":
                        fileName = GetFileName(PluggersRes.settings_temp_relative_ccca_p, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.settings_temp_relative_ccca_p, fileName);
                        break;
                    case "btnLoadCCA_P":
                        fileName = GetFileName(PluggersRes.settings_temp_relative_cca_p, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.settings_temp_relative_cca_p, fileName);
                        break;
                    case "btnLoadCAA_PP":
                        fileName = GetFileName(PluggersRes.settings_temp_relative_caa_pp, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.settings_temp_relative_caa_pp, fileName);
                        break;
                    case "btnLoadCAP_PP":
                        fileName = GetFileName(PluggersRes.settings_temp_relative_ca_pp, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.settings_temp_relative_ca_pp, fileName);
                        break;
                    case "btnLoadDirPPW":
                        fileName = GetFileName(PluggersRes.settings_temp_relative_d_pp, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.settings_temp_relative_d_pp, fileName);
                        break;
                    case "btnLoadPP_E":
                        fileName = GetFileName(PluggersRes.settings_temp_relative_d_pp, Common.Settings.FILE_EXCEL);
                        SaveExcelToDb(PluggersRes.settings_temp_relative_d_pp, fileName);
                        break;
                    case "btnLoadDirLRW":
                        fileName = GetFileName(PluggersRes.settings_temp_relative_d_lr, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.settings_temp_relative_d_lr, fileName);
                        break;
                    case "btnLoadDNA":
                        fileName = GetFileName(PluggersRes.settings_temp_card_dna, Common.Settings.FILE_EXCEL);
                        SaveExcelToDb(PluggersRes.settings_temp_card_dna, fileName);
                        break;
                    case "btnLoadIK2":
                        fileName = GetFileName(PluggersRes.settings_temp_card_ik2, Common.Settings.FILE_EXCEL);
                        SaveExcelToDb(PluggersRes.settings_temp_card_ik2, fileName);
                        break;
                    case "btnLoadIKL":
                        fileName = GetFileName(PluggersRes.settings_temp_card_ikl, Common.Settings.FILE_EXCEL);
                        SaveExcelToDb(PluggersRes.settings_temp_card_ikl, fileName);
                        break;
                    case "btnLoadAAU_LR":
                        fileName = GetFileName(PluggersRes.settings_temp_blend_aau_lr, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.settings_temp_blend_aau_lr, fileName);
                        break;
                    case "btnLoadAUU_LR":
                        fileName = GetFileName(PluggersRes.settings_temp_blend_auu_lr, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.settings_temp_blend_auu_lr, fileName);
                        break;
                    case "btnLoadKAU_LR":
                        fileName = GetFileName(PluggersRes.settings_temp_blend_kau_lr, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.settings_temp_blend_kau_lr, fileName);
                        break;
                    case "btnLoadKAA_P":
                        fileName = GetFileName(PluggersRes.settings_temp_blend_kaa_p, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.settings_temp_blend_kaa_p, fileName);
                        break;
                    case "btnLoadAAA_P":
                        fileName = GetFileName(PluggersRes.settings_temp_blend_aaa_p, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.settings_temp_blend_aaa_p, fileName);
                        break;
                    case "btnLoadAU_LR":
                        fileName = GetFileName(PluggersRes.settings_temp_blend_au_lr, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.settings_temp_blend_au_lr, fileName);
                        break;
                    case "btnLoadKA_LR":
                        fileName = GetFileName(PluggersRes.settings_temp_blend_ka_lr, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.settings_temp_blend_ka_lr, fileName);
                        break;
                    case "btnLoadKA_P":
                        fileName = GetFileName(PluggersRes.settings_temp_blend_ka_p, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.settings_temp_blend_ka_p, fileName);
                        break;
                    case "btnLoadAA_LR":
                        fileName = GetFileName(PluggersRes.settings_temp_blend_aa_lr, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.settings_temp_blend_aa_lr, fileName);
                        break;
                    case "btnLoadAA_P":
                        fileName = GetFileName(PluggersRes.settings_temp_blend_aa_p, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.settings_temp_blend_aa_p, fileName);
                        break;
                    case "btnLoadCAS_LR":
                        fileName = GetFileName(PluggersRes.settings_temp_relative_cas_lr, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.settings_temp_relative_cas_lr, fileName);
                        break;
                    case "btnLoadCSS_LR":
                        fileName = GetFileName(PluggersRes.settings_temp_relative_css_lr, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.settings_temp_relative_css_lr, fileName);
                        break;
                    case "btnLoadCS_LR":
                        fileName = GetFileName(PluggersRes.settings_temp_relative_cs_lr, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.settings_temp_relative_cs_lr, fileName);
                        break;
                    case "btnLoadCPP_LR":
                        fileName = GetFileName(PluggersRes.settings_temp_relative_cpp_lr, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.settings_temp_relative_cpp_lr, fileName);
                        break;
                    case "btnLoadCAPP_LR":
                        fileName = GetFileName(PluggersRes.settings_temp_relative_capp_lr, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.settings_temp_relative_capp_lr, fileName);
                        break;
                    case "btnLoadCAP_LR":
                        fileName = GetFileName(PluggersRes.settings_temp_relative_cap_lr, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.settings_temp_relative_cap_lr, fileName);
                        break;
                    case "btnLoadCP_LR":
                        fileName = GetFileName(PluggersRes.settings_temp_relative_cp_lr, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.settings_temp_relative_cp_lr, fileName);
                        break;
                    case "btnLoadCKPA_P":
                        fileName = GetFileName(PluggersRes.settings_temp_relative_ckpa_p, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.settings_temp_relative_ckpa_p, fileName);
                        break;
                    case "btnLoadCPA_P":
                        fileName = GetFileName(PluggersRes.settings_temp_relative_cpa_p, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.settings_temp_relative_cpa_p, fileName);
                        break;
                    case "btnLoadCCCKA_P":
                        fileName = GetFileName(PluggersRes.settings_temp_relative_cccka_p, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.settings_temp_relative_cccka_p, fileName);
                        break;
                    case "btnLoadCCKA_P":
                        fileName = GetFileName(PluggersRes.settings_temp_relative_ccka_p, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.settings_temp_relative_ccka_p, fileName);
                        break;
                    case "btnLoadCKA_MUT_K_LR":
                        fileName = GetFileName(PluggersRes.settings_temp_relative_cka_mut_k_lr, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.settings_temp_relative_cka_mut_k_lr, fileName);
                        break;
                    case "btnLoadCKA_MUT_A_LR":
                        fileName = GetFileName(PluggersRes.settings_temp_relative_cka_mut_a_lr, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.settings_temp_relative_cka_mut_a_lr, fileName);
                        break;
                    case "btnLoadCAA_MUT_LR":
                        fileName = GetFileName(PluggersRes.settings_temp_relative_caa_mut_lr, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.settings_temp_relative_caa_mut_lr, fileName);
                        break;
                    case "btnLoadCAA_LR":
                        fileName = GetFileName(PluggersRes.settings_temp_relative_caa_lr, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.settings_temp_relative_caa_lr, fileName);
                        break;
                    case "btnLoadCAA_P":
                        fileName = GetFileName(PluggersRes.settings_temp_relative_caa_p, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.settings_temp_relative_caa_p, fileName);
                        break;
                    case "btnLoadCCCA_LR":
                        fileName = GetFileName(PluggersRes.settings_temp_relative_ccca_lr, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.settings_temp_relative_ccca_lr, fileName);
                        break;
                    case "btnLoadCCA_LR":
                        fileName = GetFileName(PluggersRes.settings_temp_relative_cca_lr, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.settings_temp_relative_cca_lr, fileName);
                        break;
                    case "btnLoadCA_MUT_LR":
                        fileName = GetFileName(PluggersRes.settings_temp_relative_ca_mut_lr, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.settings_temp_relative_ca_mut_lr, fileName);
                        break;
                    case "btnLoadCA_P":
                        fileName = GetFileName(PluggersRes.settings_temp_relative_ca_p, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.settings_temp_relative_ca_p, fileName);
                        break;
                    case "btnLoadCA_LR":
                        fileName = GetFileName(PluggersRes.report_ca_lr, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.report_ca_lr, fileName);
                        break;
                    case "btnLoad_CA_MUT":
                        fileName = GetFileName(PluggersRes.report_ca_mutation, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.report_ca_mutation, fileName);
                        break;
                    case "btnLoad_CAA_MUT":
                        fileName = GetFileName(PluggersRes.report_caa_mut, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.report_caa_mut, fileName);
                        break;
                    case "btnLoad_CKA_MUT":
                        fileName = GetFileName(PluggersRes.report_cka_mut, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.report_cka_mut, fileName);
                        break;
                    case "btnLoad_CKA_MUT1":
                        fileName = GetFileName(PluggersRes.report_cka_mut1, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.report_cka_mut1, fileName);
                        break;
                    case "btnLoad_CCA_LR":
                        fileName = GetFileName(PluggersRes.report_cca_lr, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.report_cca_lr, fileName);
                        break;
                    case "btnLoad_CCCA_LR":
                        fileName = GetFileName(PluggersRes.report_ccca_lr, Common.Settings.FILE_WORD);
                        SaveWordToDb(PluggersRes.report_ccca_lr, fileName);
                        break;

 

                    case "btnLoadDirW":
                        fileName = GetFileName(Common.Res.ProfileWindow_DirectIdentification, Common.Settings.FILE_WORD);
                        SaveWordToDb(cs.Settings.ToWord(NC.direct), fileName);
                        break;
                    case "btnLoadDirE":
                        fileName = GetFileName(Common.Res.ProfileWindow_DirectIdentification, Common.Settings.FILE_EXCEL);
                        SaveExcelToDb(cs.Settings.ToExcel(NC.direct), fileName);
                        break;
                    case "btnLoadGeneW":
                        fileName = GetFileName(Common.Res.GeneTable_Title, Common.Settings.FILE_WORD);
                        SaveWordToDb(cs.Settings.ToWord(NC.genetable), fileName);
                        break;
                    case "btnLoadGeneE":
                        fileName = GetFileName(Common.Res.GeneTable_Title, Common.Settings.FILE_EXCEL);
                        SaveExcelToDb(cs.Settings.ToExcel(NC.genetable), fileName);
                        break;
                    case "btnLoad_CH_1S_PR_W":
                        fileName = GetFileName(Common.Res.CognationPresenter_MethodOneParent, Common.Settings.FILE_WORD);
                        SaveWordToDb(cs.Settings.ToWord(NC.cognition_s), fileName);
                        break;
                    case "btnLoad_CH_1S_PR_E":
                        fileName = GetFileName(Common.Res.CognationPresenter_MethodOneParent, Common.Settings.FILE_EXCEL);
                        SaveExcelToDb(cs.Settings.ToExcel(NC.cognition_s), fileName);
                        break;
                    case "btnLoad_2S_PR_W":
                        fileName = GetFileName(Common.Res.CognationPresenter_MethodTwoTwoProspective, Common.Settings.FILE_WORD);
                        SaveWordToDb(cs.Settings.ToWord(NC.cognition_ss), fileName);
                        break;
                    case "btnLoad_2S_PR_E":
                        fileName = GetFileName(Common.Res.CognationPresenter_MethodTwoTwoProspective, Common.Settings.FILE_EXCEL);
                        SaveExcelToDb(cs.Settings.ToExcel(NC.cognition_ss), fileName);
                        break;
                    case "btnLoad_1KN_1S_PR_W":
                        fileName = GetFileName(Common.Res.CognationPresenter_MethodOneKnownPresumed, Common.Settings.FILE_WORD);
                        SaveWordToDb(cs.Settings.ToWord(NC.cognition_ks), fileName);
                        break;
                    case "btnLoad_1KN_1S_PR_E":
                        fileName = GetFileName(Common.Res.CognationPresenter_MethodOneKnownPresumed, Common.Settings.FILE_EXCEL);
                        SaveExcelToDb(cs.Settings.ToExcel(NC.cognition_ks), fileName);
                        break;
                    case "btnLoad_BL_2_S_W":
                        fileName = GetFileName(Common.Res.BlendWindow_Method1, Common.Settings.FILE_WORD);
                        SaveWordToDb(cs.Settings.ToWord(NC.blend_ss), fileName);
                        break;
                    case "btnLoad_BL_KN_S_W":
                        fileName = GetFileName(Common.Res.BlendWindow_Method2, Common.Settings.FILE_WORD);
                        SaveWordToDb(cs.Settings.ToWord(NC.blend_ks), fileName);
                        break;
                    case "btnLoad_BL_S_U_W":
                        fileName = GetFileName(Common.Res.BlendWindow_Method3, Common.Settings.FILE_WORD);
                        SaveWordToDb(cs.Settings.ToWord(NC.blend_su), fileName);
                        break;
                    case "btnLoad_BL_3S_W":
                        fileName = GetFileName(Common.Res.BlendWindow_Method4, Common.Settings.FILE_WORD);
                        SaveWordToDb(cs.Settings.ToWord(NC.blend_sss), fileName);
                        break;
                    case "btnLoad_BL_K_2S_W":
                        fileName = GetFileName(Common.Res.BlendWindow_Method5, Common.Settings.FILE_WORD);
                        SaveWordToDb(cs.Settings.ToWord(NC.blend_kss), fileName);
                        break;
                    case "btnLoad_BL_K_S_U_W":
                        fileName = GetFileName(Common.Res.BlendWindow_Method6, Common.Settings.FILE_WORD);
                        SaveWordToDb(cs.Settings.ToWord(NC.blend_ksu), fileName);
                        break;
                    case "btnLoad_BL_S_2U_W":
                        fileName = GetFileName(Common.Res.BlendWindow_Method7, Common.Settings.FILE_WORD);
                        SaveWordToDb(cs.Settings.ToWord(NC.blend_suu), fileName);
                        break;
                    case "btnLoad_BL_2S_U_W":
                        fileName = GetFileName(Common.Res.BlendWindow_Method8, Common.Settings.FILE_WORD);
                        SaveWordToDb(cs.Settings.ToWord(NC.blend_ssu), fileName);
                        break;
                    case "btnLoad_ikl":
                        fileName = GetFileName(Common.Res.TemplateIKL, Common.Settings.FILE_EXCEL);
                        SaveExcelToDb(cs.Settings.ToExcel(NC.template_ikl), fileName);
                        break;
                    case "btnLoad_ik2":
                        fileName = GetFileName(Common.Res.TemplateIK2, Common.Settings.FILE_EXCEL);
                        SaveExcelToDb(cs.Settings.ToExcel(NC.template_ik2), fileName);
                        break;
                    case "btnLoad_dnk":
                        fileName = GetFileName(Common.Res.TemplateDNK, Common.Settings.FILE_EXCEL);
                        SaveExcelToDb(cs.Settings.ToExcel(NC.template_dnk), fileName);
                        break;
                    default:
                        break;
                }
            }));
        /// <summary>
        /// Просмотр шаблона отчета сохраненного в базе данных
        /// </summary>
        private mvvm.AllwaysExecCommand<string> _ShowReportCommand;
        public mvvm.AllwaysExecCommand<string> ShowReportCommand => _ShowReportCommand ?? (_ShowReportCommand = new mvvm.AllwaysExecCommand<string>(
            name =>
            {
                System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor;
                try
                {
                    switch (name)
                    {
                        case "btnShowKAA_LR":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.settings_temp_blend_kaa_lr);
                            break;
                        case "btnShowCCCAA_P":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.settings_temp_relative_cccaa_p);
                            break;
                        case "btnShowCCAA_P":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.settings_temp_relative_ccaa_p);
                            break;
                        case "btnShowCCCA_P":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.settings_temp_relative_ccca_p);
                            break;
                        case "btnShowCCA_P":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.settings_temp_relative_cca_p);
                            break;
                        case "btnShowCAA_PP":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.settings_temp_relative_caa_pp);
                            break;
                        case "btnShowCAP_PP":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.settings_temp_relative_ca_pp);
                            break;
                        case "btnShowDirPPW":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.settings_temp_relative_d_pp);
                            break;
                        case "btnShowPP_E":
                            new ReportTemplates().ShowExcelReportEx(PluggersRes.settings_temp_relative_d_pp);
                            break;
                        case "btnShowDirLRW":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.settings_temp_relative_d_lr);
                            break;
                        case "btnShowDNA":
                            new ReportTemplates().ShowExcelReportEx(PluggersRes.settings_temp_card_dna);
                            break;
                        case "btnShowIK2":
                            new ReportTemplates().ShowExcelReportEx(PluggersRes.settings_temp_card_ik2);
                            break;
                        case "btnShowIKL":
                            new ReportTemplates().ShowExcelReportEx(PluggersRes.settings_temp_card_ikl);
                            break;
                        case "btnShowAAU_LR":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.settings_temp_blend_aau_lr);
                            break;
                        case "btnShowAUU_LR":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.settings_temp_blend_auu_lr);
                            break;
                        case "btnShowKAU_LR":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.settings_temp_blend_kau_lr);
                            break;
                        case "btnShowKAA_P":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.settings_temp_blend_kaa_p);
                            break;
                        case "btnShowAAA_P":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.settings_temp_blend_aaa_p);
                            break;
                        case "btnShowAU_LR":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.settings_temp_blend_au_lr);
                            break;
                        case "btnShowKA_LR":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.settings_temp_blend_ka_lr);
                            break;
                        case "btnShowKA_P":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.settings_temp_blend_ka_p);
                            break;
                        case "btnShowAA_LR":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.settings_temp_blend_aa_lr);
                            break;
                        case "btnShowAA_P":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.settings_temp_blend_aa_p);
                            break;
                        case "btnShowCAS_LR":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.settings_temp_relative_cas_lr);
                            break;
                        case "btnShowCSS_LR":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.settings_temp_relative_css_lr);
                            break;
                        case "btnShowCS_LR":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.settings_temp_relative_cs_lr);
                            break;
                        case "btnShowCPP_LR":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.settings_temp_relative_cpp_lr);
                            break;
                        case "btnShowCAPP_LR":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.settings_temp_relative_capp_lr);
                            break;
                        case "btnShowCAP_LR":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.settings_temp_relative_cap_lr);
                            break;
                        case "btnShowCKA_P_LR":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.settings_temp_relative_cp_lr);
                            break;
                        case "btnShowCKPA_P":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.settings_temp_relative_ckpa_p);
                            break;
                        case "btnShowCPA_P":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.settings_temp_relative_cpa_p);
                            break;
                        case "btnShowCCCKA_P":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.settings_temp_relative_cccka_p);
                            break;
                        case "btnShowCCKA_P":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.settings_temp_relative_ccka_p);
                            break;
                        case "btnShowCKA_MUT_K_LR":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.settings_temp_relative_cka_mut_k_lr);
                            break;
                        case "btnShowCKA_MUT_A_LR":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.settings_temp_relative_cka_mut_a_lr);
                            break;
                        case "btnShowCAA_MUT_LR":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.settings_temp_relative_caa_mut_lr);
                            break;
                        case "btnShowCAA_LR":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.settings_temp_relative_caa_lr);
                            break;
                        case "btnShowCAA_P":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.settings_temp_relative_caa_p);
                            break;
                        case "btnShowCCCA_LR":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.settings_temp_relative_ccca_lr);
                            break;
                        case "btnShowCCA_LR":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.settings_temp_relative_cca_lr);
                            break;
                        case "btnShowCA_MUT_LR":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.settings_temp_relative_ca_mut_lr);
                            break;
                        case "btnShowCA_P":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.settings_temp_relative_ca_p);
                            break;
                        case "btnShowCA_LR":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.report_ca_lr);
                            break;
                        case "btnShow_CA_MUT":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.report_ca_mutation);
                            break;
                        case "btnShow_CAA_MUT":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.report_caa_mut);
                            break;
                        case "btnShow_CKA_MUT":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.report_cka_mut);
                            break;
                        case "btnShow_CKA_MUT1":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.report_cka_mut1);
                            break;
                        case "btnShow_CCA_LR":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.report_cca_lr);
                            break;
                        case "btnShow_CCCA_LR":
                            new ReportTemplates().ShowWordReportEx(PluggersRes.report_ccca_lr);
                            break;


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
        private string GetFileName(string title, string filter)
        {
            Dialog = new OpenFileDialogVM
            {
                Title = title,
                Filter = filter,
                Multiselect = false
            };

            if (Dialog is OpenFileDialogVM dlg && dlg.Result == true)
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

        #endregion

        private mvvm.AllwaysExecCommand<TabControl> _HelpCommand;
        public mvvm.AllwaysExecCommand<TabControl> HelpCommand => _HelpCommand ?? (_HelpCommand = new mvvm.AllwaysExecCommand<TabControl>(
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

        public override void OnNext(hco.SysMessageInfo value)
        {
            switch (value.MessageType)
            {
                case hco.MessageType.ActivateAdmin:
                    ActivateAdminInterface(value);
                    break;
                case hco.MessageType.ActivateModerator:
                    ActivateModeratorInterface(value);
                    break;
                default:
                    break;
            }
        }


        private void ActivateAdminInterface(hco.SysMessageInfo value)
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
        private void ActivateModeratorInterface(hco.SysMessageInfo value)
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
