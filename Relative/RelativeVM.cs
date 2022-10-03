using LIteGL.Core.MVVM;
using LiteGL.CommonSet;
using LiteGL.Compute;
using LiteGL.Model;
using Relative.MVVM;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using System.Windows.Threading;
using vm = LiteGL.ViewModels;
using System.ComponentModel;
using System.Windows.Data;
using LiteGL.Core.Environment;
using System.Windows;

namespace Relative
{
    public class RelativeVM : BaseVM, IEnviron
    {
        public DispatcherTimer AsyncCompute = new DispatcherTimer(DispatcherPriority.Background, Dispatcher.CurrentDispatcher);


        public RelativeVM(IEnumerable<Profile> profiles, ObservableCollection<IComputeMethod> computeMethods)
        {
            ProfileList = new LinkList<Profile>(profiles);
            foreach (IComputeMethod item in computeMethods)
                item.Profiles.ToList().ForEach(n => n.Profile = null);

            Parents = computeMethods.Where(n => getMethod(n.Type, 1)).OrderBy(n => n.Ord);
            Progenitors = computeMethods.Where(n => getMethod(n.Type, 2)).OrderBy(n => n.Ord);
            Siblings = computeMethods.Where(n => getMethod(n.Type, 3)).OrderBy(n => n.Ord);
            CurrentMethod = Parents.ElementAt(0);
            AsyncCompute.Interval = new TimeSpan(0, 0, 0, 0, 50);
            AsyncCompute.Tick += (sender, e) => { _Compute(); AsyncCompute.Stop(); base.RefreshCommand(); };

            ViewPopulation = new CollectionViewSource { Source = Populations }.View as ListCollectionView;
            ViewPopulation.SortDescriptions.Add(new SortDescription("Name", ListSortDirection.Ascending));
            ViewPopulation.MoveCurrentTo(Populations.FirstOrDefault(n => n.Id == Common.Settings.PopulationId));
        }

        #region Properties

        public ListCollectionView ViewPopulation { get; set; }
        public ObservableCollection<Population> Populations { get; set; } = new ObservableCollection<Population>(Population.Load());

        public IComputeMethod CurrentMethod { get; set; }

        public LinkList<Profile> ProfileList { get; set; }

        /// <summary>
        /// Методы попадающие во вклаюку "Родители"
        /// </summary>
        public IEnumerable<IComputeMethod> Parents { get; set; }

        /// <summary>
        /// Методы попадающие во вкладку "Прародители"
        /// </summary>
        public IEnumerable<IComputeMethod> Progenitors { get; set; }

        /// <summary>
        /// Методы попадающие во вкладку "Сиблинги"
        /// </summary>
        public IEnumerable<IComputeMethod> Siblings { get; set; }

        public ComputeTable ComputeTable { get; set; } = new ComputeTable();

        #endregion

        #region Command

        private ActionCommand<object> _CompareCommand;
        public ActionCommand<object> CompareCommand => _CompareCommand ?? (_CompareCommand = new ActionCommand<object>(this,
            obj =>
            {
                List<Profile> profiles = ProfileList.Currents.Where(n => n != null).ToList();
                vm.CompareVM compareVM = new vm.CompareVM()
                {
                    Caption = Common.Res.MainWindow_Compare,
                    Profiles = new ObservableCollection<Profile>(profiles)
                };
                compareVM.SelectProfile(profiles);
                CreateDialog(compareVM);
            },
            obj => ProfileList.Currents.Where(n => n != null).Count() > 0));

        private ActionCommand<object> _ToWordCommand;
        public ActionCommand<object> ToWordCommand => _ToWordCommand ?? (_ToWordCommand = new ActionCommand<object>(this,
            obj =>
            {
                ComputeReports.Relative(ComputeTable, CurrentMethod);
            },
            obj => ComputeTable.Items.Count > 0));

        private AllwaysExecCommand<IComputeMethod> _SelectMethodCommand;
        public AllwaysExecCommand<IComputeMethod> SelectMethodCommand => _SelectMethodCommand ?? (_SelectMethodCommand = new AllwaysExecCommand<IComputeMethod>(
            cm =>
            {
                Mouse.OverrideCursor = Cursors.Wait;
                try
                {
                    InteractionMsg = new InteractionMsg { Name = "ChangeMethod", obj1 = cm };
                    CurrentMethod = cm;
                    OnPropertyChanged("CurrentMethod");
                    _SetMethod();
                    _Compute();
                }
                finally
                {
                    Mouse.OverrideCursor = Cursors.Arrow;
                }
            }, this));

        private void _SetMethod()
        {
            for (int i = 0; i < CurrentMethod.Profiles.Count; i++)
                CurrentMethod.Profiles[i].Profile = ProfileList.Currents[i];
        }

        private AllwaysExecCommand<Tuple<int, Profile, Profile>> _SelectProfileCommand;
        public AllwaysExecCommand<Tuple<int, Profile, Profile>> SelectProfileCommand => _SelectProfileCommand ?? (_SelectProfileCommand = new AllwaysExecCommand<Tuple<int, Profile, Profile>>(
            t =>
            {
                Mouse.OverrideCursor = Cursors.Wait;
                try
                {
                    ProfileList.Select(t.Item1, t.Item2, t.Item3, new SortProfileLinq());
                    CurrentMethod.Profiles[t.Item1].Profile = t.Item3;
                    _Compute();
                }
                finally
                {
                    Mouse.OverrideCursor = Cursors.Arrow;
                }
            }, this));

        private AllwaysExecCommand<ComputeOptionType> _SelectOptionCommand;
        public AllwaysExecCommand<ComputeOptionType> SelectOptionCommand => _SelectOptionCommand ?? (_SelectOptionCommand = new AllwaysExecCommand<ComputeOptionType>(
            cot =>
            {
                Mouse.OverrideCursor = Cursors.Wait;
                try
                {
                    ComputeCommon.SetOptions(CurrentMethod, cot);
                    OnPropertyChanged("CurrentMethod");

                    AsyncCompute.Start();

                }
                finally
                {
                    Mouse.OverrideCursor = Cursors.Arrow;
                }
            }, this));

        private AllwaysExecCommand<object> _SelectPopulationCommand;
        public AllwaysExecCommand<object> SelectPopulationCommand => _SelectPopulationCommand ?? (_SelectPopulationCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                Mouse.OverrideCursor = Cursors.Wait;
                try
                {

                    _Compute();
                }
                finally
                {
                    Mouse.OverrideCursor = Cursors.Arrow;
                }
            }, this));

        #endregion

        #region Helper

        /// <summary>
        /// Parent = 1, Progenitors = 2, Siblings = 3
        /// </summary>
        /// <param name="type"></param>
        /// <param name="v"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private bool getMethod(string type, int v)
        {
            switch (v)
            {
                case 1:
                    return (type == RC.TypeOfCompute.r_child_alleged ||
                        type == RC.TypeOfCompute.r_child_alleged_alleged ||
                        type == RC.TypeOfCompute.r_child_known_alleged ||
                        type == RC.TypeOfCompute.r_child_child_alleged ||
                        type == RC.TypeOfCompute.r_child_child_alleged_alleged ||
                        type == RC.TypeOfCompute.r_child_child_known_alleged ||
                        type == RC.TypeOfCompute.r_child_child_child_alleged ||
                        type == RC.TypeOfCompute.r_child_child_child_alleged_alleged ||
                        type == RC.TypeOfCompute.r_child_child_child_known_alleged);
                case 2:
                    return (type == RC.TypeOfCompute.r_child_grand_verifed ||
                        type == RC.TypeOfCompute.r_child_known_grand_verified ||
                        type == RC.TypeOfCompute.r_checked_person_allaged_progenitor ||
                        type == RC.TypeOfCompute.r_checked_person_allaged_grandf_grandm ||
                        type == RC.TypeOfCompute.r_checked_person_allaged_parent_allaged_granparent ||
                        type == RC.TypeOfCompute.r_checked_person_allaged_parent_allaged_grndm_allaged_grandf);
                case 3:
                    return (type == RC.TypeOfCompute.r_checked_person_allaged_sibling ||
                        type == RC.TypeOfCompute.r_checked_person_alaged_sibling_allaged_sibling ||
                        type == RC.TypeOfCompute.r_checked_person_alleged_parent_alleged_sibling);
                default:
                    return true;
            }

        }

        private void _Compute()
        {
            ComputeTable ct = ComputeTable.DeepCopy;
            CurrentMethod?.Compute(ct);

            if (ct.Reason.Count() != 0)
            {
               // LIteGL.Core.Common.UserMessage.SendAsync(ct.Reason.Aggregate((n, next) => $"{n}\r\n{next}"), MessageBoxImage.Error);
                ComputeTable = ct;
                OnPropertyChanged("ComputeTable");
                return;
            }

            IEnumerable<ComputeRow> rows = ct.Mutants;

            if (rows.Count() > 0)
            {
                Mouse.OverrideCursor = Cursors.Arrow;

                CreateDialog(new MutationConfirmVM(ct, CurrentMethod)
                {
                    Caption = PluggersRes.calc_no_common_locus,
                    DialogType = DialogType.Modal,
                    OnOk = (sender) =>
                    {
                        if (sender is MutationConfirmVM m)
                        {
                            if (m.IsMutation == false)
                                ct.Items = new ObservableCollection<ComputeRow>(ct.Items.Except(ct.Mutants));

                            CurrentMethod.AddLastRow(ct);
                            ComputeTable = ct;
                            OnPropertyChanged("ComputeTable");

                        }
                        this.CloseDialog();
                    },
                    OnCancel = (sender) =>
                    {
                        this.CloseDialog();
                    }
                });
            }
            else
            {
                CurrentMethod.AddLastRow(ct);
                ComputeTable = ct;
                OnPropertyChanged("ComputeTable");
            }
        }

        public void SetEnviron()
        {
            PEnviron.CurrentId = Common.Settings.PopulationId;
        }

        #endregion
    }
}
