using LIteGL.Core.MVVM;
using System.Windows;

namespace LiteGL.Core
{
    public class BaseWindow : Window
    {
        public virtual void InteractionExecute(InteractionMsg interactionMsg) { }
    }
}
