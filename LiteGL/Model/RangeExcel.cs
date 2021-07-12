using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiteGL.Model
{
    /// <summary>
    /// Class represnt number of cells for profiles, locuses and allelies
    /// </summary>
    public class RangeExcel
    {
        public string ProfieStr { get; set; }
        public string LocusesStr { get; set; }
        public string AlleliesStr { get; set; }

        public List<string> ProfileList => ProfieStr.Split(',').ToList();
        public List<string> LocusesList => LocusesStr.Split(',').ToList();
        public List<string> AlleliesList => AlleliesStr.Split(',').ToList();

    }
}
