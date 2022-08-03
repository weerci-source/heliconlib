using LIteGL.Core.MVVM;
using LiteGL.CommonSet;
using LiteGL.Model;
using MegaC.Reports;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Forms;

namespace LiteGL.ViewModels
{
    public class GeneTableVM : BaseVM
    {
        public GeneTableVM(IEnumerable<Profile> profiles, bool isModal = true) : base(isModal)
        {
            _Profiles = new ObservableCollection<CheckedProfile>(profiles.Select(n => new CheckedProfile(n)));
        }

        private List<CheckedProfile> _CheckedList = new List<CheckedProfile>();

        /// <summary>
        /// Полный список аллелей возможных для выбранного локуса
        /// </summary>
        private ObservableCollection<CheckedProfile> _Profiles;
        public ObservableCollection<CheckedProfile> Profiles
        {
            get => _Profiles;
            set { _Profiles = value; OnPropertyChanged("Profiles"); }
        }

        public bool IsEnabled { get; private set; }

        #region Command

        /// <summary>
        /// Составление отчета и вывод его в Excel
        /// </summary>
        private ActionCommand<object> _ToExcelCommand;
        public ActionCommand<object> ToExcelCommand => 
            _ToExcelCommand ?? (_ToExcelCommand = new ActionCommand<object>(this,
            obj =>
            {
                new ReportTemplates().GeneTableToExcel(_CheckedList.ToArray());
                OkCommand.Execute(null);
            }, obj => IsEnabled));

        /// <summary>
        /// Составление отчета и вывод его в Excel
        /// </summary>
        private ActionCommand<object> _ToWordCommand;
        public ActionCommand<object> ToWordCommand => 
            _ToWordCommand ?? (_ToWordCommand = new ActionCommand<object>(this,
            obj =>
            {
                new ReportTemplates().GeneTableToWord(_CheckedList.ToArray());
                OkCommand.Execute(null);
            }, obj => IsEnabled));

        /// <summary>
        /// Проверка возможности вывода данных в отчет
        /// </summary>
        private AllwaysExecCommand<CheckedProfile> _CheckItemCommand;
        public AllwaysExecCommand<CheckedProfile> CheckItemCommand => 
            _CheckItemCommand ?? (_CheckItemCommand = new AllwaysExecCommand<CheckedProfile>(
            cp =>
            {
                if (cp.IsChecked)
                    _CheckedList.Add(cp);
                else
                    _CheckedList.Remove(cp);

                IsEnabled = Profiles.Any(n => n.IsChecked);
            }));

        /// <summary>
        /// Для всех генотипов устнавливает состояние выбран
        /// </summary>
        private ActionCommand<object> _CheckAllCommand;
        public ActionCommand<object> CheckAllCommand => 
            _CheckAllCommand ?? (_CheckAllCommand = new ActionCommand<object>(this,
            obj =>
            {
                Profiles.ToList().ForEach(n => n.IsChecked = true);
                IsEnabled = true;
            }, obj => Profiles.Any(n => !n.IsChecked)
            ));

        /// <summary>
        /// Для всех генотипов устанавливает состояние checkbox в false
        /// </summary>
        private ActionCommand<object> _UncheckAllCommand;
        public ActionCommand<object> UncheckAllCommand => 
            _UncheckAllCommand ?? (_UncheckAllCommand = new ActionCommand<object>(this,
            obj =>
            {
                Profiles.ToList().ForEach(n => n.IsChecked = false);
                IsEnabled = false;
            },
            obj => Profiles.Any(n => n.IsChecked)
        ));

        /// <summary>
        /// Выбранные генотипы становятся не выбранными и наоборот
        /// </summary>
        private ActionCommand<object> _ReverseCommand;
        public ActionCommand<object> ReverseCommand => 
            _ReverseCommand ?? (_ReverseCommand = new ActionCommand<object>(this,
            obj =>
            {
                Profiles.ToList().ForEach(n => n.IsChecked = !n.IsChecked);
                IsEnabled = Profiles.Any(n => n.IsChecked);
            }, 
            obj => Profiles.Count() > 0
            ));


        private AllwaysExecCommand<object> _HelpCommand;
        public AllwaysExecCommand<object> HelpCommand => 
            _HelpCommand ?? (_HelpCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                System.Windows.Forms.Help.ShowHelp(null, Common.Help.File, HelpNavigator.Topic, Common.Help.Gen);
            }));


        #endregion

    }
}
