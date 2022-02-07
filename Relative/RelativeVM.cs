using HLibCore.MVVM;
using LiteGL.CommonSet;
using LiteGL.Compute;
using LiteGL.Model;
using vm = LiteGL.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using Relative.MVVM;
using System.Windows.Threading;

namespace Relative
{
    public class RelativeVM : BaseVM
    {
        private DispatcherTimer _AsyncCompute = new DispatcherTimer(DispatcherPriority.Background, Dispatcher.CurrentDispatcher);


        public RelativeVM(IEnumerable<Profile> profiles, ObservableCollection<IComputeMethod> computeMethods) : base(true)
        {
            ProfileList = new LinkList<Profile>(profiles);
            foreach (IComputeMethod item in computeMethods)
                item.Profiles.ToList().ForEach(n => n.Profile = null);

            Methods = computeMethods.OrderBy(n => n.Ord);
            CurrentMethod = Methods.ElementAt(0);
            _AsyncCompute.Interval = new TimeSpan(0, 0, 0, 0, 50);
            _AsyncCompute.Tick += (sender, e) => { _Compute(); _AsyncCompute.Stop(); };
        }

        #region Properties

        public IComputeMethod CurrentMethod { get; set; }

        public LinkList<Profile> ProfileList { get; set; }

        /// <summary>
        /// List of methods available for calculation
        /// </summary>
        public IEnumerable<IComputeMethod> Methods { get; set; }

        public ComputeTable ComputeTable { get; set; } = new ComputeTable();

        #endregion

        #region Command

        private RelayCommand _CompareCommand;
        public RelayCommand CompareCommand => _CompareCommand ?? (_CompareCommand = new RelayCommand(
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

        private RelayCommand _ToWordCommand;
        public RelayCommand ToWordCommand => _ToWordCommand ?? (_ToWordCommand = new RelayCommand(
            obj =>
            {
                ComputeReports.Relative(ComputeTable, CurrentMethod);
            }, obj => ComputeTable.Items.Count > 0));

        private RelayCommand _SelectMethodCommand;
        public RelayCommand SelectMethodCommand => _SelectMethodCommand ?? (_SelectMethodCommand = new RelayCommand(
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

        private RelayCommand _SelectProfileCommand;
        public RelayCommand SelectProfileCommand => _SelectProfileCommand ?? (_SelectProfileCommand = new RelayCommand(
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

        private RelayCommand _SelectOptionCommand;
        public RelayCommand SelectOptionCommand => _SelectOptionCommand ?? (_SelectOptionCommand = new RelayCommand(
            obj =>
            {
                if (obj is ComputeOptionType cot)
                {
                    Mouse.OverrideCursor = Cursors.Wait;
                    try
                    {
                        ComputeCommon.SetOptions(CurrentMethod, cot);
                        OnPropertyChanged("CurrentMethod");

                        _AsyncCompute.Start();

                    }
                    finally
                    {
                        Mouse.OverrideCursor = Cursors.Arrow;
                    }
                }
            }));

        #endregion

        #region Helper

        private void _Compute()
        {
            ComputeTable ct = ComputeTable.DeepCopy;
            CurrentMethod?.Compute(ct);

            if (ct.Reason != String.Empty)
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
