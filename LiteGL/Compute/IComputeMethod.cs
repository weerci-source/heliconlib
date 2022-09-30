using LiteGL.CommonSet;
using LiteGL.Data;
using LiteGL.Model;
using LiteGL.Reports;
using LiteGL.Research;
using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace LiteGL.Compute
{
    /// <summary>
    /// Метод расчета
    /// </summary>
    public class IComputeMethod : BaseNotify
    {
        public virtual void AddLastRow(ComputeTable ct) { }
        /// <summary>
        /// Название метода, отображаемое в интерфейсе пользователя
        /// </summary>
        public string Caption { get; set; }

        /// <summary>
        /// Имя метода расчета
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// Указатель группы в которую включен метод
        /// </summary>
        public int Group { get; set; }

        /// <summary>
        /// Профили участвующие в расчете
        /// </summary>
        public ObservableCollection<ComputeProfile> Profiles { get; set; } = new ObservableCollection<ComputeProfile>();

        /// <summary>
        /// Настройки расчета:
        /// Options[0]: P – вероятность случайного совпадения
        /// Options[1]: LR – отношение правдоподобия
        /// Options[2]: PP – вероятность идентичности /родства
        /// </summary>
        public virtual Options Options { get; set; } = new Options();

        public virtual ComputeOptionType CurrentOptionType => Options.Items.FirstOrDefault(n => n.Value == true).Type;

        /// <summary>
        /// Поля участвующие в расчете
        /// </summary>
        public virtual Fields Fields { get; set; } = new Fields();

        /// <summary>
        /// Порядковый номер метода в наборе методов
        /// </summary>
        public double Ord { get; set; }
        
        /// <summary>
        /// Таблица результатов в формате rtf
        /// </summary>
        public string Tab { get; set; }

        /// <summary>
        /// Дополнение к типу отчета, для идентификации шаблона выгрузки отчета с учетом опций расчета
        /// </summary>
        public string ReportOption { get; set; } = "";

        /// <summary>
        /// Расчет вероятности 
        /// </summary>
        public virtual void Compute(ComputeTable ct) 
        { 
        }

        /// <summary>
        /// Выгружается отчет в rtf
        /// </summary>
        /// <param name="text">Текст шаблона отечета</param>
        public virtual void Report(ComputeTable ct) 
        {
            new ReportToWord().Upload(Fb.Dictionary.LoadReportTemplate(Type)?
                        .Replace(ReportToWord.D_TAB, ComputeReports.getTableCognation(ct, this))
                        .Replace(ReportToWord.D_RES, RtfExcelOut.DoubleToReport(ct.Direct))
                        .Replace(ReportToWord.D_INVERS, RtfExcelOut.DoubleToReport(ct.Reverse))
                        .Replace(ReportToWord.D_PROFILE_1, this.Profiles[1]?.Profile?.Name)
                        .Replace(ReportToWord.D_PROFILE_2, this.Profiles[2]?.Profile?.Name)
                        .Replace(ReportToWord.D_PROFILE_4, this.Profiles[3]?.Profile?.Name)
                        .Replace(ReportToWord.D_PROFILE_0, this.Profiles[0]?.Profile?.Name)
                        .Replace(ReportToWord.D_LR, RtfExcelOut.DoubleToReport(ct.LR)));
        }
    }

    public class ComputeProfile : BaseNotify
    {
        /// <summary>
        /// Название отображаемое в интерфейсе пользователя
        /// </summary>
        public string Caption { get; set; }

        /// <summary>
        /// Профиль
        /// </summary>
        public Profile Profile { get; set; }

        /// <summary>
        /// Флаг показывает, что профиль является профилем неизвестного лица
        /// </summary>
        public bool IsUnknown { get; set; } = false;

    }

    public class ComputeOptions
    {
        /// <summary>
        /// Название опции расчета: P – вероятность случайного совпадения, LR – отношение правдоподобия, PP – вероятность идентичности /родства
        /// </summary>
        public string Caption
        {
            get
            {
                switch (Type)
                {
                    case ComputeOptionType.LR:
                        return PluggersRes.r_method_option_lr;
                    case ComputeOptionType.PP:
                        return PluggersRes.r_method_option_pp;
                    default:
                        return PluggersRes.r_method_direct;
                }
            }
        }

        public ComputeOptionType Type { get; set; }

        /// <summary>
        /// Если true - считать, false - не считать
        /// </summary>
        public bool Value { get; set; }
    }

   
    public enum ComputeType
    {
        #region blend
        // <summary>
        /// Прямой метод расчета
        /// </summary>
        r_direct,
        /// <summary>
        /// Смесь двух лиц: два предполагаемых лица
        /// </summary>
        b_allaged_alleged,
        /// <summary>
        /// Смесь двух лиц: одно известное, одно предполагаемое
        /// </summary>
        b_known_alleged,
        /// <summary>
        /// Смесь двух лиц: одно предполагаемое, одно неизвестное
        /// </summary>
        b_alleged_unknown,
        /// <summary>
        /// Смесь трех лиц: три предполагаемых лица
        /// </summary>
        b_alleged_alleged_alleged,
        /// <summary>
        /// Смесь трех лиц: одно известное и два предполагаемых
        /// </summary>
        b_known_alleged_alleged,
        /// <summary>
        /// Смесь трех лиц: известное, предполагаемое и неизвестное
        /// </summary>
        b_known_alleged_unknown,
        /// <summary>
        /// Смесь трех лиц: предполагаемое и два неизвестных
        /// </summary>
        b_alleged_unknown_unknown,
        /// <summary>
        /// Смесь трех лиц: два предполагаемых и одно неизвестное
        /// </summary>
        b_alleged_alleged_unknown,

        #endregion

        #region Relative
        
        /// <summary>
        /// Ребенок и один предполагаемый родитель
        /// </summary>
        r_child_alleged,
        /// <summary>
        /// Ребенок и два предполагаемых родителя
        /// </summary>
        r_child_alleged_alleged,
        /// <summary>
        /// Два ребенка и один предполагаемый родитель
        /// </summary>
        r_child_child_alleged,
        /// <summary>
        /// Три ребенка и один предполагаемый родитель
        /// </summary>
        r_child_child_child_alleged,
        /// <summary>
        /// Ребенок, один известный и один предполагаемый родитель
        /// </summary>
        r_child_known_alleged,
        /// <summary>
        /// Двое детей, один известный и один предполагаемый родитель
        /// </summary>
        r_child_child_known_alleged,
        /// <summary>
        /// Трое детей, один исзвествный и один предполагаемый родитель
        /// </summary>
        r_child_child_child_known_alleged,
        /// <summary>
        /// Двое детей и два предполагаемых родителя
        /// </summary>
        r_child_child_alleged_alleged,
        /// <summary>
        /// Трое детей и два предполагаемых родителя
        /// </summary>
        r_child_child_child_alleged_alleged,
        /// <summary>
        /// Ребенок, бабушка(дудушка), проверяемый родитель
        /// </summary>
        r_child_grand_verifed,
        /// <summary>
        /// Ребенок, известный родитель, бабушка(дедушка), проверяемый родитель
        /// </summary>
        r_child_known_grand_verified,
        #endregion
    }

}
