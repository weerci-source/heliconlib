using LIteGL.Core.Win;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace LIteGL.Core.MVVM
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
            if (d is BaseControl baseControl && e.NewValue is InteractionMsg interaction)
            {
                baseControl.InteractionExecute(interaction);
            }

        }

    }
}
