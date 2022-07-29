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

namespace Relative
{
    public class RelativeVM : BaseVM
    {
        public DispatcherTimer AsyncCompute = new DispatcherTimer(DispatcherPriority.Background, Dispatcher.CurrentDispatcher);


        public RelativeVM(IEnumerable<Profile> profiles, ObservableCollection<IComputeMethod> computeMethods)   
        {
            ProfileList = new LinkList<Profile>(profiles);
            foreach (IComputeMethod item in computeMethods)
                item.Profiles.ToList().ForEach(n => n.Profile = null);

            Parents = computeMethods.Where(n=>getMethod(n.Type, 1)).OrderBy(n => n.Ord);
            Progenitors = computeMethods.Where(n => getMethod(n.Type, 2)).OrderBy(n => n.Ord);
            Siblings = computeMethods.Where(n => getMethod(n.Type, 3)).OrderBy(n => n.Ord);
            CurrentMethod = Parents.ElementAt(0);
            AsyncCompute.Interval = new TimeSpan(0, 0, 0, 0, 50);
            AsyncCompute.Tick += (sender, e) => { _Compute(); AsyncCompute.Stop(); };
        }

        
        #region Properties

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

        private AllwaysExecCommand _CompareCommand;
        public AllwaysExecCommand CompareCommand => _CompareCommand ?? (_CompareCommand = new AllwaysExecCommand(
            obj =>
            {
                List<Profile> profiles = ProfileList.Currents.Where(n => n != null).ToList();
                vm.CompareVM compareVM = new vm.CompareVM(false)
                {
                    Caption = Common.Res.MainWindow_Compare,
                    Profiles = new ObservableCollection<Profile>(profiles)
                };
                compareVM.SelectProfile(profiles);
                Common.Routing.GetMainVM().Dialogs.Add(compareVM);
            }, obj => ProfileList.Currents.Where(n => n != null).Count() > 0));

        private AllwaysExecCommand _ToWordCommand;
        public AllwaysExecCommand ToWordCommand => _ToWordCommand ?? (_ToWordCommand = new AllwaysExecCommand(
            obj =>
            {
                ComputeReports.Relative(ComputeTable, CurrentMethod);
            }, obj => ComputeTable.Items.Count > 0));

        private AllwaysExecCommand _SelectMethodCommand;
        public AllwaysExecCommand SelectMethodCommand => _SelectMethodCommand ?? (_SelectMethodCommand = new AllwaysExecCommand(
            obj =>
            {
                if (obj is IComputeMethod cm)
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
                }
            }));

        private void _SetMethod()
        {
            for (int i = 0; i < CurrentMethod.Profiles.Count; i++)
                CurrentMethod.Profiles[i].Profile = ProfileList.Currents[i];
        }

        private AllwaysExecCommand _SelectProfileCommand;
        public AllwaysExecCommand SelectProfileCommand => _SelectProfileCommand ?? (_SelectProfileCommand = new AllwaysExecCommand(
            obj =>
            {
                if (obj is Tuple<int, Profile, Profile> t)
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
                }
            }));

        private AllwaysExecCommand _SelectOptionCommand;
        public AllwaysExecCommand SelectOptionCommand => _SelectOptionCommand ?? (_SelectOptionCommand = new AllwaysExecCommand(
            obj =>
            {
                if (obj is ComputeOptionType cot)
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
                }
            }));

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
                        this.Close();
                    },
                    OnCancel = (sender) =>
                    {
                        this.Close();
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

        #endregion
    }
}
