using LiteGL.CommonSet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiteGL.Model
{
    public class LoadedCard : BaseNotify
    {
        public string Name { get; set; }

        public string Path { get; set; }

        public Profile Profile { get; set; }

        public CardType CardType
        {
            get
            {
                string upName = Name.ToUpper();
                if (upName.Contains("ИКЛ") || upName.Contains("IKL"))
                    return CardType.IKL;
                if (upName.Contains("ИК2") || upName.Contains("IK2") || upName.Contains("ИК-2"))
                    return CardType.IK2;
                if (upName.Contains("ДНК") || upName.Contains("DNA"))
                    return CardType.DNA;
                return CardType.none;
            }
        }

        private bool _IsChecked;
        public bool IsChecked { get => _IsChecked; set { _IsChecked = value; OnPropertyChanged("IsChecked"); } }
        public bool IsMatched { get; set; }
        public bool IsSmes { get; set; }
        public bool IsMediumSmes { get; set; }
        public bool IsLageSmes { get; set; }


    }

    public enum CardType { none, IKL, IK2, DNA }
}
