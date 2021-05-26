using LiteGL.Model;
using LiteGL.ViewModels;
using System.Collections.ObjectModel;
using System.Windows.Controls;
using System.Windows.Input;

namespace LiteGL.Frames
{
    /// <summary>
    /// Interaction logic for FrameProfile.xaml
    /// </summary>
    public partial class FrameProfile : UserControl
    {
        public FrameProfile(Profile profile, ObservableCollection<IDialogViewModel> dialogs)
        {
            InitializeComponent();
            this.DataContext = new FrameProfileVM(profile, dialogs);
        }

        private void HandleDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is FrameProfileVM lm)
                lm.EditProfileCommand.Execute(null);
        }
    }
}
