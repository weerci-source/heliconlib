using LIteGL.Core.MVVM;
using System;

namespace LiteGL.ViewModels
{
    public class AlleleDialogVM : BaseVM
    {
        #region Properties

        /// <summary>
        /// Имя аллели
        /// </summary>
        private string _AlleleName;
        public string AlleleName
        {
            get => _AlleleName;
            set
            {
                if (_AlleleName == value)
                    return;

                _AlleleName = value;
                IsEnabled = AllowSave;
                OnPropertyChanged("AlleleName");
            }
        }

        /// <summary>
        /// Частота аллели
        /// </summary>
        private string _AlleleFreq;
        public string AlleleFreq
        {
            get => _AlleleFreq;
            set
            {
                if (_AlleleFreq == value)
                    return;

                _AlleleFreq = value;
                IsEnabled = AllowSave;
                OnPropertyChanged("AlleleFreq");
            }
        }

        /// <summary>
        /// Задает доступность кнопки Ok
        /// </summary>
        private bool isEnabled;
        public bool IsEnabled { get => isEnabled; set { isEnabled = value; OnPropertyChanged("IsEnabled"); } }

        #endregion
        private bool AllowSave => !String.IsNullOrEmpty(AlleleName) && !String.IsNullOrEmpty(AlleleFreq);

    }
}
