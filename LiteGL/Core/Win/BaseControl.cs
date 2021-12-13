using HLibCore.MVVM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace HLibCore.Win
{
    public class BaseControl : UserControl
    {
        /// <summary>
        /// String for call help system
        /// </summary>
        public string Help { get; set; }
        public virtual void InteractionExecute(InteractionMsg interactionMsg){ }
    }
}
