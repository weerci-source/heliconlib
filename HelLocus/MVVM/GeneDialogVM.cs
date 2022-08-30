using LiteGL.Model;
using LIteGL.Core.MVVM;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace HelLocus.MVVM
{
    public class GeneDialogVM : BaseVM
    {
       
        public ICollectionView Other { get; private set; }

        public GeneDialogVM()
        {
            Other = new ListCollectionView(Population.Load());
            Other.SortDescriptions.Add(new SortDescription("Name", ListSortDirection.Ascending));
        }

        private string _Name;
        public string Name { get => _Name; set { _Name = value; IsEnabled = _Name.Length > 0; OnPropertyChanged("Name"); } }

    }
}
