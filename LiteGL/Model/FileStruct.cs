using LiteGL.CommonSet;
using LiteGL.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Globalization;
using System.Linq;

namespace LiteGL.Model
{
    /// <summary>
    /// Класс сохраняет структуру файла, который нужно распарсить, структура храниться в базе данных
    /// </summary>
    public class FileStruct : BaseNotify
    {
        public FileStruct(string structName)
        {
            List<FileStruct> result = new List<FileStruct>();
            using (LglCommand fmd = new LglCommand(Fb.Connect.CreateCommand()))
            {
                fmd.CommandText = $"SELECT * FROM FILESTRUCT";
                fmd.Parameters.Add("@name", DbType.String).Value = structName;

                SQLiteDataReader r = fmd.ExecuteReader();
                while (r.Read())
                {
                    if (r[1].ToString() == structName)
                    {
                        Id = Convert.ToInt32(r[0]);
                        Name = r[1].ToString();
                        LineStart = Convert.ToInt32(r[2]);
                        Separator = Common.Routing.ToChar(r[3].ToString());
                        ListPosition = r[4].ToString();
                        FileDesc = r[5].ToString();
                    }
                    Extention.Add(r[1].ToString());
                }
            }
        }

        #region Properties

        /// <summary>
        /// Список столбцов
        /// </summary>
        public List<string> Columns => ListPosition.Split(',').ToList();

        /// <summary>
        /// Идентификатор структуры в базе данных
        /// </summary>
        public int Id { get; set; }

        private string _Name;
        /// <summary>
        /// Имя 
        /// </summary>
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

        private int _LineStart;
        /// <summary>
        /// Строка файл с которой начинаются значащие строки
        /// </summary>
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

        private char _Separator;
        /// <summary>
        /// Разделитель используемый в файле для определения следующего объекта в строке
        /// </summary>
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

        private string _ListPosition;
        /// <summary>
        /// Значимое положение в строке файла, из которой считывается значение
        /// </summary>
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

        public string _FileDesc;
        /// <summary>
        /// Описание файла связанного со стрктурой используемое для создания списка фильтрации в диалоговом 
        /// окне выбора файла
        /// </summary>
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

        /// <summary>
        /// Returns file extensions for which parsing is possible
        /// </summary>
        public List<string> Extention { get; set; } = new List<string>();
        #endregion

        /// <summary>
        /// Get index for column name
        /// </summary>
        /// <param name="columnName">Name of column</param>
        /// <returns>If column exist - return index of column, else return -1</returns>
        public int ColumnIndex(string columnName)
        {
            return Columns.IndexOf(columnName);
        }

        /// <summary>
        /// По расширению файла получает FileStruct
        /// </summary>
        /// <param name="fileName"></param>
        public static FileStruct ByFileExt(string fileName)
        {
            try
            {
                string[] collection = fileName.Split('.');
                switch (collection[collection.Length - 1].ToUpper())
                {
                    case "CSV":
                        return new FileStruct("csv");
                    case "TXT":
                        return new FileStruct("gm");
                }
                return new FileStruct("gm");
            }
            catch (Exception e)
            {
                throw new LoadProfileException(e, LoadProfileException.extension_file_error);
            }
        }

        /// <summary>
        /// Returns file extensions for which parsing is possible
        /// </summary>
        /// <returns>Extention of files</returns>
        public static List<string> GetFileExt()
        {
            List<string> res = new List<string>();
            using (LglCommand fmd = new LglCommand(Fb.Connect.CreateCommand()))
            {
                fmd.CommandText = $"SELECT name FROM FILESTRUCT ORDER BY ORD";
                SQLiteDataReader r = fmd.ExecuteReader();
                while (r.Read())
                    res.Add(r[0].ToString());
            }
            return res;
        }
    }

}

