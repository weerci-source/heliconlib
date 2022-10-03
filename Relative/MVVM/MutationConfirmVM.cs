using LIteGL.Core.MVVM;
using LiteGL.Compute;
using LiteGL.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Relative.MVVM
{
    public class MutationConfirmVM : BaseVM
    {
        private ComputeTable _ComputeTable;

        public MutationConfirmVM(ComputeTable ct, IComputeMethod method)
        {
            _ComputeTable = ct;
            CurrentMethod = method;
            IsEnabled = true;
        }

        /// <summary>
        /// Список строк содержащих мутированные локусы
        /// </summary>
        public IEnumerable<ComputeRow> Mutations => _ComputeTable.Mutants;

        public IComputeMethod CurrentMethod { get; set; }

        /// <summary>
        /// Флаг, показывающий, что несовпавшие аллели в локусе следует рассматривать как мутацию
        /// </summary>
        public bool IsMutation { get; set; } = true;

        private AllwaysExecCommand<object> _IsMutationCommand;
        public AllwaysExecCommand<object> IsMutationCommand => _IsMutationCommand ?? (_IsMutationCommand = new AllwaysExecCommand<object>(
            i =>
            {
                IsMutation = Convert.ToInt32(i) == 1;
            }, this));
    }
}
