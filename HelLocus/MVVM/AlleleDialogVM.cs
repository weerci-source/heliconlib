using HLibCore.Models;
using HLibCore.MVVM;
using HLibCore.Ordinary;
using LiteGL.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelLocus.MVVM
{
    public class AlleleDialogVM : BaseVM, IDataErrorInfo
    {
        #region Constructor

        public AlleleDialogVM()
        {
            _Hash = getHash();
        }
        public AlleleDialogVM(Allele allele)
        {
            _Name = allele.Name;
            _Freq = allele.Freq.ToString();
            _Hash = getHash();
        }

        #endregion

        #region Properties

        private string _Name;
        /// <summary>
        /// Name of allele
        /// </summary>
        public string Name { get => _Name; set { _Name = value; OnPropertyChanged("Name"); } }

        private string _Freq;
        /// <summary>
        /// Frequency of allele
        /// </summary>
        public string Freq { get => _Freq; set { _Freq = value; OnPropertyChanged("Freq"); } }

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
            return $"{_Name}{_Freq}";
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
                string s = String.Format("{0}", typeof(AlleleDialogVM).GetProperty(propertyName).GetValue(this, null));
                switch (propertyName)
                {
                    case "Name":
                        LgValid.CheckEmptyString(propertyName, Name, Valid);
                        break;
                    case "Freq":
                        if (!LgValid.CheckEmptyString(propertyName, s, Valid))
                        {
                            string s1 = s.Replace('.', ',');
                            if (LgValid.CheckDouble(propertyName, s1, Valid))
                                LgValid.CheckDoubleInterval(propertyName, Convert.ToDouble(s1), 0, 1, Valid);
                        }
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
