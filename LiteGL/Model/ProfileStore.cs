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

                    // Locus id, minFreq update from db value
                    result.Profiles.SelectMany(n => n.Locuses).ToList()
                        .ForEach( l => 
                        {
                            var locusAlleles = la.Where(ln => ln.LocusName == l.Name);
                            if (locusAlleles.Count() > 0)
                            {
                                l.Id = locusAlleles.FirstOrDefault().LocusId;
                                l.Ord = locusAlleles.FirstOrDefault().LocusOrd;
                                l.AllowCalc = locusAlleles.FirstOrDefault().IsCalc;
                                l.MinFreq = locusAlleles.FirstOrDefault().MinFreq;
                                l.Run = locusAlleles.FirstOrDefault().Run;
                                l.Panel = locusAlleles.FirstOrDefault().Panel;
                                foreach (Allele a in l.Allelies)
                                {
                                    var aa = locusAlleles.FirstOrDefault(n => n.AlleleName == a.Name);
                                    if (aa != null)
                                    {
                                        a.Id = aa.AlleleId;
                                        a.Freq = aa.Freq;
                                    }
                                    else
                                        a.Id = 0;
                                }
                            }
                            else
                            {
                                l.Id = 0;
                                foreach (Allele item in l.Allelies)
                                {
                                    item.Id = 0;
                                    item.Unknown = true;
                                }
                                    
                            }
                        });

                    //// Freq for alleles from file updated by db value
                    //result.Profiles.SelectMany(n => n.Locuses).SelectMany(n => n.Allelies).ToList()
                    //    .ForEach(n => n.Freq = la.Where(
                    //        ln => ln.LocusName == n.Locus && ln.AlleleName == n.Name
                    //        ).Select(l => l.Freq).FirstOrDefault());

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
