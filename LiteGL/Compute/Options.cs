using LiteGL.CommonSet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace LiteGL.Compute
{
    /// <summary>
    /// Способы расчета (P, LR, PP)
    /// </summary>
    public class Option
    {
        /// <summary>
        /// Наименование способа расчета
        /// </summary>
        public string Caption { get; set; } = PluggersRes.r_method_direct;

        /// <summary>
        /// Тип способа расчета
        /// </summary>
        public ComputeOptionType Type { get; set; } = ComputeOptionType.P;

        /// <summary>
        /// Показывает, что способ расчета активен
        /// </summary>
        public bool Value { get; set; } = false;

        /// <summary>
        /// Показывает доступность для метод данного способа расчета    
        /// </summary>
        public Visibility Visible { get; set; } = Visibility.Visible;

    }

    public class Options
    {
        /// <summary>
        /// Скрывается или показывается определенная опция расчета
        /// </summary>
        /// <param name="op">Опция расчета, которую необходимо скрыть или сделать доступной</param>
        /// <param name="value">Если true - опция становиться доступной, если false - опция скрывается</param>
        public void Hide(ComputeOptionType[] op, bool value)
        {
            foreach (var item in op)
                _Options[item].Visible = Visibility.Collapsed;
        }

        private Dictionary<ComputeOptionType, Option> _Options = new Dictionary<ComputeOptionType, Option>
        {
            {ComputeOptionType.P, new Option{ Caption = PluggersRes.r_method_direct, Type = ComputeOptionType.P, Value = true} },
            {ComputeOptionType.LR, new Option{ Caption = PluggersRes.r_method_option_lr, Type = ComputeOptionType.LR, Value = false} },
            {ComputeOptionType.PP, new Option{ Caption = PluggersRes.r_method_option_pp, Type = ComputeOptionType.PP, Value = false} },
        };

        /// <summary>
        /// Возвращает список всех доступных способов расчета
        /// </summary>
        public IEnumerable<Option> Items => _Options.Select(n => n.Value).Where(n => n.Visible == Visibility.Visible);

        public Option this[ComputeOptionType cot]
        {
            get
            {
                _Options.TryGetValue(cot, out Option options);
                return options;
            }
        }

        /// <summary>
        /// Возвращает true - если метод расчета имеет соответствующюю опцию
        /// </summary>
        /// <param name="cot">Способ расчета</param>
        /// <returns>True - если способ доступен, false - если не доступен</returns>
        public bool HasOption(ComputeOptionType cot)
        {
            return _Options[cot].Visible == Visibility.Visible;
        }

    }

    /// <summary>
    /// Тип способа расчета
    /// </summary>
    public enum ComputeOptionType
    {
        P,
        LR,
        PP
    }
}
