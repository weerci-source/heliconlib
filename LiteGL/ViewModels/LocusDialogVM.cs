using LIteGL.Core.MVVM;
using System;

namespace LiteGL.ViewModels
{
    public class LocusDialogVM : BaseVM
    {
        #region Properties

        /// <summary>
        /// Имя локуса
        /// </summary>
        private string _LocusName = String.Empty;
        public string LocusName
        {
            get => _LocusName;
            set
            {
                if (_LocusName == value)
                    return;

                _LocusName = value;
                IsEnabled = AllowSave;
                OnPropertyChanged("LocusName");
            }
        }

        /// <summary>
        /// Минимальная частота
        /// </summary>
        private string _MinFreq = String.Empty;
        public string MinFreq
        {
            get => _MinFreq;
            set
            {
                if (_MinFreq == value)
                    return;

                _MinFreq = value;
                IsEnabled = AllowSave;
                OnPropertyChanged("MinFreq");
            }
        }
        /// <summary>
        /// Задает доступность кнопки Ok
        /// </summary>
        private bool isEnabled = false;
        public bool IsEnabled { get => isEnabled; set { isEnabled = value; OnPropertyChanged("IsEnabled"); } }


        /// <summary>
        /// Задает возможность участия локуса в расчетах
        /// </summary>
        private bool allowCalculate;
        public bool AllowCalculate
        {
            get => allowCalculate;
            set
            {
                allowCalculate = value;
                IsEnabled = true;
                OnPropertyChanged("AllowCalculate");
            }
        }

        #endregion

        #region Command

        /// <summary>
        /// Задает возможность для локуса участововать в расчетах
        /// </summary>
        private AllwaysExecCommand<object> allowCalculateCommand;
        public AllwaysExecCommand<object> AllowCalculateCommand => 
            allowCalculateCommand ?? (allowCalculateCommand = new AllwaysExecCommand<object>(
            obj =>
            {
                AllowCalculate = (bool)obj;
            }));

        #endregion

        private bool AllowSave => !String.IsNullOrEmpty(LocusName) && !String.IsNullOrEmpty(MinFreq);

    }
}
