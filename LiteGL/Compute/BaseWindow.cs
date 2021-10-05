using System.Windows;

namespace LiteGL.Compute
{
    public class BaseWindow : Window
    {
        public virtual void InteractionExecute(InteractionMsg interactionMsg) { }
    }
}
