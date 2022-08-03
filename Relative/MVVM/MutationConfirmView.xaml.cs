using LIteGL.Core.Win;
using LiteGL.Compute;

namespace Relative.MVVM
{
    /// <summary>
    /// Логика взаимодействия для MutationConfirmView.xaml
    /// </summary>
    public partial class MutationConfirmView : BaseControl
    {
        public MutationConfirmView()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, System.Windows.RoutedEventArgs e)
        {
            if (this.DataContext is MutationConfirmVM dc)
            {
                gvcLocus.Width = 80;
                gvcZero.Width = dc.CurrentMethod.Fields[ComputeFields.Zero].Width;
                gvcFirst.Width = dc.CurrentMethod.Fields[ComputeFields.First].Width;
                gvcSecond.Width = dc.CurrentMethod.Fields[ComputeFields.Second].Width;
                gvcThird.Width = dc.CurrentMethod.Fields[ComputeFields.Third].Width;
                // gvcFourth.Width = dc.CurrentMethod.Fields[ComputeFields.Fourth].Width;
            }
        }
    }
}
