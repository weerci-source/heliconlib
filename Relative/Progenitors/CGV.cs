using LiteGL.CommonSet;
using LiteGL.Compute;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;

namespace Relative.Progenitors
{
    [Export(typeof(IComputeMethod))]
    /// <summary>
    /// Ребенок, бабушка (дедушка) и проверяемый родитель ребенка (P) — [1] стр.48
    /// </summary>
    public class CGV : IComputeMethod
    {
        public CGV()
        {
            Fields[ComputeFields.Zero].Caption = PluggersRes.r_child;
            Fields[ComputeFields.First].Caption = PluggersRes.r_grandparent_name;
            Fields[ComputeFields.Second].Caption = PluggersRes.r_verified_name;
            Fields.Hide(new ComputeFields[] { ComputeFields.Third, ComputeFields.Fourth, ComputeFields.Revers, ComputeFields.ReversFormula });

            Options.Enabled(new ComputeOptionType[] { ComputeOptionType.P }, true);

            Caption = PluggersRes.r_child_grand_verifed;
            Type = RelativeCommon.TypeOfCompute.r_child_grand_verifed;
            Ord = RelativeCommon.Ord.CGV_ORD;

            Profiles = new ObservableCollection<ComputeProfile>
            {
                new ComputeProfile{ Caption = PluggersRes.r_child},
                new ComputeProfile{ Caption = PluggersRes.r_grandparent_name},
                new ComputeProfile{ Caption = PluggersRes.r_verified_name},
            };
        }

    }
}
