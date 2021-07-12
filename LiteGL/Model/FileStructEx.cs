using LiteGL.CommonSet;
using LiteGL.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiteGL.Model
{

    /// <summary>
    /// Структура загрузочного файла сосоящая из названия, пробега, панели и пр.
    /// </summary>
    public class FileStructEx
    {
        Dictionary<string, int> _Dic = new Dictionary<string, int>();

        public FileStructEx(string filePath)
        {

            // Get struct file
            Fs = locadStruct(filePath).FirstOrDefault();
            Rows = File.ReadAllLines(filePath, Encoding.Default).Where(n => !String.IsNullOrEmpty(n.Trim())).Select(n => n.Split(Fs.Separator)).ToList();

            IsMarker = Rows[HeaderPosition].Length == 1;
            if (IsMarker)
            {
                while (Rows[HeaderPosition].Length == 1)
                {
                    int idx = Rows[HeaderPosition][0].IndexOf("Panel: ");
                    if (idx >= 0)
                        MarkerPanel = Rows[HeaderPosition][0].Substring(idx + 7);
                    HeaderPosition++;
                }
            }

            // Составляется словарь только из тех символов, которые есть и в базе и в файле
            for (int i = 0; i < Rows[HeaderPosition].Length; i++)
            {
                if (Fs.ListPosition.Split(',').Contains(Rows[HeaderPosition][i]))
                    _Dic.Add(Rows[HeaderPosition][i], i);
            }

            Profile profile = new Profile();
            string currentProfileName = "";
            IEnumerable<LocusAlleleSyn> la = Fb.Locus.LoadLocusAlleleSyn;
            for (int i = HeaderPosition + 1; i < Rows.Count; i++)
            {
                if (currentProfileName != Item("Sample Name", i))
                {
                    profile = new Profile
                    {
                        Name = Item("Sample Name", i),
                    };
                    currentProfileName = profile.Name;
                    Profiles.Add(profile);
                }

                // Добавляем локус
                Locus locus = new Locus
                {
                    Name = Item("Marker", i),
                    Panel = IsMarker ? MarkerPanel : Item("Panel", i),
                    Run = Item("Run Name", i),
                    Ord = Common.Settings.UNLIM_POSITION
                };
                IEnumerable<LocusAlleleSyn> locusAllele = la.Where(n => n.Sname == locus.Name);
                if (locusAllele.Count() > 0)
                {
                    LocusAlleleSyn ll = locusAllele.FirstOrDefault();
                    locus.Id = ll.LocusId;
                    locus.Ord = ll.LocusOrd;
                    locus.Name = ll.LocusName;
                    locus.AllowCalc = ll.IsCalc;
                    locus.MinFreq = ll.MinFreq;
                }

                // Добавляем аллели
                foreach (var item in _Dic.Where(k => k.Key.Contains("Allele")))
                {
                    string nameAllele = Item(item.Key, i);
                    if (nameAllele != "")
                    {
                        Allele allele = locusAllele.Where(n => n.AlleleName == nameAllele).Select(n => new Allele()
                        {
                            Id = n.AlleleId,
                            Name = n.AlleleName,
                            Freq = n.Freq,
                            LocusId = n.LocusId,
                            Unknown = 0
                        }).FirstOrDefault();

                        // Если в локусе есть аллели не представленные в базе данных, то вычисления проводятся на основании минимальной
                        // частоты min_freq, заданной для локуса
                        if (allele != null)
                            locus.Allelies.Add(allele);
                        else
                            locus.Allelies.Add(new Allele() { Name = nameAllele, Freq = locus.MinFreq, LocusId = locus.Id, Unknown = 1 });
                    };
                }

                profile.Locuses.Add(locus);
            }
        }

        #region Properties

        /// <summary>
        /// Показывает, является ли файл файлом GeneMarker
        /// </summary>
        public bool IsMarker { get; private set; }

        /// <summary>
        /// Если фалй изготовлен в программе GeneMarker - содержит информацию о наборе
        /// </summary>
        public string MarkerPanel { get; private set; }

        /// <summary>
        /// Строки считанного файла
        /// </summary>
        public List<string[]> Rows { get; private set; } = new List<string[]>();

        /// <summary>
        /// Структура содежит последовательность столбцов, разделители и пр.
        /// </summary>
        public FileStruct Fs { get; private set; } = new FileStruct();

        /// <summary>
        /// Показывает номер строки, с которой начинается таблица значений
        /// </summary>
        public int HeaderPosition { get; private set; } = 0;

        /// <summary>
        /// Возвращает список профилей из файла
        /// </summary>
        public List<Profile> Profiles { get; private set; } = new List<Profile>();
        #endregion

        /// <summary>
        /// Возвращает значение столбца по имени key из строки rowNumber
        /// </summary>
        /// <param name="key">Имя столбца</param>
        /// <returns>Если имя столбца существет - возращается значение, если нет - пустая строка</returns>
        public string Item(string key, int rowNumber)
        {
            int idx = _Dic.GetValueOrDefault(key, -1);
            return idx == -1 ? "" : Rows[rowNumber][idx];
        }

        private List<FileStruct> locadStruct(string fileName)
        {
            try
            {
                string[] collection = fileName.Split('.');
                switch (collection[collection.Length - 1].ToUpper())
                {
                    case "CSV":
                        return Fb.Dictionary.LoadFileStruct("csv");
                    case "TXT":
                        return Fb.Dictionary.LoadFileStruct("gm");
                }
                return Fb.Dictionary.LoadFileStruct("gm");
            }
            catch (Exception e)
            {
                throw new LoadProfileException(e, LoadProfileException.extension_file_error);
            }

        }
    }
}
