using LiteGL.CommonSet;
using LiteGL.Model;
using LiteGL.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Data;

namespace LiteGL.Compute
{
    public class BlendVM : CustomDialogVM
    {
        /// <summary>
        /// The method selected for the calculation 
        /// </summary>
        private IComputeMethod _SelectedMethod;

        public BlendVM(IEnumerable<Profile> profiles, IEnumerable<IComputeMethod> computeMethods) : base(true)
        {
            // Профили для расчета копируются
            List<Profile> list = profiles.ToList();
            ProfileList = new LinkList<Profile>(list);
            Methods = computeMethods.OrderBy(n => n.Ord);
            ComputeTable = new ComputeTable();
        }

        #region Properties

        public LinkList<Profile> ProfileList { get; set; }
        private Dictionary<int, Profile> _SelectedProfiles = new Dictionary<int, Profile>
        {
            { 0, null },
            { 1, null },
            { 2, null },
            { 3, null },
        };

        /// <summary>
        /// List of methods available for calculation
        /// </summary>
        public IEnumerable<IComputeMethod> Methods { get; set; }

        private string _FirstPersonName = PluggersRes.blend_first_person;
        public string FirstPersonName { get => _FirstPersonName; set { _FirstPersonName = value; OnPropertyChanged("FirstPersonName"); } }

        private string _SecondPersonName = PluggersRes.blend_second_person;
        public string SecondPersonName { get => _SecondPersonName; set { _SecondPersonName = value; OnPropertyChanged("SecondPersonName"); } }

        private string _ThirdPersonName = PluggersRes.blend_third_person;
        public string ThirdPersonName { get => _ThirdPersonName; set { _ThirdPersonName = value; OnPropertyChanged("ThirdPersonName"); } }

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
                    FirstPersonName = cm.Profiles[1].Caption;
                    SecondPersonName = cm.Profiles[2].Caption;
                    ThirdPersonName = cm.Count > 3 ? cm.Profiles[3].Caption : string.Empty;
                    _SelectedMethod = cm;
                    AssignProfilesToMethod();
                    ComputeTable = cm.Compute();
                }
            }));

        private void AssignProfilesToMethod()
        {
            for (int i = 0; i < _SelectedMethod.Profiles.Count; i++)
            {
                _SelectedMethod.Profiles[i].Profile = _SelectedProfiles[i];
            }
        }

        private RelayCommand _SelectProfileCommand;
        public RelayCommand SelectProfileCommand => _SelectProfileCommand ?? (_SelectProfileCommand = new RelayCommand(
            obj =>
            {
                if (obj is Tuple<int, Profile, Profile> t)
                {
                    ProfileList.Select(t.Item1, t.Item2, t.Item3, new SortProfileLinq());
                    _SelectedProfiles[t.Item1] = t.Item3;
                    if (_SelectedMethod != null)
                    {
                        AssignProfilesToMethod();
                        ComputeTable = _SelectedMethod.Compute();
                    }
                }

            }));

        private RelayCommand _UnSelectProfileCommand;
        public RelayCommand UnSelectProfileCommand => _UnSelectProfileCommand ?? (_UnSelectProfileCommand = new RelayCommand(
            obj =>
            {
                if (obj is int idx)
                {
                    _SelectedProfiles[idx] = null;
                    ComputeTable = _SelectedMethod.Compute();
                }

            }));

        #endregion
    }
}
