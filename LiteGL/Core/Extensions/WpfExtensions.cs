using LiteGL.Model;
using LIteGL.Core.MVVM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace LiteGL.Core.Extensions
{
    public static class WpfExtensions
    {
        #region Search for an element by its type up the element tree
        /// <summary>
        /// Search for an element by its type up the element tree
        /// </summary>
        /// <typeparam name="T">Type of element</typeparam>
        /// <param name="child">The element that the search starts with</param>
        /// <returns>If the element is found - return it, else - return null</returns>
        public static T FindParentOfType<T>(this DependencyObject child) where T : DependencyObject
        {
            DependencyObject parentDepObj = child;
            do
            {
                parentDepObj = VisualTreeHelper.GetParent(parentDepObj);
                T parent = parentDepObj as T;
                if (parent != null) return parent;
            }
            while (parentDepObj != null);
            return null;
        }

        #endregion

        #region The button is close button
        /// <summary>
        /// The button is close button
        /// </summary>
        public static readonly DependencyProperty IsCloseButtonProperty = DependencyProperty.RegisterAttached(
            "IsCloseButton",
            typeof(bool),
            typeof(WpfExtensions),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender)
        );

        public static void SetIsCloseButton(UIElement element, bool value)
        {
            element.SetValue(IsCloseButtonProperty, value);
        }
        public static bool GetIsCloseButton(UIElement element)
        {
            return (bool)element.GetValue(IsCloseButtonProperty);
        }
        #endregion

        #region The element IsEditItem

        public static readonly DependencyProperty IsEditItemProperty = DependencyProperty.RegisterAttached(
            "IsEditItem",
            typeof(bool),
            typeof(WpfExtensions),
            new FrameworkPropertyMetadata(false)
        );

        public static void SetIsEditItem(UIElement element, bool value)
        {
            element.SetValue(IsEditItemProperty, value);
        }
        public static bool GetIsEditItem(UIElement element)
        {
            return (bool)element.GetValue(IsEditItemProperty);
        }
        #endregion

        #region Is mutation property 
        public static readonly DependencyProperty IsMutationProperty = DependencyProperty.RegisterAttached(
            "IsMutation",
            typeof(bool),
            typeof(WpfExtensions),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender)
        );

        public static void SetIsMutation(UIElement element, bool value)
        {
            element.SetValue(IsMutationProperty, value);
        }
        public static bool GetIsMutation(UIElement element)
        {
            return (bool)element.GetValue(IsMutationProperty);
        }
        #endregion

        #region Is min or max button
        /// <summary>
        /// Is min or max button
        /// </summary>
        public static readonly DependencyProperty IsMinMaxButtonProperty = DependencyProperty.RegisterAttached(
            "IsMinMaxButton",
            typeof(bool),
            typeof(WpfExtensions),
            new FrameworkPropertyMetadata(false)
        );
        public static void SetIsMinMaxButton(UIElement element, bool value)
        {
            element.SetValue(IsMinMaxButtonProperty, value);
        }
        public static bool GetIsMinMaxButton(UIElement element)
        {
            return (bool)element.GetValue(IsMinMaxButtonProperty);
        }
        #endregion

        #region With and Height parent windows
        /// <summary>
        /// Extension for setting the width of the parent window
        /// </summary>
        public static readonly DependencyProperty WithParentProperty = DependencyProperty.RegisterAttached(
            "WithParent",
            typeof(int),
            typeof(WpfExtensions),
            new FrameworkPropertyMetadata(800)
            );

        public static void SetWithParent(UIElement element, int value)
        {
            element.SetValue(WithParentProperty, value);
        }
        public static int GetWithParent(UIElement element)
        {
            return (int)element.GetValue(WithParentProperty);
        }

        /// <summary>
        /// Extension for setting the height of the parent window
        /// </summary>
        public static readonly DependencyProperty HeightParentProperty = DependencyProperty.RegisterAttached(
            "HeightParent",
            typeof(int),
            typeof(WpfExtensions),
            new FrameworkPropertyMetadata(600)
            );

        public static void SetHeightParent(UIElement element, int value)
        {
            element.SetValue(HeightParentProperty, value);
        }
        public static int GetHeightParent(UIElement element)
        {
            return (int)element.GetValue(HeightParentProperty);
        }

        #endregion

        #region Add to Locus link to Profile
        public static readonly DependencyProperty LinkToProfileProperty = DependencyProperty.RegisterAttached(
            "LinkToProfile",
            typeof(Profile),
            typeof(WpfExtensions),
            new FrameworkPropertyMetadata(null)
            );

        public static void SetLinkToProfile(UIElement element, int value)
        {
            element.SetValue(LinkToProfileProperty, value);
        }
        public static Profile GetLinkToProfile(UIElement element)
        {
            return element.GetValue(LinkToProfileProperty) as Profile;
        }
        #endregion

        #region IsCheckedProperty

        public static readonly DependencyProperty IsCheckedProperty = DependencyProperty.RegisterAttached(
            "IsChecked",
            typeof(bool),
            typeof(WpfExtensions),
            new FrameworkPropertyMetadata(false)
            );

        public static void SetIsChecked(UIElement element, bool value)
        {
            element.SetValue(IsCheckedProperty, value);
        }
        public static bool GetIsChecked(UIElement element)
        {
            return (bool)element.GetValue(IsCheckedProperty);
        }
        #endregion

    }
}
