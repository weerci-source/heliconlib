using LiteGL.CommonSet;
using System.Collections.Generic;
using System.Windows;

namespace LiteGL.Compute
{
    public class Field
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
        public Visibility Visible { get; set; } = Visibility.Visible;

        /// <summary>
        /// Доступность поля
        /// </summary>
        public bool Enabled { get; set; } = true;

    }

    public class Fields
    {
        private Dictionary<ComputeFields, Field> _Fields = new Dictionary<ComputeFields, Field>
        {
            { ComputeFields.Locus, new Field{ Caption = Common.Res.MainWindow_Locuses, Width = 100} },
            { ComputeFields.Zero, new Field{ Caption =  PluggersRes.blend_name, Width = 110} },
            { ComputeFields.First, new Field{ Caption =  PluggersRes.blend_allaged_person, Width = 105} },
            { ComputeFields.Second, new Field{ Caption =  PluggersRes.blend_allaged_person, Width = 105 } },
            { ComputeFields.Third, new Field{ Caption =  PluggersRes.blend_allaged_person, Width = 105 } },
            { ComputeFields.Fourth, new Field{ Caption =  PluggersRes.blend_allaged_person, Width = 105 } },
            { ComputeFields.Freq, new Field{ Caption =  Common.Res.CompareWindow_FreqAllele, Width = 150 } },
            { ComputeFields.Formula, new Field{ Caption =  Common.Res.CompareWindow_Formula, Width = 210 } },
            { ComputeFields.Result, new Field{ Caption =  Common.Res.CompareWindow_Result, Width = 110 } },
            { ComputeFields.ReversFormula, new Field{ Caption =  Common.Res.CompareWindow_ReverseF, Width = 210 } },
            { ComputeFields.Revers, new Field{ Caption =  Common.Res.CompareWindow_ResultR_1, Width = 210 } },
            { ComputeFields.P, new Field{ Caption =  PluggersRes.r_method_option_p, Width = 110 } },
            { ComputeFields.LR, new Field{ Caption =  PluggersRes.r_method_option_lr, Width = 210 } },
            { ComputeFields.PP, new Field{ Caption =  PluggersRes.r_method_option_pp, Width = 210 } },
        };

        /// <summary>
        /// Возвращает поле по его типу
        /// </summary>
        /// <param name="cf"></param>
        /// <returns></returns>
        public Field this[ComputeFields cf] => _Fields[cf];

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

        public void UnEnabled(ComputeFields[] cf)
        {
            foreach (var item in cf)
            {
                _Fields[item].Width = 0;
                _Fields[item].Enabled = false;
            }
        }
    }

    /// <summary>
    /// Name of fields computering table
    /// </summary>
    public enum ComputeFields
    {
        Locus = 0,
        Zero = 1,
        First = 2,
        Second = 3,
        Third = 4,
        Fourth = 5,
        Freq = 6,
        Formula = 7,
        Result = 8,
        ReversFormula = 9,
        Revers = 10,
        LR = 11,
        P = 12,
        PP = 13
    }

}
