using LiteGL.Model;
using LiteGL.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiteGL.Compute
{
    public class BlendVM : CustomDialogVM
    {
        private IEnumerable<Profile> _Profiles;

        public BlendVM(IEnumerable<Profile> profiles, IEnumerable<IComputeMethod> computeMethods) : base(true)
        {
            // Профили для расчета копируются
            _Profiles = profiles.Select(n => new Profile(n));

            Methods = computeMethods;
        }

        #region Properties

        public IEnumerable<IComputeMethod> Methods { get; private set; }

        #endregion
    }
}
