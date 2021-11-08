using LiteGL.CommonSet;
using System;
using System.Collections.Generic;
using System.Windows.Markup;

namespace LiteGL.Compute
{
    public static class Fields
    {

        public static Dictionary<ComputeFields, int> Width = new Dictionary<ComputeFields, int>
        {
            { ComputeFields.Locus, 100 },
            { ComputeFields.Zero, 110 },
            { ComputeFields.First, 105 },
            { ComputeFields.Second, 105 },
            { ComputeFields.Third, 105 },
            { ComputeFields.Fourth, 105 },
            { ComputeFields.Freq, 150 },
            { ComputeFields.Formula, 210 },
            { ComputeFields.ReversFormula, 210 },
            { ComputeFields.Result, 110 },
            { ComputeFields.Revers, 110 },
        };

        public static Dictionary<ComputeFields, string> Caption = new Dictionary<ComputeFields, string>
        {
            { ComputeFields.Locus, Common.Res.MainWindow_Locuses },
            { ComputeFields.Zero, PluggersRes.blend_name },
            { ComputeFields.First, PluggersRes.blend_allaged_person },
            { ComputeFields.Second, PluggersRes.blend_allaged_person },
            { ComputeFields.Third, PluggersRes.blend_allaged_person },
            { ComputeFields.Fourth, PluggersRes.blend_allaged_person },
            { ComputeFields.Freq, Common.Res.CompareWindow_FreqAllele },
            { ComputeFields.Formula, Common.Res.CompareWindow_Formula},
            { ComputeFields.Result, Common.Res.CompareWindow_Result },
            { ComputeFields.ReversFormula, Common.Res.CompareWindow_ReverseF },
            { ComputeFields.Revers, Common.Res.CompareWindow_ResultR_1 },
            { ComputeFields.LR, PluggersRes.r_method_option_lr },
            { ComputeFields.P, PluggersRes.r_method_option_p },
            { ComputeFields.PP, PluggersRes.r_method_option_pp },
        };

    }

    /// <summary>
    /// Name of fields computering table
    /// </summary>
    public enum ComputeFields
    {
        Locus,
        Zero,
        First,
        Second,
        Third,
        Fourth,
        Freq,
        Formula,
        Result,
        ReversFormula,
        Revers,
        LR,
        P,
        PP
    }

    /// <summary>
    /// Type of returning value for fields MarkupExtension
    /// </summary>
    public enum Result
    {
        IsVisible,
        IsEnabled,
        Caption,
        Width
    }

}
