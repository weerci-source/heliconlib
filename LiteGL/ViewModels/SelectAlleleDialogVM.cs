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

        private HashSet<string> _Hash = new HashSet<string>();
  
        public SelectAlleleDialogVM(Locus locus, bool withHandleAddAllele) : base()
        {
            Locus = locus;
            IsHandleVisible = withHandleAddAllele? Visibility.Visible: Visibility.Collapsed;

            // Get all allelies of the locus
            Allelies = new ObservableCollection<Allele>( Fb.Locus.LoadAllele(locus.Id).AlleleOrder());

            foreach (Allele allele in Allelies)
                if (locus.Allelies.Contains(allele, new AlleleNameComparer()))
                {
                    allele.SetValue(WpfExtensions.IsCheckedProperty, true);
                    _Hash.Add(allele.Name);
                }
                
        }

        #region Properties

        public Locus Locus { get; set; }

        public ObservableCollection<Allele> Allelies { get; set; }

        public Visibility IsHandleVisible { get; set; }

        #endregion

        #region Command



        #endregion

        public void CheckEnabled()
        {
            IsEnabled = !_Hash.SetEquals(Allelies.Where(n=>(bool)n.GetValue(WpfExtensions.IsCheckedProperty)).Select(n=>n.Name));
        }

        
    }
}
