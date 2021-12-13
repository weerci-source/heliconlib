using HLibCore.Models;
using HLibCore.MVVM;
using HLibCore.Ordinary;
using LiteGL.Data;
using LiteGL.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace HelLocus.MVVM
{
    public class SynonymDialogVM : BaseVM, IDataErrorInfo
    {
        public SynonymDialogVM() : base(true)
        {
            Init();
            _Hash = getHash();
        }

        public SynonymDialogVM(Synonym synonym = null) : base(true)
        {
            if (synonym != null)
            {
                _Name = synonym.Name;
                Init();
                ViewLocuses.MoveCurrentTo(Locuses.FirstOrDefault(n => n.Id == synonym.LocusId));
            }
            _Hash = getHash();
        }

        private void Init()
        {
            ViewLocuses = new CollectionViewSource { Source = Locuses }.View as ListCollectionView;
            ViewLocuses.CurrentChanged += ViewLocuses_CurrentChanged;
            ViewLocuses.CustomSort = new SortLocusesView();
        }

        private void ViewLocuses_CurrentChanged(object sender, EventArgs e)
        {
            _ = this["Locuses"];
        }

        #region Properties

        public ListCollectionView ViewLocuses { get; set; }

        public ObservableCollection<Locus> Locuses { get; } = new ObservableCollection<Locus>(Fb.Locus.Load());


        private string _Name = string.Empty;
        public string Name { get => _Name; set { _Name = value; OnPropertyChanged("Name"); } }

        #endregion

        #region Errors and change

        // Values of class properties when creating a class object
        private string _Hash;

        // Flag indicating that the initial values of the class properties have changed and fields is valid
        private bool CheckValid()
        {
            return HasChanged() && !Valid.HasErrors;
        }


        private string getHash()
        {
            return $"{_Name}{ViewLocuses.CurrentPosition}";
        }

        private bool HasChanged()
        {
            return _Hash != getHash();
        }

        public string Error => string.Empty;
        public LgValid Valid { get; } = new LgValid();

        public string this[string propertyName]
        {
            get
            {
                switch (propertyName)
                {
                    case "Name":
                        LgValid.CheckEmptyString(propertyName, Name, Valid);
                        break;
                }

                IsEnabled = IsEnabled = CheckValid();

                return Valid.Error(propertyName);
            }
        }

        /// <summary>
        /// This method is used for unit testing
        /// </summary>
        /// <returns></returns>
        public void CheckAllProperties(string[] propNames)
        {
            foreach (var prop in propNames)
                _ = this[prop];
        }

        #endregion

    }
}
