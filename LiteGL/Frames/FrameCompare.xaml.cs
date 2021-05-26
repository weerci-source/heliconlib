using System.Collections;
using System.Windows;
using System.Windows.Controls;

namespace LiteGL.Frames
{
    /// <summary>
    /// Interaction logic for FrameCompare.xaml
    /// </summary>
    public partial class FrameCompare : UserControl
    {
        public FrameCompare()
        {
            InitializeComponent();
        }

        public IEnumerable ItemsSource
        {
            get { return (IEnumerable)GetValue(ItemsSourceProperty); }
            set { SetValue(ItemsSourceProperty, value); }
        }

        public static readonly DependencyProperty ItemsSourceProperty =
            DependencyProperty.Register("ItemsSource", typeof(IEnumerable),
                typeof(FrameCompare), new PropertyMetadata(null));
    }
}
