using LIteGL.Core.MVVM;
using LIteGL.Core.Ordinary;
using LIteGL.Core.Win;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace HelLocus.MVVM
{
    /// <summary>
    /// Логика взаимодействия для SynonymView.xaml
    /// </summary>
    public partial class SynonymView : BaseControl
    {
        private readonly FixList synonymFl;

        public SynonymView()
        {
            InitializeComponent();
            synonymFl = new FixList(lvSynonyms, lvSynonyms.SelectedItem, Dispatcher);
        }

        private int _MinPos;
        public override void InteractionExecute(InteractionMsg interactionMsg)
        {
            switch (interactionMsg.Name)
            {
                case "AddSynonymCommand":
                case "EditSynonymCommand":
                    lvSynonyms.ScrollIntoView(lvSynonyms.SelectedItem);
                    break;
                case "DeleteSynonymCommand":
                    if (_MinPos > 0)
                        lvSynonyms.Items.MoveCurrentToPosition(_MinPos - 1);
                    else
                        lvSynonyms.Items.MoveCurrentToFirst();

                    synonymFl.ReBound(lvSynonyms.SelectedItem);
                    lvSynonyms.ScrollIntoView(lvSynonyms.SelectedItem);
                    break;
                default:
                    break;
            }

        }

        private void Synonym_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (DataContext is SynonymVM svm)
            {
                svm.EditSynonymCommand.Execute(lvSynonyms.SelectedItem);
                lvSynonyms.ScrollIntoView(lvSynonyms.SelectedItem);
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is SynonymVM svm)
            {
                _MinPos = Routine.GetMinListViewPosition(lvSynonyms);
            }
        }

        private void lvSynonyms_KeyUp(object sender, KeyEventArgs e)
        {
            if (sender is Control ctrl && DataContext is SynonymVM lvm && e.Key == Key.Delete && ctrl.Name == "lvSynonyms")
            {
                _MinPos = Routine.GetMinListViewPosition(lvSynonyms);
                lvm.DeleteSynonymCommand.Execute(lvSynonyms.SelectedItems);
            }
        }

    }
}
