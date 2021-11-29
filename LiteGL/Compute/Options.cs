using LiteGL.CommonSet;
using System.Collections.Generic;
using System.Linq;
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
        /// Определяет видимость способа расчета    
        /// </summary>
        public Visibility Visible { get; set; } = Visibility.Visible;

        /// <summary>
        /// Определяет доступность способа расчета
        /// </summary>
        public bool IsEnable { get; set; } = false;

    }

    public class Options
    {
        private Dictionary<ComputeOptionType, Option> _Options = new Dictionary<ComputeOptionType, Option>
        {
            {ComputeOptionType.P, new Option{ Caption = PluggersRes.r_method_direct, Type = ComputeOptionType.P} },
            {ComputeOptionType.LR, new Option{ Caption = PluggersRes.r_method_option_lr, Type = ComputeOptionType.LR} },
            {ComputeOptionType.PP, new Option{ Caption = PluggersRes.r_method_option_pp, Type = ComputeOptionType.PP} },
        };

        /// <summary>
        /// Скрывается или показывается определенная опция расчета
        /// </summary>
        /// <param name="op">Опция расчета, которую необходимо скрыть или сделать доступной</param>
        /// <param name="value">Если true - опция становиться доступной, если false - опция скрывается</param>
        public void Hide(ComputeOptionType[] op, bool value)
        {
            foreach (ComputeOptionType item in op)
                _Options[item].Visible = value ? Visibility.Visible : Visibility.Collapsed;
        }

        public void Enabled(ComputeOptionType[] op, bool value)
        {
            foreach (ComputeOptionType item in op)
                _Options[item].IsEnable = value;
        }

        /// <summary>
        /// Возвращает список всех доступных способов расчета
        /// </summary>
        public IEnumerable<Option> Items => _Options.Select(n => n.Value);

        public Option this[ComputeOptionType cot]
        {
            get
            {
                _Options.TryGetValue(cot, out Option options);
                return options;
            }
        }

        /// <summary>
        /// Возвращает выбранную опцию
        /// </summary>
        private Option _Active;
        public Option Active => _Active;

        public void SetActive(ComputeOptionType cot)
        {
            _Active = _Options.FirstOrDefault(n => n.Value.Type == cot).Value;
        }

        /// <summary>
        /// Возвращает true - если опция доступна для метода расчета
        /// </summary>
        /// <param name="cot">Способ расчета</param>
        /// <returns>True - если способ доступен, false - если не доступен</returns>
        public bool HasOption(ComputeOptionType cot)
        {
            return _Options[cot].IsEnable;
        }

    }

    /// <summary>
    /// Способ расчета
    /// </summary>
    public enum ComputeOptionType
    {
        P,
        LR,
        PP
    }
}
