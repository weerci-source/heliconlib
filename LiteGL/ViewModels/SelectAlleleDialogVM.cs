using LIteGL.Core.MVVM;
using LiteGL.CommonSet;
using LiteGL.Data;
using LiteGL.Handlers;
using LiteGL.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;

namespace LiteGL.ViewModels
{
    public class SelectAlleleDialogVM : CustomDialogVM, IObserverLg<MessageInfo>
    {

        #region Constructor

        public SelectAlleleDialogVM() { }
        public SelectAlleleDialogVM(Locus locus, bool withHandleAddAllele = false)
        {
            Locus = locus;
            IsHandleVisible = withHandleAddAllele ? Visibility.Visible : Visibility.Collapsed;

            _Allelies = LoadAlleles(locus);
            AlleliesView = new CollectionViewSource { Source = Allelies }.View as ListCollectionView;
            AlleliesView.SortDescriptions.Add(new SortDescription("Ord", ListSortDirection.Ascending));
        }

        private ObservableCollection<CheckedAllele> LoadAlleles(Locus locus)
        {
            Allelies = new ObservableCollection<CheckedAllele>(
                Fb.Locus.LoadAllele(locus.Id).Select(n => new CheckedAllele(n))
                .Union(locus.Allelies.Select(n => new CheckedAllele(n)), new CheckedAlleleNameComparer()));
            foreach (var allele in locus.Allelies)
            {
                var res = Allelies.Where(n => n.Name == allele.Name);
                if (res.Count() > 0)
                    res.First().IsChecked = true;
            }
            return Allelies;
        }

        #endregion

        private Visibility _IsHandleVisible;
        public Visibility IsHandleVisible
        {
            get => _IsHandleVisible;
            set { _IsHandleVisible = value; OnPropertyChanged("IsHandleVisible"); }
        }
        /// <summary>
        /// Полный список аллелей возможных для выбранного локуса
        /// </summary>
        private ObservableCollection<CheckedAllele> _Allelies;
        public ObservableCollection<CheckedAllele> Allelies
        {
            get => _Allelies;
            set { _Allelies = value; OnPropertyChanged("Allelies"); }
        }

        public ICollectionView AlleliesView { get; }

        /// <summary>
        /// Локус
        /// </summary>
        public Locus Locus { get; set; }

        /// <summary>
        /// Провряет есть ли выбранные аллели
        /// </summary>
        private bool _IsChecked;
        public bool IsChecked
        {
            get => _IsChecked;
            set
            {
                _IsChecked = value;
                OnPropertyChanged("IsChecked");
            }
        }

        /// <summary>
        /// Задает видимость кнопки Ok
        /// </summary>
        private bool _IsEnabled = false;
        public bool IsEnabled { get => _IsEnabled; set { _IsEnabled = value; OnPropertyChanged("IsEnabled"); } }

        private bool AllowSave => Allelies.Any(n => n.IsChecked == true);

        /// <summary>
        /// Получение справки о форме выбора аллелей
        /// </summary>
        private AllwaysExecCommand helpCommand;
        public AllwaysExecCommand HelpCommand => helpCommand ?? (helpCommand = new AllwaysExecCommand(
            obj =>
            {
                System.Windows.Forms.Help.ShowHelp(null, Common.Help.File, System.Windows.Forms.HelpNavigator.Topic, Common.Help.SelectAllele);
            }));

        private AllwaysExecCommand _AddTempAllele;
        public AllwaysExecCommand AddTempAllele => _AddTempAllele ?? (_AddTempAllele = new AllwaysExecCommand(
            obj =>
            {
                Dialogs.Add(new AlleleDialogVM
                {
                    Caption = Common.Res.LocusWindow_AlleleAdd,
                    IsEnabled = false,

                    OnOk = (sender) =>
                    {
                        Mouse.OverrideCursor = Cursors.Wait;
                        try
                        {
                            Allele allele = new Allele()
                            {
                                LocusId = Locus.Id,
                                Name = ((AlleleDialogVM)sender).AlleleName.Replace(',', '.'),
                                Freq = Convert.ToDouble(((AlleleDialogVM)sender).AlleleFreq.Replace('.', ','))
                            };
                            LocusHandler.Item.AddTempAllele(allele);

                            sender.Close();

                        }
                        finally
                        {
                            Mouse.OverrideCursor = Cursors.Arrow;
                        }
                    },

                    OnCancel = (sender) =>
                    {
                        sender.Close();
                    }
                });
            }));

        private AllwaysExecCommand _EditTempAllele;
        public AllwaysExecCommand EditTempAllele => _EditTempAllele ?? (_EditTempAllele = new AllwaysExecCommand(
            obj =>
            {
                CheckedAllele allele = obj as CheckedAllele;

                this.Dialogs.Add(new AlleleDialogVM
                {
                    Caption = Common.Res.LocusWindow_AlleleEdit,
                    AlleleName = allele.Name,
                    AlleleFreq = allele.Freq.ToString(),
                    IsEnabled = false,

                    OnOk = (sender) =>
                    {
                        Mouse.OverrideCursor = Cursors.Wait;
                        try
                        {
                            AlleleDialogVM avm = (AlleleDialogVM)sender;
                            string name = avm.AlleleName.Replace(',', '.');
                            double freq = Convert.ToDouble(avm.AlleleFreq.Replace('.', ','));

                            LocusHandler.Item.EditTempAllele(new CheckedAllele
                            {
                                Id = allele.Id,
                                Name = name,
                                Freq = freq,
                                LocusId = allele.LocusId,
                                IsChecked = allele.IsChecked,
                                Ord = allele.Ord
                            });

                            sender.Close();
                        }
                        finally
                        {
                            Mouse.OverrideCursor = Cursors.Arrow;
                        }
                    },

                    OnCancel = (sender) =>
                    {
                        sender.Close();
                    }
                });
            }));

        private AllwaysExecCommand _DeleteTempAllele;
        public AllwaysExecCommand DeleteTempAllele => _DeleteTempAllele ?? (_DeleteTempAllele = new AllwaysExecCommand(
            obj =>
            {
                IList<Allele> allele = (obj as IList<Object>).Cast<Allele>().ToList();
                LocusHandler.Item.DeleteTempAllele(allele);
            }));

        private AllwaysExecCommand _DeleteAllTempAllele;
        public AllwaysExecCommand DeleteAllTempAllele => _DeleteAllTempAllele ?? (_DeleteAllTempAllele = new AllwaysExecCommand(
            obj =>
            {
                if (Common.Settings.EnableConfirmAlleleDelete && IsHandleVisible == Visibility.Collapsed)
                {
                    if (new MessageBoxVM
                    {
                        Caption = Common.Res.LocusWindow_AlleleDelete,
                        Message = Common.Res.SettingsWindows_DeleteAllTempAllele,
                        Buttons = MessageBoxButton.YesNo,
                        Image = MessageBoxImage.Question
                    }
                        .Show(this.Dialogs) == MessageBoxResult.Yes)
                        LocusHandler.Item.DeleteAllTempAllele();

                }
                else
                    LocusHandler.Item.DeleteAllTempAllele();

            }));


        #region Observer
        public void OnNext(MessageInfo value)
        {
            switch (value.MessageType)
            {
                case MessageType.AddAllele:
                    addAllele(value);
                    break;
                case MessageType.EditAllele:
                    editAllele(value);
                    break;
                case MessageType.DeleteAllele:
                    deleteAllele(value);
                    break;
                case MessageType.DeleteAllTempAllele:
                    deleteAllTempAllele();
                    break;
                default:
                    break;
            }
        }
        private void addAllele(MessageInfo value)
        {
            CheckedAllele a = new CheckedAllele((Allele)value.obj);
            a.Id = -a.Id;
            _Allelies.Add(a);
            AlleliesView.MoveCurrentTo(a);
        }
        private void editAllele(MessageInfo value)
        {
            CheckedAllele eAllele = (CheckedAllele)value.obj;
            CheckedAllele a = _Allelies.Where(n => n.Id == eAllele.Id).First();
            a.Name = eAllele.Name;
            a.Freq = eAllele.Freq;
            AlleliesView.Refresh();
            AlleliesView.MoveCurrentTo(a);
        }
        private void deleteAllele(MessageInfo value)
        {
            CheckedAllele allele = _Allelies.Where(n => n.Id == ((CheckedAllele)value.obj).Id).First();
            _Allelies.Remove(allele);
        }
        private void deleteAllTempAllele()
        {
            for (int i = _Allelies.Count - 1; i >= 0; i--)
            {
                if (_Allelies[i].Id < 0)
                    _Allelies.RemoveAt(i);
            }

        }

        #endregion
    }
}
