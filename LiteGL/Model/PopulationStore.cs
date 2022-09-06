using LiteGL.CommonSet;
using LiteGL.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace LiteGL.Model
{
    /// <summary>
    /// Класс реализует сериализацию популяций
    /// </summary>
    public class PopulationStore
    {
        public PopulationStore() { }

        /// <summary>
        /// Имя под которым сохраняется выгрузка (загрузка) популяции
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Список локусов популяции
        /// </summary>
        public Locus[] Locuses { get; set; }

        private static readonly XmlSerializer formatter = new XmlSerializer(typeof(PopulationStore));

        /// <summary>
        /// Сохраняет популяции на локальном диске
        /// </summary>        
        public static void Save(PopulationStore population, string filePath)
        {
            using (FileStream fs = new FileStream(filePath, FileMode.Create))
            {
                formatter.Serialize(fs, population);
            }
        }

        /// <summary>
        /// Загружает популяции в систему
        /// </summary>
        public static PopulationStore Load(string filePath)
        {
            try
            {
                using (FileStream fs = new FileStream(filePath, FileMode.OpenOrCreate))
                {
                    PopulationStore result = (PopulationStore)formatter.Deserialize(fs);

                    return result;
                }
            }
            catch (Exception e)
            {
                throw new LoadProfileException(e, Common.Res.ExceptionLoadFile);
            }
        }
    }
}
