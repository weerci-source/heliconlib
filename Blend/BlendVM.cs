using LIteGL.Core.MVVM;
using LiteGL.CommonSet;
using LiteGL.Compute;
using LiteGL.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using System.Windows.Threading;
using vm = LiteGL.ViewModels;

namespace Blend
{
    public class BlendVM : BaseVM
    {
        public DispatcherTimer AsyncCompute = new DispatcherTimer(DispatcherPriority.Background, Dispatcher.CurrentDispatcher);

        public BlendVM(IEnumerable<Profile> profiles, IEnumerable<IComputeMethod> computeMethods) : base(true)
        {
            ProfileList = new LinkList<Profile>(profiles);

            foreach (IComputeMethod item in computeMethods)
                item.Profiles.ToList().ForEach(n => n.Profile = null);

            Methods = computeMethods.OrderBy(n => n.Ord);
            CurrentMethod = Methods.ElementAt(0);
            AsyncCompute.Interval = new TimeSpan(0, 0, 0, 0, 50);
            AsyncCompute.Tick += (sender, e) => { CurrentMethod.Compute(ComputeTable); ; AsyncCompute.Stop(); };

        }

        #region Properties

        public LinkList<Profile> ProfileList { get; set; }

        public IComputeMethod CurrentMethod { get; set; }

        /// <summary>
        /// List of methods available for calculation
        /// </summary>
        public IEnumerable<IComputeMethod> Methods { get; set; }

        private ComputeTable _ComputeTable = new ComputeTable();
        public ComputeTable ComputeTable { get => _ComputeTable; set { _ComputeTable = value; OnPropertyChanged("ComputeTable"); } }

        #endregion

        #region Commands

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
                ComputeReports.Blend(ComputeTable, CurrentMethod);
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
                        CurrentMethod.Compute(ComputeTable);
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
                        _SetProfile(t.Item1, t.Item3);
                        CurrentMethod.Compute(ComputeTable);
                    }
                    finally
                    {
                        Mouse.OverrideCursor = Cursors.Arrow;
                    }
                }

            }));

        private void _SetProfile(int idx, Profile cp)
        {
            CurrentMethod.Profiles[idx].Profile = cp;
        }

        #endregion
    }
}
