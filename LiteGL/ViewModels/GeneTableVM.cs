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
        private RelayCommand _ToExcelCommand;
        public RelayCommand ToExcelCommand => _ToExcelCommand ?? (_ToExcelCommand = new RelayCommand(
            obj =>
            {
                new ReportTemplates().GeneTableToExcel(_CheckedList.ToArray());
                OkCommand.Execute(null);
            }, obj => IsEnabled));

        /// <summary>
        /// Составление отчета и вывод его в Excel
        /// </summary>
        private RelayCommand _ToWordCommand;
        public RelayCommand ToWordCommand => _ToWordCommand ?? (_ToWordCommand = new RelayCommand(
            obj =>
            {
                new ReportTemplates().GeneTableToWord(_CheckedList.ToArray());
                OkCommand.Execute(null);
            }, obj => IsEnabled));

        /// <summary>
        /// Проверка возможности вывода данных в отчет
        /// </summary>
        private RelayCommand _CheckItemCommand;
        public RelayCommand CheckItemCommand => _CheckItemCommand ?? (_CheckItemCommand = new RelayCommand(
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
        private RelayCommand _CheckAllCommand;
        public RelayCommand CheckAllCommand => _CheckAllCommand ?? (_CheckAllCommand = new RelayCommand(
            obj =>
            {
                Profiles.ToList().ForEach(n => n.IsChecked = true);
                IsEnabled = true;
            }, obj => Profiles.Any(n => !n.IsChecked)
            ));

        /// <summary>
        /// Для всех генотипов устанавливает состояние checkbox в false
        /// </summary>
        private RelayCommand _UncheckAllCommand;
        public RelayCommand UncheckAllCommand => _UncheckAllCommand ?? (_UncheckAllCommand = new RelayCommand(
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
        private RelayCommand _ReverseCommand;
        public RelayCommand ReverseCommand => _ReverseCommand ?? (_ReverseCommand = new RelayCommand(
            obj =>
            {
                Profiles.ToList().ForEach(n => n.IsChecked = !n.IsChecked);
                IsEnabled = Profiles.Any(n => n.IsChecked);
            }, obj => Profiles.Count() > 0
            ));


        private RelayCommand _HelpCommand;
        public RelayCommand HelpCommand => _HelpCommand ?? (_HelpCommand = new RelayCommand(
            obj =>
            {
                System.Windows.Forms.Help.ShowHelp(null, Common.Help.File, HelpNavigator.Topic, Common.Help.Gen);
            }));


        #endregion

    }
}
