using LiteGL.CommonSet;

namespace LiteGL.Model
{
    /// <summary>
    /// Список групп таблиц
    /// </summary>
    public class GroupTable : BaseNotify
    {
        /// <summary>
        /// Уникальный идентификатор из базы данных
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Имя группы таблиц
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
    }

}
