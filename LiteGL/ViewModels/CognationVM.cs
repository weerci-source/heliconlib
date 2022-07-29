using LIteGL.Core.MVVM;
using LiteGL.CommonSet;
using LiteGL.Model;
using LiteGL.Research;
using MegaC.Reports;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using System.Windows.Forms;

namespace LiteGL.ViewModels
{
    public class CognationVM : BaseVM
    {
        public List<Profile> _Profiles;
        public CognationVM(IEnumerable<Profile> profiles)
        {
            // Очищаем предыдущие расчеты            
            GridCognition.Items.Clear();

            _Profiles = profiles.ToList();
            PresenterView = new ListCollectionView(GridCognition.Items);

            ShowReasonVisibility = CognationPresenter.ShowReason ? Visibility.Visible : Visibility.Hidden;
            ShowReasonText = CognationPresenter.Reason;

            ChildrenView = _Profiles;
        }

        #region Properties

        /// <summary>
        /// Список детей
        /// </summary>
        private List<Profile> _ChildrenView;
        public List<Profile> ChildrenView { get => _ChildrenView; set { _ChildrenView = value; OnPropertyChanged("ChildrenView"); } }
        private Profile _CurrentChild;
        public Profile CurrentChild { get => _CurrentChild; set { _CurrentChild = value; OnPropertyChanged("CurrentChild"); } }

        /// <summary>
        /// Первый родитель
        /// </summary>
        private List<Profile> _FirstParentView;
        public List<Profile> FirstParentView { get => _FirstParentView; set { _FirstParentView = value; OnPropertyChanged("FirstParentView"); } }
        private Profile _CurrentFirstParent { get; set; }
        public Profile CurrentFirstParent { get => _CurrentFirstParent; set { _CurrentFirstParent = value; OnPropertyChanged("CurrentFirstParent"); } }
        private bool _FirstParentEnabled = false;
        public bool FirstParentEnabled { get => _FirstParentEnabled; set { _FirstParentEnabled = value; OnPropertyChanged("FirstParentEnabled"); } }

        /// <summary>
        /// Второй родитель
        /// </summary>
        private List<Profile> _SecondParentView;
        public List<Profile> SecondParentView { get => _SecondParentView; set { _SecondParentView = value; OnPropertyChanged("SecondParentView"); } }
        private Profile _CurrentSecondParent { get; set; }
        public Profile CurrentSecondParent { get => _CurrentSecondParent; set { _CurrentSecondParent = value; OnPropertyChanged("CurrentSecondParent"); } }
        private bool _SecondParentEnabled = false;
        public bool SecondParentEnabled { get => _SecondParentEnabled; set { _SecondParentEnabled = value; OnPropertyChanged("SecondParentEnabled"); } }
        public ICollectionView PresenterView { get; }

        /// <summary>
        /// Если первый родитель известный родитель, возвращает true
        /// </summary>
        private bool _IsKnown = false;
        public bool IsKnown { get => _IsKnown; set { _IsKnown = value; OnPropertyChanged("IsKnown"); } }

        /// <summary>
        /// Видимость галочки для выбора известного родителя
        /// </summary>
        private bool _IsKnownEnabled = false;
        public bool IsKnownEnabled { get => _IsKnownEnabled; set { _IsKnownEnabled = value; OnPropertyChanged("IsKnownEnabled"); } }

        /// <summary>
        /// Ширина столбца, отображающего второго родителя
        /// </summary>
        private bool _SecondParentV = false;
        public bool SecondParentV { get => _SecondParentV; set { _SecondParentV = value; OnPropertyChanged("SecondParentV"); } }

        /// <summary>
        /// Ширина столбца, отображающего первого родителя
        /// </summary>
        private bool _FirstParentV = false;
        public bool FirstParentV { get => _FirstParentV; set { _FirstParentV = value; OnPropertyChanged("FirstParentV"); } }

        /// <summary>
        /// Ширина столбца отображающего формулу для обратной гипотезы
        /// </summary>
        private bool _ReverseFV = false;
        public bool ReverseFV { get => _ReverseFV; set { _ReverseFV = value; OnPropertyChanged("ReverseFV"); } }

        /// <summary>
        /// Ширина столбца отображающего результаты для обратной гипотезы
        /// </summary>
        private bool _ReverseRV = false;
        public bool ReverseRV { get => _ReverseRV; set { _ReverseRV = value; OnPropertyChanged("ReverseRV"); } }

        /// <summary>
        /// Определяет видимость кнопки удаления выбора первого родителя
        /// </summary>
        private bool _ClearFirstParentEnabled = false;
        public bool ClearFirstParentEnabled { get => _ClearFirstParentEnabled; set { _ClearFirstParentEnabled = value; OnPropertyChanged("ClearFirstParentEnabled"); } }

        /// <summary>
        /// Определяет видимость кнопки удаления выбора второго родителя
        /// </summary>
        private bool _ClearSecondParentEnabled = false;
        public bool ClearSecondParentEnabled { get => _ClearSecondParentEnabled; set { _ClearSecondParentEnabled = value; OnPropertyChanged("ClearSecondParentEnabled"); } }

        /// <summary>
        /// Наименование метода расчета родства
        /// </summary>
        private string _MethodText;
        public string MethodText { get => _MethodText; set { _MethodText = value; OnPropertyChanged("MethodText"); } }

        /// <summary>
        /// Методы расчета
        /// </summary>
        public IList<ResearchMethod> ResearchMethod { get; } = new List<ResearchMethod>()
        {
            new ResearchMethod{ Method = Method.DIRECT, Name = Common.Res.ResearchMethod_Direct },
            new ResearchMethod{ Method = Method.LIKELI, Name = Common.Res.ResearchMethod_Likelihood}
        };

        /// <summary>
        /// Определяет видимость элемента содержащего причину отказа от расчета
        /// </summary>
        private Visibility _ShowReasonVisibility = Visibility.Hidden;
        public Visibility ShowReasonVisibility { get => _ShowReasonVisibility; set { _ShowReasonVisibility = value; OnPropertyChanged("ShowReasonVisibility"); } }

        /// <summary>
        /// Текст причины, в следствие которой расчет не был произведен
        /// </summary>
        private string _ShowReasonText;
        public string ShowReasonText { get => _ShowReasonText; set { _ShowReasonText = value; OnPropertyChanged("ShowReasonText"); } }

        /// <summary>
        /// Определяет видимость кнопки открытия формы сравнения для профилей, в которых есть не совпавшие локусы
        /// </summary>
        private Visibility _ShowExcludedLocuses = Visibility.Hidden;
        public Visibility ShowExcludedLocuses { get => _ShowExcludedLocuses; set { _ShowExcludedLocuses = value; OnPropertyChanged("ShowExcludedLocuses"); } }

        /// <summary>
        /// Список исключенных локусов
        /// </summary>
        private string _ExcludedLocusesList;
        public string ExcludedLocusesList { get => _ExcludedLocusesList; set { _ExcludedLocusesList = value; OnPropertyChanged("ExcludedLocusesList"); } }

        #endregion

        #region Command

        private AllwaysExecCommand<object> _OpenCompareProfileCommand;
        public AllwaysExecCommand<object> OpenCompareProfileCommand => _OpenCompareProfileCommand ?? (_OpenCompareProfileCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                List<Profile> list = new List<Profile>()
                {
                    CurrentChild ?? CurrentChild,
                };
                if (CurrentChild == null)
                    list.Add(CurrentChild);
                if (CurrentFirstParent != null)
                    list.Add(CurrentFirstParent);
                if (CurrentSecondParent != null)
                    list.Add(CurrentSecondParent);

                CompareVM compareVM = new CompareVM(false)
                {
                    Caption = Common.Res.MainWindow_Compare,
                    Profiles = new ObservableCollection<Profile>(list)
                };
                compareVM.SelectProfile(list);
                Dialog = compareVM;
            }));

        /// <summary>
        /// Первый родитель помечается как известный или как предполагаемый
        /// </summary>
        private AllwaysExecCommand<object> _CheckKnown;
        public AllwaysExecCommand<object> CheckKnown => _CheckKnown ?? (_CheckKnown = new AllwaysExecCommand<object>(
            obj =>
            {
                IsKnown = (bool)obj;

                CognationPresenter.Build(CurrentChild, CurrentFirstParent, CurrentSecondParent, IsKnown);
                RefreshPresenter();
                GridCognition.Refresh(PresenterView);
            }));

        /// <summary>
        /// Вызывается при выборе профиля из списка профилей ребенка
        /// </summary>
        private AllwaysExecCommand<object> _SelectedChild;
        public AllwaysExecCommand<object> SelectedChild => _SelectedChild ?? (_SelectedChild = new AllwaysExecCommand<object>(
            obj =>
            {
                CurrentChild = (Profile)obj;
                if (CurrentChild != null)
                {
                    CurrentFirstParent = CurrentSecondParent = null;
                    SecondParentView = FirstParentView = _ChildrenView.Where(n => n.Name != CurrentChild.Name).ToList();
                    setEnabledComboBox();

                    CognationPresenter.Build(CurrentChild, null);
                    RefreshPresenter();
                    GridCognition.Refresh(PresenterView);
                }
            }));

        /// <summary>
        /// Вызывается при выборе профиля из списка профилей первого родителя
        /// </summary>
        private AllwaysExecCommand<object> _SelectedFirstParent;
        public AllwaysExecCommand<object> SelectedFirstParent => _SelectedFirstParent ?? (_SelectedFirstParent = new AllwaysExecCommand<object>(
            obj =>
            {
                CurrentFirstParent = (Profile)obj;
                if (CurrentFirstParent != null)
                {
                    CurrentSecondParent = null;
                    SecondParentView = FirstParentView.Where(n => n.Name != CurrentFirstParent.Name).ToList();
                    setEnabledComboBox();

                    CognationPresenter.Build(CurrentChild, CurrentFirstParent, null, IsKnown);
                    RefreshPresenter();
                    GridCognition.Refresh(PresenterView);
                }
            }));

        /// <summary>
        /// Вызывается при выборе профиля из списка профилей первого родителя
        /// </summary>
        private AllwaysExecCommand<object> _SelectedSecondParent;
        public AllwaysExecCommand<object> SelectedSecondParent => _SelectedSecondParent ?? (_SelectedSecondParent = new AllwaysExecCommand<object>(
            obj =>
            {
                CurrentSecondParent = (Profile)obj;
                if (CurrentSecondParent != null)
                {
                    setEnabledComboBox();

                    CognationPresenter.Build(CurrentChild, CurrentFirstParent, CurrentSecondParent, IsKnown);
                    RefreshPresenter();
                    GridCognition.Refresh(PresenterView);
                }

            }));

        /// <summary>
        /// Удаление первого выбранного родителя
        /// </summary>
        private AllwaysExecCommand<object> _ClearFirstParentCommand;
        public AllwaysExecCommand<object> ClearFirstParentCommand => _ClearFirstParentCommand ?? (_ClearFirstParentCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                CurrentFirstParent = null;
                CurrentSecondParent = null;
                setEnabledComboBox();

                CognationPresenter.Build(CurrentChild, CurrentFirstParent, null, IsKnown);
                RefreshPresenter();
                GridCognition.Refresh(PresenterView);
            }));

        /// <summary>
        /// Удаление второго выбранного родителя
        /// </summary>
        private AllwaysExecCommand<object> _ClearSecondParentCommand;
        public AllwaysExecCommand<object> ClearSecondParentCommand => _ClearSecondParentCommand ?? (_ClearSecondParentCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                CurrentSecondParent = null;
                setEnabledComboBox();

                CognationPresenter.Build(CurrentChild, CurrentFirstParent, CurrentSecondParent, IsKnown);
                RefreshPresenter();
                GridCognition.Refresh(PresenterView);
            }));

        /// <summary>
        /// Вывод отчета в Excel
        /// </summary>
        private ActionCommand<object> _ToExcelCommand;
        public ActionCommand<object> ToExcelCommand => _ToExcelCommand ?? (_ToExcelCommand = new ActionCommand<object>(this,
            obj =>
            {
                new ReportTemplates().RecognationToExcel(CognationPresenter.Presenter, CognationPresenter.Method);
            }, obj => !PresenterView.IsEmpty));

        /// <summary>
        /// Выгрузка отчета в Word
        /// </summary>
        private ActionCommand<object> _ToWordCommand;
        public ActionCommand<object> ToWordCommand => _ToWordCommand ?? (_ToWordCommand = new ActionCommand<object>(this,
            obj =>
            {
                new ReportTemplates().RecognationToWord(CognationPresenter.Presenter, CognationPresenter.Method);
            }, obj => !PresenterView.IsEmpty));

        /// <summary>
        /// Получение справки о форме расчета смесей
        /// </summary>
        private AllwaysExecCommand<object> helpCommand;
        public AllwaysExecCommand<object> HelpCommand => helpCommand ?? (helpCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                Help.ShowHelp(null, Common.Help.File, HelpNavigator.Topic, Common.Help.Cognation);
            }));

        #endregion

        #region Helper

        private void setEnabledComboBox()
        {
            bool b1 = CurrentChild == null;
            bool b2 = CurrentFirstParent == null;
            bool b3 = CurrentSecondParent == null;

            FirstParentEnabled = !b1;
            FirstParentV = !b2;
            SecondParentEnabled = !(b1 || b2);
            SecondParentV = !b3;
            IsKnownEnabled = !b1 && !b2 && !b3;

            ClearFirstParentEnabled = !b2;
            ClearSecondParentEnabled = !b3;
        }

        private void RefreshPresenter()
        {
            switch (CognationPresenter.Method)
            {
                case NC.direct:
                    MethodText = $"{Common.Res.ProfileWindow_DirectIdentification}";
                    ReverseFV = ReverseRV = false;
                    break;
                case NC.cognition_s:
                    MethodText = $"{Common.Res.CognationPresenter_MethodOneParent}";
                    ReverseFV = ReverseRV = true;
                    break;
                case NC.cognition_ss:
                    MethodText = $"{Common.Res.CognationPresenter_MethodTwoTwoProspective}";
                    break;
                case NC.cognition_ks:
                    MethodText = $"{Common.Res.CognationPresenter_MethodOneKnownPresumed}";
                    break;
                default:
                    break;
            }

            ShowReasonVisibility = CognationPresenter.ShowReason ? Visibility.Visible : Visibility.Hidden;
            ShowReasonText = CognationPresenter.Reason;

            ShowExcludedLocuses = CognationPresenter.IsExcludeLocus ? Visibility.Visible : Visibility.Hidden;
            ExcludedLocusesList = CognationPresenter.ExcludedLocuses;

        }

        #endregion
    }
}

