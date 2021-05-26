using LiteGL.CommonSet;

namespace LiteGL.Model
{
    public class FileStruct : BaseNotify
    {

        #region Properties

        /// <summary>
        /// Идентификатор структуры в базе данных
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Имя 
        /// </summary>
        private string _Name;
        public string Name
        {
            get => _Name;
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
        /// Строка файл с которой начинаются значащие строки
        /// </summary>
        private int _LineStart;
        public int LineStart
        {
            get => _LineStart;
            set
            {
                if (value != _LineStart)
                {
                    _LineStart = value;
                    OnPropertyChanged("LineStart");
                }
            }
        }

        /// <summary>
        /// Разделитель используемый в файле для определения следующего объекта в строке
        /// </summary>
        private char _Separator;
        public char Separator
        {
            get => _Separator;
            set
            {
                if (value != _Separator)
                {
                    _Separator = value;
                    OnPropertyChanged("Separator");
                }
            }
        }

        /// <summary>
        /// Значимое положение в строке файла, из которой считывается значение
        /// </summary>
        private string _ListPosition;
        public string ListPosition
        {
            get => _ListPosition;
            set
            {
                if (value != _ListPosition)
                {
                    _ListPosition = value;
                    OnPropertyChanged("ListPosition");
                }
            }
        }

        /// <summary>
        /// Описание файла связанного со стрктурой используемое для создания списка фильтрации в диалоговом 
        /// окне выбора файла
        /// </summary>
        public string _FileDesc;
        public string FileDesc
        {
            get => _FileDesc;
            set
            {
                if (value != _FileDesc)
                {
                    _FileDesc = value;
                    OnPropertyChanged(FileDesc);
                }
            }
        }

        #endregion

    }

}

