using LIteGL.Core.MVVM;
using System.Windows.Controls;

namespace LIteGL.Core.Win
{
    public class BaseControl : UserControl
    {
        /// <summary>
        /// String for call help system
        /// </summary>
        public string Help { get; set; }
        public virtual void InteractionExecute(InteractionMsg interactionMsg) { }
    }
}
