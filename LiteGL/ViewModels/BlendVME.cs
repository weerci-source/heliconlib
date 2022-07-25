using LIteGL.Core.MVVM;
using LiteGL.CommonSet;
using LiteGL.Model;
using LiteGL.Research;
using MegaC.Reports;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace LiteGL.ViewModels
{

    public class BlendVME : CustomDialogVM
    {
        private readonly List<Profile> _Profiles;
        public BlendVME(IEnumerable<Profile> profiles)
        {
            _Profiles = profiles.ToList();

            // Очищаем предыдущие расчеты            
            GridBlend.Items.Clear();
            
            PresenterView = new ListCollectionView(GridBlend.Items);

            BlendView = _Profiles;

            IsChecked = true;

            ShowReasonVisibility = Visibility.Visible;
            ShowReasonText = Common.Res.BlendWindow_Reason1;

        }

        #region Properties

        private bool _IsChecked;
        public bool IsChecked { get => _IsChecked; set { _IsChecked = value; OnPropertyChanged("IsChecked"); } }

        /// <summary>
        /// Определяет доступность методов сравнения для двух генотипов
        /// </summary>
        private bool _TwoMethodEnabled;
        public bool TwoMethodEnabled { get => _TwoMethodEnabled; set { _TwoMethodEnabled = value; OnPropertyChanged("TwoMethodEnabled"); } }

        /// <summary>
        /// Определяет доступность методов сравнения для трех генотипов
        /// </summary>
        private bool _ThreeMethodEnabled;
        public bool ThreeMethodEnabled { get => _ThreeMethodEnabled; set { _ThreeMethodEnabled = value; OnPropertyChanged("ThreeMethodEnabled"); } }

        /// <summary>
        /// Выбранный метод
        /// </summary>
        private NC _BlendResearch;
        public NC BlendResearch { get => _BlendResearch; set { _BlendResearch = value; OnPropertyChanged("BlendResearch"); } }

        /// <summary>
        /// Видимость второго лица
        /// </summary>
        private bool _SecondPersonV = false;
        public bool SecondPersonV { get => _SecondPersonV; set { _SecondPersonV = value; OnPropertyChanged("SecondPersonV"); } }

        /// <summary>
        /// Видимость третьего лица
        /// </summary>
        private bool _ThirdPersonV = false;
        public bool ThirdPersonV { get => _ThirdPersonV; set { _ThirdPersonV = value; OnPropertyChanged("ThirdPersonV"); } }

        /// <summary>
        /// Видимость столбца обратной гипотезы
        /// </summary>
        private bool _ReversHypV = false;
        public bool ReversHypV { get => _ReversHypV; set { _ReversHypV = value; OnPropertyChanged("ReversHypV"); } }

        /// <summary>
        /// Видимость столбца отношений гипотез
        /// </summary>
        private bool _LikeRatioV = false;
        public bool LikeRatioV { get => _LikeRatioV; set { _LikeRatioV = value; OnPropertyChanged("LikeRatioV"); } }

        public ICollectionView PresenterView { get; }

        /// <summary>
        /// Список смесей
        /// </summary>
        private List<Profile> _BlendView;
        public List<Profile> BlendView { get => _BlendView; set { _BlendView = value; OnPropertyChanged("BlendView"); } }
        private Profile _CurrentBlend;
        public Profile CurrentBlend { get => _CurrentBlend; set { _CurrentBlend = value; OnPropertyChanged("CurrentBlend"); } }

        /// <summary>
        /// Список для первого лица
        /// </summary>
        private List<Profile> _FirstView;
        public List<Profile> FirstView { get => _FirstView; set { _FirstView = value; OnPropertyChanged("FirstView"); } }
        private Profile _CurrentFirst;
        public Profile CurrentFirst { get => _CurrentFirst; set { _CurrentFirst = value; OnPropertyChanged("CurrentFirst"); } }

        /// <summary>
        /// Список для второго лица
        /// </summary>
        private List<Profile> _SecondView;
        public List<Profile> SecondView { get => _SecondView; set { _SecondView = value; OnPropertyChanged("SecondView"); } }
        private Profile _CurrentSecond;
        public Profile CurrentSecond { get => _CurrentSecond; set { _CurrentSecond = value; OnPropertyChanged("CurrentSecond"); } }

        /// <summary>
        /// Список третьего лица
        /// </summary>
        private List<Profile> _ThirdView;
        public List<Profile> ThirdView { get => _ThirdView; set { _ThirdView = value; OnPropertyChanged("ThirdView"); } }
        private Profile _CurrentThird;
        public Profile CurrentThird { get => _CurrentThird; set { _CurrentThird = value; OnPropertyChanged("CurrentThird"); } }
        private bool _IsSecondEnabled;
        public bool IsSecondEnabled { get => _IsSecondEnabled; set { _IsSecondEnabled = value; OnPropertyChanged("IsSecondEnabled"); } }
        private bool _IsThirdEnabled;
        public bool IsThirdEnabled { get => _IsThirdEnabled; set { _IsThirdEnabled = value; OnPropertyChanged("IsThirdEnabled"); } }

        private Visibility _ShowReasonVisibility = Visibility.Hidden;
        public Visibility ShowReasonVisibility { get => _ShowReasonVisibility; set { _ShowReasonVisibility = value; OnPropertyChanged("ShowReasonVisibility"); } }

        private string _ShowReasonText;
        public string ShowReasonText { get => _ShowReasonText; set { _ShowReasonText = value; OnPropertyChanged("ShowReasonText"); } }

        #endregion

        #region Command

        /// <summary>
        /// Возникает при выборе типа расчета
        /// </summary>
        private RelayCommand _SelectMethod;
        public RelayCommand SelectMethod => _SelectMethod ?? (_SelectMethod = new RelayCommand(
            obj =>
            {
                Mouse.OverrideCursor = Cursors.Wait;
                try
                {
                    if (obj is RadioButton rb)
                    {
                        switch (rb.Name)
                        {
                            case "rbP1P2":
                                BlendResearch = NC.blend_ss;
                                IsSecondEnabled = true;
                                SecondPersonV = true;
                                IsThirdEnabled = false;
                                ThirdPersonV = false;
                                CurrentThird = null;
                                ChangePerson();
                                break;
                            case "rbKnownP1":
                                BlendResearch = NC.blend_ks;
                                IsSecondEnabled = true;
                                SecondPersonV = true;
                                IsThirdEnabled = false;
                                ThirdPersonV = false;
                                CurrentThird = null;
                                ChangePerson();
                                break;
                            case "rbP1Unknown":
                                BlendResearch = NC.blend_su;
                                IsSecondEnabled = false;
                                SecondPersonV = false;
                                IsThirdEnabled = false;
                                ThirdPersonV = false;
                                CurrentSecond = null;
                                CurrentThird = null;
                                ChangePerson();
                                break;
                            case "rbP1P2P3":
                                BlendResearch = NC.blend_sss;
                                IsSecondEnabled = true;
                                SecondPersonV = true;
                                IsThirdEnabled = true;
                                ThirdPersonV = true;
                                break;
                            case "rbKnownP1P":
                                BlendResearch = NC.blend_kss;
                                IsSecondEnabled = true;
                                SecondPersonV = true;
                                IsThirdEnabled = true;
                                ThirdPersonV = true;
                                break;
                            case "rpKnownP1Unknown":
                                BlendResearch = NC.blend_ksu;
                                IsSecondEnabled = true;
                                SecondPersonV = true;
                                IsThirdEnabled = false;
                                ThirdPersonV = false;
                                CurrentThird = null;
                                break;
                            case "rpP1UnknownUnknown":
                                BlendResearch = NC.blend_suu;
                                IsSecondEnabled = false;
                                SecondPersonV = false;
                                IsThirdEnabled = false;
                                ThirdPersonV = false;
                                CurrentSecond = null;
                                CurrentThird = null;
                                break;
                            case "rpP1P1Unknown":
                                BlendResearch = NC.blend_ssu;
                                IsSecondEnabled = true;
                                SecondPersonV = true;
                                IsThirdEnabled = false;
                                ThirdPersonV = false;
                                CurrentThird = null;
                                break;
                            default:
                                break;
                        }
                    }
                    BlendPresenter.ReasonClear();

                    BlendPresenter.Build(BlendResearch, CurrentBlend, CurrentFirst, CurrentSecond, CurrentThird);

                    ShowReasonVisibility = BlendPresenter.ShowReason ? Visibility.Visible : Visibility.Hidden;
                    ShowReasonText = BlendPresenter.Reason;

                    GridBlend.Refresh(PresenterView);
                }
                finally
                {
                    Mouse.OverrideCursor = System.Windows.Input.Cursors.Arrow;
                }
            }));

        /// <summary>
        /// Возникает при выборе лица
        /// </summary>
        private RelayCommand _SelectPerson;
        public RelayCommand SelectPerson => _SelectPerson ?? (_SelectPerson = new RelayCommand(
            obj =>
            {
                Mouse.OverrideCursor = Cursors.Wait;
                try
                {

                    if (obj is ComboBox cmb && cmb.SelectedItem is Profile profile)
                    {
                        switch (cmb.Name)
                        {
                            case "cbBlend":
                                SelectedBlend(profile);
                                break;
                            case "cbFirst":
                                CurrentFirst = profile;
                                break;
                            case "cbSecond":
                                CurrentSecond = profile;
                                break;
                            case "cbThird":
                                CurrentThird = profile;
                                break;
                            default:
                                break;
                        }
                        ChangePerson();
                        BlendPresenter.ReasonClear();
                        CheckEnableMethod(CurrentBlend);

                        BlendPresenter.Build(BlendResearch, CurrentBlend, CurrentFirst, CurrentSecond, CurrentThird);
                        ShowReasonVisibility = BlendPresenter.ShowReason ? Visibility.Visible : Visibility.Hidden;
                        ShowReasonText = BlendPresenter.Reason;

                        GridBlend.Refresh(PresenterView);
                    }
                }
                finally
                {
                    Mouse.OverrideCursor = Cursors.Arrow;
                }

            }));

        /// <summary>
        /// Вывод отчета в Excel
        /// </summary>
        private RelayCommand _ToExcelCommand;
        public RelayCommand ToExcelCommand => _ToExcelCommand ?? (_ToExcelCommand = new RelayCommand(
            obj =>
            {
                new ReportTemplates().RecognationToExcel(CognationPresenter.Presenter, CognationPresenter.Method);
            }, obj => !PresenterView.IsEmpty));

        /// <summary>
        /// Выгрузка отчета в Word
        /// </summary>
        private RelayCommand _ToWordCommand;
        public RelayCommand ToWordCommand => _ToWordCommand ?? (_ToWordCommand = new RelayCommand(
            obj =>
            {
                new ReportTemplates().BlendToWord(BlendPresenter.Presenter, BlendPresenter.Method);
            }, obj => !PresenterView.IsEmpty));

        /// <summary>
        /// Получение справки о форме расчета смесей
        /// </summary>
        private RelayCommand helpCommand;
        public RelayCommand HelpCommand => helpCommand ?? (helpCommand = new RelayCommand(
            obj =>
            {
                System.Windows.Forms.Help.ShowHelp(null, Common.Help.File, System.Windows.Forms.HelpNavigator.Topic, Common.Help.Blend);
            }));

        #endregion

        #region Helper

        private void SelectedBlend(Profile profile)
        {
            CurrentBlend = profile;
            CurrentFirst = CurrentSecond = CurrentThird = null;
        }

        private void ChangePerson()
        {
            IEnumerable<Profile> fp = _BlendView;// _BlendView.Except(new Profile[] { CurrentBlend, CurrentFirst, CurrentSecond, CurrentThird });
            FirstView = _BlendView.Except(new Profile[] { CurrentBlend, CurrentSecond, CurrentThird }).ToList(); // CurrentFirst != null ? fp.Concat(new Profile[] { CurrentFirst }).ToList() : fp.ToList();
            SecondView = _BlendView.Except(new Profile[] { CurrentBlend, CurrentFirst, CurrentThird }).ToList(); //CurrentSecond != null ? fp.Concat(new Profile[] { CurrentSecond }).ToList() : fp.ToList();
            ThirdView = _BlendView.Except(new Profile[] { CurrentBlend, CurrentSecond, CurrentFirst }).ToList(); //CurrentThird != null ? fp.Concat(new Profile[] { CurrentThird }).ToList() : fp.ToList();
        }

        /// <summary>
        /// Проверяет доступность методов расчета для выбранного профиля
        /// </summary>
        /// <param name="profile"></param>
        private void CheckEnableMethod(Profile profile)
        {
            TwoMethodEnabled = true;// profile.CountPerson == CountPerson.Two;
            ThreeMethodEnabled = true;// profile.CountPerson == CountPerson.Three; 
        }

        #endregion
    }
}
