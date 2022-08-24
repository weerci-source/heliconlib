using LiteGL.Model;
using LiteGL.ViewModels;
using LIteGL.Core.MVVM;
using LIteGL.Core.Win;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace LiteGL.Frames
{
    /// <summary>
    /// Interaction logic for FrameProfile.xaml
    /// </summary>
    public partial class FrameProfile : FrameControl
    {
        public FrameProfile(Profile profile)
        {
            InitializeComponent();
            this.DataContext = new FrameProfileVM(profile);
        }

        private void HandleDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is FrameProfileVM lm)
            {
                int idx = lvLocuses.SelectedIndex;
                lm.EditProfileCommand.Execute(lvLocuses.SelectedItem);
                lvLocuses.SelectedIndex = idx;
            }
        }

        private void btnEditProfile_Click(object sender, RoutedEventArgs e)
        {
            HandleDoubleClick(null, null);
        }
    }
}
