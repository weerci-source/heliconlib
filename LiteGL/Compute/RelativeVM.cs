using LiteGL.CommonSet;
using LiteGL.Model;
using LiteGL.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace LiteGL.Compute
{
    public class RelativeVM : CustomDialogVM
    {
        public RelativeVM(IEnumerable<Profile> profiles, ObservableCollection<IComputeMethod> computeMethods) : base(true)
        {
            ProfileList = new LinkList<Profile>(profiles);
            foreach (IComputeMethod item in computeMethods)
                item.Profiles.ToList().ForEach(n => n.Profile = null);
            Methods = computeMethods.OrderBy(n => n.Ord);
            ComputeTable = new ComputeTable(Methods.ElementAt(0));
        }

        #region Properties

        public LinkList<Profile> ProfileList { get; set; }

        /// <summary>
        /// List of methods available for calculation
        /// </summary>
        public IEnumerable<IComputeMethod> Methods { get; set; }

        private ComputeTable _ComputeTable;
        public ComputeTable ComputeTable { get => _ComputeTable; set { _ComputeTable = value; OnPropertyChanged("ComputeTable"); } }

        private string _MethodOptions { get; set; } = "rbP";

        #endregion

        #region Command

        private RelayCommand _CompareCommand;
        public RelayCommand CompareCommand => _CompareCommand ?? (_CompareCommand = new RelayCommand(
            obj =>
            {
                List<Profile> profiles = ProfileList.Currents.Where(n => n != null).ToList();
                CompareVM compareVM = new CompareVM(false)
                {
                    Caption = Common.Res.MainWindow_Compare,
                    Profiles = new ObservableCollection<Profile>(profiles)
                };
                compareVM.SelectProfile(profiles);
                Dialogs.Add(compareVM);
            }, obj => ProfileList.Currents.Where(n => n != null).Count() > 0));

        private RelayCommand _ToWordCommand;
        public RelayCommand ToWordCommand => _ToWordCommand ?? (_ToWordCommand = new RelayCommand(
            obj =>
            {
                ComputeReports.Blend(ComputeTable);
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
                        if (ComputeTable.SetMethod(FindMethod(cm), ProfileList))
                            cm.Compute(ComputeTable);
                    }
                    finally
                    {
                        Mouse.OverrideCursor = Cursors.Arrow;
                    }
                }
            }));

        private IComputeMethod FindMethod(IComputeMethod cm)
        {
            switch (_MethodOptions)
            {
                case "rbLR":
                    return Methods.FirstOrDefault(n => n.GetType().ToString() == cm.GetType().ToString() + "_LR");
                case "rbPP":
                    return Methods.FirstOrDefault(n => n.GetType().ToString() == cm.GetType().ToString() + "_PP");
                default:
                    return cm;
            }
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
                        if (ComputeTable.SetProfiles(t.Item1, t.Item3))
                            ComputeTable.ComputeMethod?.Compute(ComputeTable);
                    }
                    finally
                    {
                        Mouse.OverrideCursor = Cursors.Arrow;
                    }
                }

            }));

        private RelayCommand _SelectLRCommand;
        public RelayCommand SelectLRCommand => _SelectLRCommand ?? (_SelectLRCommand = new RelayCommand(
            obj =>
            {
                if (obj is string methodOptions)
                {
                    _MethodOptions = methodOptions;
                    SelectMethodCommand.Execute(ComputeTable.ComputeMethod);
                }
            }));

        private RelayCommand _UnSelectProfileCommand;
        public RelayCommand UnSelectProfileCommand => _UnSelectProfileCommand ?? (_UnSelectProfileCommand = new RelayCommand(
            obj =>
            {
            }));

        #endregion

    }
}
