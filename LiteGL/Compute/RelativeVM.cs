using LiteGL.Model;
using LiteGL.ViewModels;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace LiteGL.Compute
{
    public class RelativeVM : CustomDialogVM
    {
        public RelativeVM(IEnumerable<Profile> profiles, ObservableCollection<IComputeMethod> computeMethods) : base(true)
        {
            ProfileList = new LinkList<Profile>(profiles);
            foreach (IComputeMethod item in computeMethods)
                item.Profiles.ToList().ForEach(n => n.Profile = null);
            Methods = computeMethods.OrderBy(n => n.Ord);
            ComputeTable = new ComputeTable(Methods.ElementAt(0));
        }

        #region Properties

        public LinkList<Profile> ProfileList { get; set; }

        /// <summary>
        /// List of methods available for calculation
        /// </summary>
        public IEnumerable<IComputeMethod> Methods { get; set; }

        private ComputeTable _ComputeTable;
        public ComputeTable ComputeTable { get => _ComputeTable; set { _ComputeTable = value; OnPropertyChanged("ComputeTable"); } }

        #endregion


    }
}
