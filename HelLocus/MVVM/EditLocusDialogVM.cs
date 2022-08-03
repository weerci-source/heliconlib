using LIteGL.Core.MVVM;
using LIteGL.Core.Observer;
using LIteGL.Core.Ordinary;
using LiteGL.CommonSet;
using LiteGL.Data;
using LiteGL.Model;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;

namespace HelLocus.MVVM
{
    public class EditLocusDialogVM : BaseVM, IDataErrorInfo
    {

        #region Constructor

        public EditLocusDialogVM()
        {
            _Hash = getHash();
            ViewPopulations = new CollectionViewSource { Source = Populations }.View as ListCollectionView;
            ViewPopulations.CustomSort = new SortPopulationView();
            _Mutant = Mutations.Locus(0).ToString("0.0000");
            MutantAnnotation = Mutations.MutantAnnotation(0);
        }
        public EditLocusDialogVM(Locus locus)
        {
            LocusId = locus.Id;
            // Привязываем к приватным полям чтобы избежать проверки
            _LocusName = locus.Name;
            _MinFreq = locus.MinFreq.ToString();
            _Mutant = locus.Mutant.ToString("0.0000");
            _AllowCalculate = locus.AllowCalc;
            MutantAnnotation = Mutations.MutantAnnotation(locus.Id);
            _Hash = getHash();
            ViewPopulations = new CollectionViewSource { Source = Populations }.View as ListCollectionView;
            ViewPopulations.CustomSort = new SortPopulationView();
        }

        #endregion

        #region Properties

        public ListCollectionView ViewPopulations { get; set; }
        public ObservableCollection<Population> Populations { get; set; } = Population.Load();

        public int LocusId { get; set; }

        private string _LocusName = String.Empty;
        /// <summary>
        /// Locuses name
        /// </summary>
        public string LocusName
        {
            get => _LocusName;
            set
            {
                if (_LocusName == value)
                    return;

                _LocusName = value;
                IsEnabled = CheckValid();
                OnPropertyChanged("LocusName");
            }
        }

        private string _MinFreq = String.Empty;
        /// <summary>
        /// Min frequency
        /// </summary>
        public string MinFreq
        {
            get => _MinFreq;
            set
            {
                if (_MinFreq == value)
                    return;

                _MinFreq = value;
                IsEnabled = CheckValid();
                OnPropertyChanged("MinFreq");
            }
        }

        private bool _AllowCalculate = true;
        /// <summary>
        /// Sets the possibility of locus participation in calculations
        /// </summary>
        public bool AllowCalculate
        {
            get => _AllowCalculate;
            set
            {
                if (_AllowCalculate == value)
                    return;

                _AllowCalculate = value;
                IsEnabled = CheckValid();
                OnPropertyChanged("AllowCalculate");
            }
        }

        private string _Mutant = String.Empty;
        public string Mutant
        {
            get => _Mutant;
            set
            {
                if (_Mutant == value)
                    return;

                _Mutant = value;
                MutantAnnotation = PluggersRes.calc_avg_annotation_real;
                IsEnabled = CheckValid();
                OnPropertyChanged("Mutant");
            }
        }

        /// <summary>
        /// Пояснение для формы о типе вычисляемой мутации: фактическая, средняя, медиана и др.
        /// </summary>
        private string _MutantAnnotation;
        public string MutantAnnotation { get => _MutantAnnotation; set { _MutantAnnotation = value; OnPropertyChanged("MutantAnnotation"); } }

        public bool IsCleared;
        #endregion

        #region Command

        /// <summary>
        /// Sets the possibility of locus participation in calculations
        /// </summary>
        private AllwaysExecCommand<bool> allowCalculateCommand;
        public AllwaysExecCommand<bool> AllowCalculateCommand => allowCalculateCommand ?? (allowCalculateCommand = new AllwaysExecCommand<bool>(
            flag =>
            {
                AllowCalculate = flag;
            }));

        private AllwaysExecCommand<object> _MutationClearCommand;
        public AllwaysExecCommand<object> MutationClearCommand => _MutationClearCommand ?? (_MutationClearCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                Mutant = Mutations.Locus(LocusId, true).ToString("0.0000");
                IsCleared = true;
            }));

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
            return $"{_LocusName}{_MinFreq.Replace('.', ',')}{_Mutant.Replace('.', ',')}{_AllowCalculate}";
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
                string s = String.Format("{0}", typeof(EditLocusDialogVM).GetProperty(propertyName).GetValue(this, null));
                switch (propertyName)
                {
                    case "LocusName":
                        LgValid.CheckEmptyString(propertyName, LocusName, Valid);
                        break;
                    case "MinFreq":
                        if (!LgValid.CheckEmptyString(propertyName, s, Valid))
                        {
                            string s1 = s.Replace('.', ',');
                            if (LgValid.CheckDouble(propertyName, s1, Valid))
                                LgValid.CheckDoubleInterval(propertyName, Convert.ToDouble(s1), 0, 1, Valid);
                        }
                        break;
                    case "Mutant":
                        {
                            if (s == string.Empty)
                                return string.Empty;

                            string s1 = s.Replace('.', ',');
                            if (LgValid.CheckDouble(propertyName, s1, Valid))
                                LgValid.CheckDoubleInterval(propertyName, Convert.ToDouble(s1), 0, 1, Valid);
                        }
                        break;
                }

                IsEnabled = CheckValid();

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
