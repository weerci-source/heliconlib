using LiteGL.CommonSet;
using System.Collections.Generic;
using System.Windows;

namespace LiteGL.Compute
{
    public class Fields
    {
        /// <summary>
        /// Отображаемое имя поля
        /// </summary>
        public string Caption { get; set; }

        /// <summary>
        /// Ширина поля отображаемое в таблице
        /// </summary>
        public int Width { get; set; } = 110;

        /// <summary>
        /// Возможность отображения поля
        /// </summary>
        public Visibility Visible { get; set; } = Visibility.Collapsed;

        /// <summary>
        /// Доступность поля
        /// </summary>
        public bool Enabled { get; set; } = false;

        /// <summary>
        /// Возвращает поле по его типу
        /// </summary>
        /// <param name="cf"></param>
        /// <returns></returns>
        public Fields this[ComputeFields cf] => _Fields[cf];

        /// <summary>
        /// Поле скрывается
        /// </summary>
        /// <param name="cf">Тип поля</param>
        public void Hide(ComputeFields[] cf)
        {
            foreach (var item in cf)
            {
                _Fields[item].Caption = string.Empty;
                _Fields[item].Width = 0;
                _Fields[item].Visible = Visibility.Collapsed;
                _Fields[item].Enabled = false;
            }
            
        }

        private static Dictionary<ComputeFields, Fields> _Fields = new Dictionary<ComputeFields, Fields>
        {
            { ComputeFields.Locus, new Fields{ Caption = Common.Res.MainWindow_Locuses, Width = 100, Visible = Visibility.Collapsed, Enabled = false } },
            { ComputeFields.Zero, new Fields{ Caption =  PluggersRes.blend_name, Width = 110, Visible = Visibility.Collapsed, Enabled = false } },
            { ComputeFields.First, new Fields{ Caption =  PluggersRes.blend_allaged_person, Width = 105, Visible = Visibility.Collapsed, Enabled = false } },
            { ComputeFields.Second, new Fields{ Caption =  PluggersRes.blend_allaged_person, Width = 105, Visible = Visibility.Collapsed, Enabled = false } },
            { ComputeFields.Third, new Fields{ Caption =  PluggersRes.blend_allaged_person, Width = 105, Visible = Visibility.Collapsed, Enabled = false } },
            { ComputeFields.Fourth, new Fields{ Caption =  PluggersRes.blend_allaged_person, Width = 105, Visible = Visibility.Collapsed, Enabled = false } },
            { ComputeFields.Freq, new Fields{ Caption =  Common.Res.CompareWindow_FreqAllele, Width = 150, Visible = Visibility.Collapsed, Enabled = false } },
            { ComputeFields.Formula, new Fields{ Caption =  Common.Res.CompareWindow_Formula, Width = 210, Visible = Visibility.Collapsed, Enabled = false } },
            { ComputeFields.Result, new Fields{ Caption =  Common.Res.CompareWindow_Result, Width = 110, Visible = Visibility.Collapsed, Enabled = false } },
            { ComputeFields.ReversFormula, new Fields{ Caption =  Common.Res.CompareWindow_ReverseF, Width = 210, Visible = Visibility.Collapsed, Enabled = false } },
            { ComputeFields.Revers, new Fields{ Caption =  Common.Res.CompareWindow_ResultR_1, Width = 210, Visible = Visibility.Collapsed, Enabled = false } },
            { ComputeFields.P, new Fields{ Caption =  PluggersRes.r_method_option_p, Width = 110, Visible = Visibility.Visible, Enabled = true } },
            { ComputeFields.LR, new Fields{ Caption =  PluggersRes.r_method_option_lr, Width = 210, Visible = Visibility.Visible, Enabled = true } },
            { ComputeFields.PP, new Fields{ Caption =  PluggersRes.r_method_option_pp, Width = 210, Visible = Visibility.Visible, Enabled = true } },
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

}
