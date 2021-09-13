using LiteGL.Model;
using LiteGL.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace LiteGL.Compute
{
    public class BlendVM : CustomDialogVM
    {

        public BlendVM(IEnumerable<Profile> profiles, IEnumerable<IComputeMethod> computeMethods) : base(true)
        {
            // Профили для расчета копируются
            //IEnumerable<Profile> _p = profiles.Select(n => new Profile(n));
            BlendView = new CollectionViewSource { Source = profiles.ToList() }.View as ListCollectionView;
            BlendView.CustomSort = new SortProfileView();

            Methods = computeMethods.OrderBy(n=>n.Ord);
        }

        #region Properties

        public ListCollectionView BlendView { get; set; }

        public IEnumerable<IComputeMethod> Methods { get; private set; }

        #endregion
    }
}
