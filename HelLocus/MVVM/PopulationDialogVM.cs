using HLibCore.Models;
using HLibCore.MVVM;
using HLibCore.Ordinary;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelLocus.MVVM
{
    public class PopulationDialogVM : BaseVM, IDataErrorInfo
    {
        public PopulationDialogVM() : base(true)
        {
            _Hash = getHash();
        }

        public PopulationDialogVM(Population population) : base(true)
        {
            _Name = population.Name;
            _Hash = getHash();
        }

        #region Properties

        private string _Name;
        public string Name { get => _Name; set { _Name = value; OnPropertyChanged(Name); } }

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
            return $"{_Name}";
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
                string s = String.Format("{0}", typeof(PopulationDialogVM).GetProperty(propertyName).GetValue(this, null));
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
