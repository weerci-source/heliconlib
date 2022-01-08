using LiteGL.CommonSet;
using LiteGL.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Serialization;

namespace LiteGL.Model
{
    public class ProfileStore
    {
        public ProfileStore() { }

        public string Name { get; set; }
        public Profile[] Profiles { get; set; }


        private static readonly XmlSerializer formatter = new XmlSerializer(typeof(ProfileStore));

        /// <summary>
        /// Сохраняет проекты на локальном диске
        /// </summary>        
        public static void Save(ProfileStore profileStore, string filePath)
        {
            using (FileStream fs = new FileStream(filePath, FileMode.Create))
            {
                formatter.Serialize(fs, profileStore);
            }
        }

        /// <summary>
        /// Загружает проекты в систему
        /// </summary>
        public static ProfileStore Load(string filePath)
        {
            try
            {
                using (FileStream fs = new FileStream(filePath, FileMode.OpenOrCreate))
                {
                    ProfileStore result = (ProfileStore)formatter.Deserialize(fs);
                    IList<LocusAlleleSyn> la = Fb.Locus.LoadLocusAlleleSyn;

                    // Locus mutation update from db value
                    result.Profiles.SelectMany(n => n.Locuses).ToList()
                        .ForEach( l => {
                            l.MinFreq = la.Where(ln => ln.LocusId == l.Id).Select(n => n.MinFreq).FirstOrDefault();
                            //l.Mutant = la.Where(ln => ln.LocusId == l.Id).Select(n => n.Mutant).FirstOrDefault();
                        });

                    // Freq for alleles from file updated by db value
                    result.Profiles.SelectMany(n => n.Locuses).SelectMany(n => n.Allelies).ToList()
                        .ForEach(n => n.Freq = la.Where(
                            ln => ln.LocusId == n.LocusId && ln.AlleleName == n.Name
                            ).Select(l => l.Freq).FirstOrDefault());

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
