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

        public BlendVM(IEnumerable<Profile> profiles, IEnumerable<IComputeMethod> computeMethods) : base(true)
        {
            // Профили для расчета копируются
            List<Profile> list = profiles.ToList();
            list.Add(new Profile { Name = "" });
            PersonViews = new List<ListCollectionView>
            {
                new CollectionViewSource { Source = list }.View as ListCollectionView,
                new CollectionViewSource { Source = list }.View as ListCollectionView,
                new CollectionViewSource { Source = list }.View as ListCollectionView,
                new CollectionViewSource { Source = list }.View as ListCollectionView,
            };
            foreach (ListCollectionView item in PersonViews)
            {
                item.CustomSort = new SortProfileView();
                item.Filter = Filters;
            };

            Methods = computeMethods.OrderBy(n => n.Ord);
        }

        private bool Filters(object obj)
        {
            if (obj is Profile p && p.Name == "")
                return true;

            IEnumerable<Profile> curr = PersonViews.Select(n => (Profile)n.CurrentItem);
            return !curr.Contains(obj);
        }

        #region Properties
        public List<ListCollectionView> PersonViews { get; set; } 
        public IEnumerable<IComputeMethod> Methods { get; set; }

        private string _FirstPersonName = PluggersRes.blend_first_person;
        public string FirstPersonName { get => _FirstPersonName; set { _FirstPersonName = value; OnPropertyChanged("FirstPersonName"); } }

        private string _SecondPersonName = PluggersRes.blend_second_person;
        public string SecondPersonName { get => _SecondPersonName; set { _SecondPersonName = value; OnPropertyChanged("SecondPersonName"); } }

        private string _ThirdPersonName = PluggersRes.blend_third_person;
        public string ThirdPersonName { get => _ThirdPersonName; set { _ThirdPersonName = value; OnPropertyChanged("ThirdPersonName"); } }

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
                    ThirdPersonName = cm.Profiles[3].Caption;
                }
            }));

        private RelayCommand _SelectProfileCommand;
        public RelayCommand SelectProfileCommand => _SelectProfileCommand ?? (_SelectProfileCommand = new RelayCommand(
            obj =>
            {
                foreach (ListCollectionView item in PersonViews)
                    item.Filter = Filters;
            }));

        #endregion
    }
}
