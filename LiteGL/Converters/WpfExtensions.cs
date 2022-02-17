using LiteGL.Compute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace LiteGL.Converters
{
    public static class WpfExtensions
    {
        public static readonly DependencyProperty MethodProperty = DependencyProperty.RegisterAttached(
            "Method",
            typeof(IComputeMethod),
            typeof(WpfExtensions),
            new FrameworkPropertyMetadata()
        );
        public static void SetMethod(UIElement element, IComputeMethod value)
        {
            element.SetValue(MethodProperty, value);
        }
        public static IComputeMethod GetMethod(UIElement element)
        {
            return (IComputeMethod)element.GetValue(MethodProperty);
        }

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

        /// <summary>
        /// An extension for the allele class showing that the allele is at the locus of the blend
        /// </summary>
        public static readonly DependencyProperty IsMatchedAlleleProperty = DependencyProperty.RegisterAttached(
            "IsMatchedAllele",
            typeof(bool),
            typeof(WpfExtensions),
            new FrameworkPropertyMetadata(false)
        );
        public static void SetIsMatchedAllele(UIElement element, bool value)
        {
            element.SetValue(IsMatchedAlleleProperty, value);
        }
        public static bool GetIsMatchedAllele(UIElement element)
        {
            return (bool)element.GetValue(IsMatchedAlleleProperty);
        }

        /// <summary>
        /// Locus extension showing that the mutation frequency for the locus is entered manually, and its own
        /// </summary>
        public static readonly DependencyProperty IsOwnMutantProperty = DependencyProperty.RegisterAttached(
            "IsOwnMutant",
            typeof(bool),
            typeof(WpfExtensions),
            new FrameworkPropertyMetadata(false)
        );
        public static void SetIsOwnMutant(UIElement element, bool value)
        {
            element.SetValue(IsMatchedAlleleProperty, value);
        }
        public static bool GetIsOwnMutant(UIElement element)
        {
            return (bool)element.GetValue(IsMatchedAlleleProperty);
        }

        /// <summary>
        /// Если свойство возвращает значение false - то при расчете такой профиль нужно пропустить
        /// </summary>
        public static readonly DependencyProperty IsCalcProfileProperty = DependencyProperty.RegisterAttached(
            "IsCalcProfile",
            typeof(bool),
            typeof(WpfExtensions),
            new FrameworkPropertyMetadata(true)
        );
        public static void SetIsCalcProfile(UIElement element, bool value)
        {
            element.SetValue(IsMatchedAlleleProperty, value);
        }
        public static bool GetIsCalcProfile(UIElement element)
        {
            return (bool)element.GetValue(IsMatchedAlleleProperty);
        }
    }
}
