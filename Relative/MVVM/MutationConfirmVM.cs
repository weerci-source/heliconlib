using HLibCore.MVVM;
using LiteGL.Compute;
using LiteGL.Model;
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

        public IEnumerable<ComputeRow> Mutations => _ComputeTable.Mutants.OrderBy(n=>n.Locus, new SortLocusesLinq());

    }

    public class MutationLocus
    {
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
