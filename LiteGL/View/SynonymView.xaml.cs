using LiteGL.CommonSet;
using LiteGL.ViewModels;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace LiteGL.View
{
    /// <summary>
    /// Interaction logic for SynonymView.xaml
    /// </summary>
    public partial class SynonymView : Window
    {
        private readonly FixList synonymFl;

        public SynonymView()
        {
            InitializeComponent();
            synonymFl = new FixList(lvSynonyms, lvSynonyms.SelectedItem, Dispatcher);
        }

        private void list_KeyUp(object sender, KeyEventArgs e)
        {
            if (sender is Control ctrl && DataContext is SynonymVM lvm && e.Key == Key.Delete && ctrl.Name == "lvSynonyms")
            {
                lvm.DeleteSynonymCommand.Execute(lvSynonyms.SelectedItems);
                synonymFl.ReBound(lvSynonyms.SelectedItem);
            }
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is SynonymVM svm)
            {
                svm.DeleteSynonymCommand.Execute(lvSynonyms.SelectedItems);
                synonymFl.ReBound(lvSynonyms.SelectedItem);
            }
        }

        private void lvSynonyms_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            btnDelete.IsEnabled = lvSynonyms.SelectedItem != null;
        }
    }

}
