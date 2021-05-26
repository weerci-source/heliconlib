using LiteGL.CommonSet;

namespace LiteGL.Model
{
    public class CopyTable : BaseNotify
    {
        /// <summary>
        /// Имя копируемой талицы
        /// </summary>
        private string _Name;
        public string Name
        {
            get
            {
                return _Name;
            }
            set
            {
                if (value != _Name)
                {
                    _Name = value;
                    OnPropertyChanged("Name");
                }
            }
        }

        /// <summary>
        /// Порядок таблицы в иерархии зависимости таблиц
        /// </summary>
        private int _Ord;
        public int Ord
        {
            get => _Ord;
            set
            {
                if (value != _Ord)
                {
                    _Ord = value;
                    OnPropertyChanged("Ord");
                }
            }
        }

        /// <summary>
        /// Ссылка на версию базы данных
        /// </summary>
        private int _Ver;
        public int Ver
        {
            get => _Ver;
            set
            {
                if (value != _Ver)
                {
                    _Ver = value;
                    OnPropertyChanged("Ver");
                }
            }
        }

        /// <summary>
        /// Имя генератора для таблицы
        /// </summary>
        private string _Gen;
        public string Gen
        {
            get => _Gen;
            set
            {
                if (_Gen != value)
                {
                    _Gen = value;
                    OnPropertyChanged("Gen");
                }
            }
        }
    }
}
