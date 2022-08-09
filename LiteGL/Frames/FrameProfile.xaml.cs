using LiteGL.Model;
using LiteGL.ViewModels;
using LIteGL.Core.MVVM;
using LIteGL.Core.Win;
using System.Collections.ObjectModel;
using System.Windows.Controls;
using System.Windows.Input;

namespace LiteGL.Frames
{
    /// <summary>
    /// Interaction logic for FrameProfile.xaml
    /// </summary>
    public partial class FrameProfile : FrameControl
    {
        public FrameProfile(Profile profile, BaseVM dialog)
        {
            InitializeComponent();
            this.DataContext = new FrameProfileVM(profile, dialog);
        }

        private void HandleDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is FrameProfileVM lm)
                lm.EditProfileCommand.Execute(null);
        }
    }
}
