using System.Collections;
using System.Windows;
using System.Windows.Controls;

namespace LiteGL.Compute
{
    /// <summary>
    /// Логика взаимодействия для ComputeAlleleFrame.xaml
    /// </summary>
    public partial class ComputeAlleleFrame : UserControl
    {
        public ComputeAlleleFrame()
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
                typeof(ComputeAlleleFrame), new PropertyMetadata(null));

    }
}
