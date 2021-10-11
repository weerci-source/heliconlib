using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Markup;

namespace LiteGL.CommonSet
{
    public class TestRExtension : MarkupExtension
    {
        public TestRExtension() { }

        public TestRExtension(string caption)
        {
            Caption = caption;
        }

        public TestRExtension(int hhh)
        {
            HHH = hhh;
        }

        public TestRExtension(NC nC)
        {
            NC = nC;
        }

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            if (NC == NC.direct)
                return "Direct";

            if (Caption == "int")
                return "aaaa";
            return (double)200;
        }

        public string Caption { get; set; }
        public int HHH { get; set; }
        public NC NC { get; set; }

    }

}
