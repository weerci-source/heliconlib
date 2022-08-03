using LiteGL.CommonSet;
using LiteGL.Data;
using LiteGL.Model;
using LIteGL.Core.MVVM;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LiteGL.ViewModels
{
    public class SynonymDialogVM : BaseVM
    {
        private readonly Synonym _Synonym;
        public SynonymDialogVM(Synonym synonym = null, bool isModal = true) : base(isModal)
        {
            _Synonym = synonym;

            if (_Synonym != null)
            {
                CurrentLocus = Locuses.Where(n => n.Id == _Synonym.LocusId).FirstOrDefault();
                SynonymName = _Synonym.Name;
            }
        }

        /// <summary>
        /// Текущий выбранный локус
        /// </summary>
        private Locus _CurrentLocus;
        public Locus CurrentLocus { get => _CurrentLocus; set { _CurrentLocus = value; OnPropertyChanged("CurrentLocus"); } }

        /// <summary>
        /// Имя синонима
        /// </summary>
        private string _SynonymName;
        public string SynonymName
        {
            get => _SynonymName; set
            {
                _SynonymName = value;
                IsEnabled = CurrentLocus != null && !String.IsNullOrEmpty(SynonymName);
                OnPropertyChanged("SynonymName");
            }
        }

        /// <summary>
        /// Список локусов
        /// </summary>
        private List<Locus> _Locuses = Fb.Locus.Load();
        public List<Locus> Locuses { get => _Locuses.LocusOrderEx().ToList(); set { _Locuses = value; OnPropertyChanged("Locuses"); } }

        /// <summary>
        /// Активизирует кнопку
        /// </summary>
        private bool _IsEnabled;
        public bool IsEnabled { get => _IsEnabled; set { _IsEnabled = value; OnPropertyChanged("IsEnabled"); } }

    }
}
