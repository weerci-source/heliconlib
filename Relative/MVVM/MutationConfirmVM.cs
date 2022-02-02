using HLibCore.MVVM;
using LiteGL.Compute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Relative.MVVM
{
    public class MutationConfirmVM : BaseVM
    {
        private ComputeTable _ComputeTable;
        public MutationConfirmVM(ComputeTable ct)
        {
            _ComputeTable = ct;
        }
    }
}
