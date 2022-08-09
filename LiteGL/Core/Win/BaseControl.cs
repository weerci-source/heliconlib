using LIteGL.Core.MVVM;
using System.Windows.Controls;

namespace LIteGL.Core.Win
{
    public class BaseControl : UserControl
    {

        public BaseControl()
        {
            Loaded += BaseControl_Loaded;
        }

        private void BaseControl_Loaded(object sender, System.Windows.RoutedEventArgs e)
        {
            if (DataContext is BaseVM bvm)
            {
                bvm.RefreshCommand();
            }
        }

        /// <summary>
        /// String for call help system
        /// </summary>
        public string Help { get; set; }
        public virtual void InteractionExecute(InteractionMsg interactionMsg) { }
    }
}
