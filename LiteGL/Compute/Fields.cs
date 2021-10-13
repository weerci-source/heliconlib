using LiteGL.CommonSet;
using System;
using System.Collections.Generic;
using System.Windows.Markup;

namespace LiteGL.Compute
{
    public class Fields
    { 

        public static Dictionary<string, int> Width = new Dictionary<string, int>
        {
            { "Locus", 100 },
            { "Zero", 110 },
            { "First", 105 },
            { "Second", 105 },
            { "Third", 105 },
            { "Fourth", 105 },
            { "Freq", 150 },
            { "Formula", 210 },
            { "ReversFormula", 210 },
            { "Result", 110 },
            { "Revers", 110 },
        };

    public static Dictionary<string, string> Caption = new Dictionary<string, string>
        {
            { "Locus", Common.Res.MainWindow_Locuses },
            { "Zero", PluggersRes.blend_name },
            { "First", PluggersRes.blend_allaged_person },
            { "Second", PluggersRes.blend_allaged_person },
            { "Third", PluggersRes.blend_allaged_person },
            { "Fourth", PluggersRes.blend_allaged_person },
            { "Freq", Common.Res.CompareWindow_FreqAllele },
            { "Formula", Common.Res.CompareWindow_Formula},
            { "Result", Common.Res.CompareWindow_Result },
            { "ReversFormula", Common.Res.CompareWindow_ReverseF },
            { "Revers", Common.Res.CompareWindow_ResultR_1 },
            { "LR", PluggersRes.r_method_option_lr },
            { "P", PluggersRes.r_method_option_p },
            { "PP", PluggersRes.r_method_option_pp },
        };

}

/// <summary>
/// Name of fields computering table
/// </summary>
public enum Field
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
