using LiteGL.CommonSet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Markup;

namespace LiteGL.Compute
{
    public class Fields : MarkupExtension
    {
        public Fields() { }

        public Fields(IComputeMethod method, Field field, Result result)
        {
            Method = method;
            Field = field;
            Result = result;
        }

        #region Properties

        /// <summary>
        /// Method of computing
        /// </summary>
        public IComputeMethod Method { get; set; }

        /// <summary>
        /// Field of computing table
        /// </summary>
        public Field Field { get; set; }

        public Result Result { get; set; }

        #endregion

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            switch (Result)
            {
                case Result.IsVisible:
                    return Method.IsVisible(Field);
                case Result.IsEnabled:
                    return Method.IsEnabled(Field);
                case Result.Caption:
                    return Method.FieldCaption(Field);
                case Result.Width:
                    Fields.Width.TryGetValue(Field, out int i);
                    return i;
                default:
                    return string.Empty;
            }
        }

        public static Dictionary<Field, int> Width = new Dictionary<Field, int>
        {
            { Field.Locus, 100 },
            { Field.Zero, 110 },
            { Field.First, 105 },
            { Field.Second, 105 },
            { Field.Third, 105 },
            { Field.Fourth, 105 },
            { Field.Freq, 150 },
            { Field.Formula, 210 },
            { Field.ReversFormula, 210 },
            { Field.Result, 110 },
            { Field.Revers, 110 },
        };

        public static Dictionary<Field, string> Caption = new Dictionary<Field, string>
        {
            { Field.Locus, Common.Res.MainWindow_Locuses },
            { Field.Zero, PluggersRes.blend_name },
            { Field.First, PluggersRes.blend_allaged_person },
            { Field.Second, PluggersRes.blend_allaged_person },
            { Field.Third, PluggersRes.blend_allaged_person },
            { Field.Fourth, PluggersRes.blend_allaged_person },
            { Field.Freq, Common.Res.CompareWindow_FreqAllele },
            { Field.Formula, Common.Res.CompareWindow_Formula},
            { Field.Result, Common.Res.CompareWindow_Result },
            { Field.ReversFormula, Common.Res.CompareWindow_ReverseF },
            { Field.Revers, Common.Res.CompareWindow_ResultR_1 },
            { Field.LR, PluggersRes.r_method_option_lr },
            { Field.P, PluggersRes.r_method_option_p },
            { Field.PP, PluggersRes.r_method_option_pp },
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
