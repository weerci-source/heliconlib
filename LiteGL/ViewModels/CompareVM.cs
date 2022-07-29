using LIteGL.Core.MVVM;
using LiteGL.CommonSet;
using LiteGL.Handlers;
using LiteGL.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Data;
using static LiteGL.Handlers.BuilderComparer;

namespace LiteGL.ViewModels
{
    public class CompareVM : BaseVM, IObserverLg<MessageInfo>
    {
        public CompareVM(bool isModal = true) : base(isModal)
        {

            _PresenterView = CollectionViewSource.GetDefaultView(ComparePresenter);
            _PresenterView.SortDescriptions.Add(new SortDescription("AllowCalc", ListSortDirection.Descending));
            _PresenterView.SortDescriptions.Add(new SortDescription("Ord", ListSortDirection.Ascending));

        }

        private readonly BuilderComparer builderComparer = new BuilderComparer();
        public bool ColoredEqual = true;

        private IList<ComparePresenter> ComparePresenter { get; } = new ObservableCollection<BuilderComparer.ComparePresenter>();

        private readonly ICollectionView _PresenterView;
        public ICollectionView PresenterView => _PresenterView;

        private ObservableCollection<Profile> selectedProfile = new ObservableCollection<Profile>();
        public ObservableCollection<Profile> SelectedProfile { get => selectedProfile; set { selectedProfile = value; OnPropertyChanged("SelectedProfile"); } }

        #region Load comboboxes

        private ObservableCollection<Profile> profiles = new ObservableCollection<Profile>();
        public ObservableCollection<Profile> Profiles { get => profiles; set { profiles = value; OnPropertyChanged("Profiles"); } }

        private ObservableCollection<Profile> secondCollection;
        public ObservableCollection<Profile> SecondCollection
        {
            get => secondCollection;
            set { secondCollection = value; OnPropertyChanged("SecondCollection"); }
        }

        private ObservableCollection<Profile> thirdCollection;
        public ObservableCollection<Profile> ThirdCollection
        {
            get => thirdCollection;
            set { thirdCollection = value; OnPropertyChanged("ThirdCollection"); }
        }

        private ObservableCollection<Profile> forthCollection;
        public ObservableCollection<Profile> ForthCollection
        {
            get => forthCollection;
            set { forthCollection = value; OnPropertyChanged("ForthCollection"); }
        }

        private Profile selectedOne;
        public Profile SelectedOne
        {
            get => selectedOne;
            set
            {
                selectedOne = value;
                OnPropertyChanged("SelectedOne");
                changeVisible("SelectedOne");
                SelectedProfile.Add(value);
                builderComparer.Add(1, value);
                builderComparer.Build(ComparePresenter);
            }
        }

        private Profile selectedSecond;
        public Profile SelectedSecond
        {
            get => selectedSecond;
            set
            {
                selectedSecond = value;
                OnPropertyChanged("SelectedSecond");
                changeVisible("SelectedSecond");
                builderComparer.Add(2, value);
                builderComparer.Build(ComparePresenter);
            }
        }

        private Profile selectedThird;
        public Profile SelectedThird
        {
            get => selectedThird;
            set
            {
                selectedThird = value;
                OnPropertyChanged("SelectedThird");
                changeVisible("SelectedThird");
                builderComparer.Add(3, value);
                builderComparer.Build(ComparePresenter);
            }
        }

        private Profile selectedForth;
        public Profile SelectedForth
        {
            get => selectedForth;
            set
            {
                selectedForth = value;
                OnPropertyChanged("SelectedForth");
                builderComparer.Add(4, value);
                builderComparer.Build(ComparePresenter);
            }
        }

        private bool secondVisible;
        public bool SecondVisible
        {
            get => secondVisible;
            set
            {
                secondVisible = value;
                OnPropertyChanged("SecondVisible");
            }

        }

        private bool thirdVisible;
        public bool ThirdVisible
        {
            get => thirdVisible;
            set { thirdVisible = value; OnPropertyChanged("ThirdVisible"); }
        }

        private bool forthVisible;
        public bool ForthVisible
        {
            get => forthVisible; set { forthVisible = value; OnPropertyChanged("ForthVisible"); }
        }

        private void changeVisible(string v)
        {
            switch (v)
            {
                case "SelectedOne":
                    SecondVisible = SelectedOne != null;
                    if (SelectedOne != null)
                        SecondCollection = new ObservableCollection<Profile>(profiles.Where(n => n.Id != selectedOne.Id));
                    break;
                case "SelectedSecond":
                    ThirdVisible = selectedSecond != null;
                    if (selectedSecond != null)
                        ThirdCollection = new ObservableCollection<Profile>(secondCollection.Where(n => n.Id != selectedSecond.Id));
                    break;
                case "SelectedThird":
                    ForthVisible = selectedThird != null;
                    if (selectedThird != null)
                        ForthCollection = new ObservableCollection<Profile>(thirdCollection.Where(n => n.Id != selectedThird.Id));
                    break;
                default:
                    break;
            }
        }
        private bool getVisible(ComboBox cmb)
        {
            if (cmb == null)
                return false;

            switch (cmb.Name)
            {
                case "cmbOne":
                    if (SelectedOne == null)
                        builderComparer.Remove(new int[] { 1, 2, 3, 4 });
                    return SelectedOne != null; ;
                case "cmbSecond":
                    if (SelectedSecond == null)
                        builderComparer.Remove(new int[] { 2, 3, 4 });
                    return SelectedSecond != null;
                case "cmbThird":
                    if (SelectedThird == null)
                        builderComparer.Remove(new int[] { 3, 4 });
                    return SelectedThird != null;
                case "cmbForth":
                    if (SelectedForth == null)
                        builderComparer.Remove(new int[] { 4 });
                    return SelectedForth != null;
                default:
                    return false;
            }
        }

        #endregion

        #region Command

        private ActionCommand<ComboBox> clearCommand;
        public ActionCommand<ComboBox> ClearCommand => clearCommand ?? (clearCommand = new ActionCommand<ComboBox>(this,
            cmb =>
            {
                switch (cmb.Name)
                {
                    case "cmbOne":
                        SelectedOne = SelectedSecond;
                        SelectedSecond = SelectedThird;
                        SelectedThird = SelectedForth;
                        SelectedForth = null;
                        break;
                    case "cmbSecond":
                        SelectedSecond = SelectedThird;
                        SelectedThird = SelectedForth;
                        SelectedForth = null;
                        break;
                    case "cmbThird":
                        SelectedThird = SelectedForth;
                        SelectedForth = null;
                        break;
                    case "cmbForth":
                        SelectedForth = null;
                        break;
                    default:
                        break;
                }
            }, cmb => getVisible(cmb)
            ));

        private AllwaysExecCommand<bool> invertEqual;
        public AllwaysExecCommand<bool> InvertEqual => invertEqual ?? (invertEqual = new AllwaysExecCommand<bool>(
            flag =>
            {
                ColoredEqual = flag;
            }));

        /// <summary>
        /// Получение справки по форме сравнения
        /// </summary>
        private AllwaysExecCommand<object> helpCommand;
        public AllwaysExecCommand<object> HelpCommand => helpCommand ?? (helpCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                System.Windows.Forms.Help.ShowHelp(null, Common.Help.File, System.Windows.Forms.HelpNavigator.Topic, Common.Help.Compare);
            }));

        #endregion

        #region Helper

        public void SelectProfile(List<Profile> profiles)
        {
            if (profiles.Except(Profiles, new ProfileIdComparer()).Count() > 0)
                return;

            int cnt = profiles.Count();
            switch (cnt)
            {
                case 0:
                    return;
                case 1:
                    SelectedOne = profiles[0];
                    break;
                case 2:
                    SelectedOne = profiles[0];
                    SelectedSecond = profiles[1];
                    break;
                case 3:
                    SelectedOne = profiles[0];
                    SelectedSecond = profiles[1];
                    SelectedThird = profiles[2];
                    break;
                default:
                    SelectedOne = profiles[0];
                    SelectedSecond = profiles[1];
                    SelectedThird = profiles[2];
                    SelectedForth = profiles[3];
                    break;
            }
        }

        #endregion

        #region Observer

        public void OnNext(MessageInfo value)
        {
            switch (value.MessageType)
            {
                case MessageType.EditLocus:
                    editLocus(value);
                    break;
                case MessageType.DeleteLocus:
                    deleteLocus(value);
                    break;
                case MessageType.OrderLocus:
                    moveLocus(value);
                    break;
                case MessageType.EditAllele:
                    editAllele(value);
                    break;
                case MessageType.DeleteAllele:
                    deleteAllele(value);
                    break;
                default:
                    break;
            }
        }

        private void deleteAllele(MessageInfo value)
        {
            throw new NotImplementedException();
        }
        private void editAllele(MessageInfo value)
        {
            throw new NotImplementedException();
        }
        private void moveLocus(MessageInfo value)
        {
            throw new NotImplementedException();
        }
        private void deleteLocus(MessageInfo value)
        {
            Locus locus = (Locus)value.obj;
            if (locus is Locus l)
            {
                ComparePresenter cp = ComparePresenter.Where(n => n.Name == l.Name).FirstOrDefault();
                ComparePresenter.Remove(cp);
            }
        }
        private void editLocus(MessageInfo value)
        {
            Locus locus = (Locus)value.obj;
        }

        #endregion
    }
}
