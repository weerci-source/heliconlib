using LiteGL.CommonSet;
using LiteGL.Converters;
using LiteGL.Model;
using LiteGL.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace LiteGL.Compute
{
    public class BlendVM : CustomDialogVM
    {

        public BlendVM(IEnumerable<Profile> profiles, IEnumerable<IComputeMethod> computeMethods) : base(true)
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

        #endregion

        #region Commands

        private RelayCommand _SelectMethodCommand;
        public RelayCommand SelectMethodCommand => _SelectMethodCommand ?? (_SelectMethodCommand = new RelayCommand(
            obj =>
            {
                if (obj is IComputeMethod cm)
                {
                    Mouse.OverrideCursor = Cursors.Wait;
                    try
                    {
                        if (ComputeTable.SetMethod(cm, ProfileList))
                            cm.Compute(ComputeTable);
                    }
                    finally
                    {
                        Mouse.OverrideCursor = Cursors.Arrow;
                    }
                }  
            }));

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

        private RelayCommand _UnSelectProfileCommand;
        public RelayCommand UnSelectProfileCommand => _UnSelectProfileCommand ?? (_UnSelectProfileCommand = new RelayCommand(
            obj =>
            {
                if (obj is int idx)
                {
                    if (ComputeTable.SetProfiles(idx, null))
                        ComputeTable.ComputeMethod.Compute(ComputeTable);
                }

            }));

        private RelayCommand _ToWordCommand;
        public RelayCommand ToWordCommand => _ToWordCommand ?? (_ToWordCommand = new RelayCommand(
            obj =>
            { 
            
            }));
        #endregion
    }
}
