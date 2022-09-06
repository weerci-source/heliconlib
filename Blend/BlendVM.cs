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
using System.Windows.Data;
using System.ComponentModel;
using LiteGL.Data;
using LiteGL.Core.Environment;

namespace Blend
{
    public class BlendVM : BaseVM, IEnviron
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

            ViewPopulation = new CollectionViewSource { Source = Populations }.View as ListCollectionView;
            ViewPopulation.SortDescriptions.Add(new SortDescription("Name", ListSortDirection.Ascending));
            ViewPopulation.MoveCurrentTo(Populations.FirstOrDefault(n => n.Id == Common.Settings.PopulationId));
        }

        #region Properties

        public ListCollectionView ViewPopulation { get; set; }
        public ObservableCollection<Population> Populations { get; set; } = new ObservableCollection<Population>(Population.Load());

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
                ComputeReports.Blend(ComputeTable, CurrentMethod);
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
                    CurrentMethod.Compute(ComputeTable);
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


        private AllwaysExecCommand<Tuple<int, Profile, Profile>> _SelectProfileCommand;
        public AllwaysExecCommand<Tuple<int, Profile, Profile>> SelectProfileCommand => _SelectProfileCommand ?? (_SelectProfileCommand = new AllwaysExecCommand<Tuple<int, Profile, Profile>>(
            t =>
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
            }, this));

        private AllwaysExecCommand<object> _SelectPopulationCommand;
        public AllwaysExecCommand<object> SelectPopulationCommand => _SelectPopulationCommand ?? (_SelectPopulationCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                Mouse.OverrideCursor = Cursors.Wait;
                try
                {

                    CurrentMethod.Compute(ComputeTable);
                }
                finally
                {
                    Mouse.OverrideCursor = Cursors.Arrow;
                }
            }, this));

        private void _SetProfile(int idx, Profile cp)
        {
            CurrentMethod.Profiles[idx].Profile = cp;
        }

        public void SetEnviron()
        {
            PEnviron.CurrentId = Common.Settings.PopulationId;
        }

        #endregion
    }
}
