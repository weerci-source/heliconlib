using LIteGL.Core.MVVM;
using System.Windows;

namespace LiteGL.Core
{
    public static class InteractionBehavior
    {
        public static readonly DependencyProperty InteractionModelProperty = DependencyProperty.RegisterAttached(
            "InteractionModel",
            typeof(InteractionMsg),
            typeof(InteractionBehavior),
            new PropertyMetadata(null, OnInteractionChange));

        public static void SetInteractionModel(DependencyObject source, InteractionMsg value)
        {
            source.SetValue(InteractionModelProperty, value);
        }

        public static InteractionMsg GetInteractionModel(DependencyObject source)
        {
            return (InteractionMsg)source.GetValue(InteractionModelProperty);
        }


        private static void OnInteractionChange(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is BaseWindow baseWindow && e.NewValue is InteractionMsg interaction)
            {
                baseWindow.InteractionExecute(interaction);
            }

        }

    }
}
