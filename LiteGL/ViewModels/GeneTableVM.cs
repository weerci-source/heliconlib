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
    public class GeneTableVM : CustomDialogVM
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
        private AllwaysExecCommand _ToExcelCommand;
        public AllwaysExecCommand ToExcelCommand => _ToExcelCommand ?? (_ToExcelCommand = new AllwaysExecCommand(
            obj =>
            {
                new ReportTemplates().GeneTableToExcel(_CheckedList.ToArray());
                OkCommand.Execute(null);
            }, obj => IsEnabled));

        /// <summary>
        /// Составление отчета и вывод его в Excel
        /// </summary>
        private AllwaysExecCommand _ToWordCommand;
        public AllwaysExecCommand ToWordCommand => _ToWordCommand ?? (_ToWordCommand = new AllwaysExecCommand(
            obj =>
            {
                new ReportTemplates().GeneTableToWord(_CheckedList.ToArray());
                OkCommand.Execute(null);
            }, obj => IsEnabled));

        /// <summary>
        /// Проверка возможности вывода данных в отчет
        /// </summary>
        private AllwaysExecCommand _CheckItemCommand;
        public AllwaysExecCommand CheckItemCommand => _CheckItemCommand ?? (_CheckItemCommand = new AllwaysExecCommand(
            obj =>
            {
                CheckedProfile cp = (CheckedProfile)obj;

                if (cp.IsChecked)
                    _CheckedList.Add(cp);
                else
                    _CheckedList.Remove(cp);

                IsEnabled = Profiles.Any(n => n.IsChecked);
            }));

        /// <summary>
        /// Для всех генотипов устнавливает состояние выбран
        /// </summary>
        private AllwaysExecCommand _CheckAllCommand;
        public AllwaysExecCommand CheckAllCommand => _CheckAllCommand ?? (_CheckAllCommand = new AllwaysExecCommand(
            obj =>
            {
                Profiles.ToList().ForEach(n => n.IsChecked = true);
                IsEnabled = true;
            }, obj => Profiles.Any(n => !n.IsChecked)
            ));

        /// <summary>
        /// Для всех генотипов устанавливает состояние checkbox в false
        /// </summary>
        private AllwaysExecCommand _UncheckAllCommand;
        public AllwaysExecCommand UncheckAllCommand => _UncheckAllCommand ?? (_UncheckAllCommand = new AllwaysExecCommand(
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
        private AllwaysExecCommand _ReverseCommand;
        public AllwaysExecCommand ReverseCommand => _ReverseCommand ?? (_ReverseCommand = new AllwaysExecCommand(
            obj =>
            {
                Profiles.ToList().ForEach(n => n.IsChecked = !n.IsChecked);
                IsEnabled = Profiles.Any(n => n.IsChecked);
            }, obj => Profiles.Count() > 0
            ));


        private AllwaysExecCommand _HelpCommand;
        public AllwaysExecCommand HelpCommand => _HelpCommand ?? (_HelpCommand = new AllwaysExecCommand(
            obj =>
            {
                System.Windows.Forms.Help.ShowHelp(null, Common.Help.File, HelpNavigator.Topic, Common.Help.Gen);
            }));


        #endregion

    }
}
