using HLibCore.Win;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace HLibCore.MVVM
{
    public static class MessageBehavior
    {
        public static readonly DependencyProperty MessageReceivedProperty = DependencyProperty.RegisterAttached(
            "MessageReceived",
            typeof(bool),
            typeof(MessageBehavior),
            new PropertyMetadata(false, OnMessageReceivedChange));

        private static void OnMessageReceivedChange(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if ((bool)e.NewValue == false)
                Common.UserMessage.CloseCurrentMessage();
            else
                Common.UserMessage.ShowCurrentMessages();
        }
        
        public static void SetMessageReceived(DependencyObject source, bool value)
        {
            source.SetValue(MessageReceivedProperty, value);
        }

        public static bool GetMessageReceived(DependencyObject source)
        {
            return (bool)source.GetValue(MessageReceivedProperty);
        }


    }
}
