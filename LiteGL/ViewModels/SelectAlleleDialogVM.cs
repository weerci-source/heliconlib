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
using System.Windows.Input;
using LIteGL.Core.Ordinary;
using MegaC.Reports;
using LiteGL.Core.Extensions;
using LiteGL.Converters;
using WpfExtensions = LiteGL.Core.Extensions.WpfExtensions;

namespace LiteGL.ViewModels
{
    public class SelectAlleleDialogVM : BaseVM
    {
        private Locus _Locus;
        
        private List<Allele> _CheckedList = new List<Allele>();

        public SelectAlleleDialogVM(Locus locus, bool flag) : base()
        {
            _Locus = locus;
            // Get all allelies of the locus
            Allelies = new ObservableCollection<Allele>( Fb.Locus.LoadAllele(locus.Id).AlleleOrder());

            foreach (Allele allele in Allelies)
                allele.SetValue(WpfExtensions.IsCheckedProperty, locus.Allelies.Contains(allele, new AlleleNameComparer()));
        }

        #region Command

        public ObservableCollection<Allele> Allelies { get; set; }

        /// <summary>
        /// Составление отчета и вывод его в Excel
        /// </summary>
        private ActionCommand<object> _ToExcelCommand;
        public ActionCommand<object> ToExcelCommand => _ToExcelCommand ?? (_ToExcelCommand = new ActionCommand<object>(this,
            obj =>
            {
                //new ReportTemplates().GeneTableToExcel(_CheckedList.ToArray());
                //OkCommand.Execute(null);
            },
            obj => true));

        /// <summary>
        /// Составление отчета и вывод его в Excel
        /// </summary>
        private ActionCommand<object> _ToWordCommand;
        public ActionCommand<object> ToWordCommand => _ToWordCommand ?? (_ToWordCommand = new ActionCommand<object>(this,
            obj =>
            {
                //new ReportTemplates().GeneTableToWord(_CheckedList.ToArray());
                //OkCommand.Execute(null);
            },
            obj => true));

        /// <summary>
        /// Проверка возможности вывода данных в отчет
        /// </summary>
        private AllwaysExecCommand<CheckedProfile> _CheckItemCommand;
        public AllwaysExecCommand<CheckedProfile> CheckItemCommand =>
            _CheckItemCommand ?? (_CheckItemCommand = new AllwaysExecCommand<CheckedProfile>(
            cp =>
            {
                //if (cp.IsChecked)
                //    _CheckedList.Add(cp);
                //else
                //    _CheckedList.Remove(cp);

                //IsEnabled = Allelies.Any(n => (bool)n.GetValue(WpfExtensions.IsCheckedProperty));
            }, this));

        /// <summary>
        /// Для всех генотипов устнавливает состояние выбран
        /// </summary>
        private ActionCommand<object> _CheckAllCommand;
        public ActionCommand<object> CheckAllCommand =>
            _CheckAllCommand ?? (_CheckAllCommand = new ActionCommand<object>(this,
            obj =>
            {
                //Allelies.ToList().ForEach(n => n.SetValue(WpfExtensions.IsCheckedProperty, true));
                //IsEnabled = true;
            },
            obj => true));

        /// <summary>
        /// Для всех генотипов устанавливает состояние checkbox в false
        /// </summary>
        private ActionCommand<object> _UncheckAllCommand;
        public ActionCommand<object> UncheckAllCommand =>
            _UncheckAllCommand ?? (_UncheckAllCommand = new ActionCommand<object>(this,
            obj =>
            {

            },
            obj => true
        ));

        /// <summary>
        /// Выбранные генотипы становятся не выбранными и наоборот
        /// </summary>
        private ActionCommand<object> _ReverseCommand;
        public ActionCommand<object> ReverseCommand =>
            _ReverseCommand ?? (_ReverseCommand = new ActionCommand<object>(this,
            obj =>
            {

            },
            obj => true
            ));


        #endregion       
    }
}
