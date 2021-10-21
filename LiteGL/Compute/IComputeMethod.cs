using LiteGL.CommonSet;
using LiteGL.Model;
using System.Collections.ObjectModel;
using System.Windows;

namespace LiteGL.Compute
{
    /// <summary>
    /// Метод расчета
    /// </summary>
    public interface IComputeMethod 
    {
        /// <summary>
        /// Код расчета, состоящий из следующих частей:
        /// 1. Метод рачаета: Смесь = 0, Родство 1
        /// 2. Поколение: 0 - ребенок, смесь. 1 - родитель, 2 - прародитель
        /// 3. Маркер: 0 - проверяемое лицо, 1 - предполагаемое лицо, 2 - известное лицо, 3 - неизвестное лицо
        /// </summary>
        string Code { get; }

        /// <summary>
        /// Код расчета в перечислении для отчетов и констант
        /// </summary>
        NC CodeNC { get; } 

        /// <summary>
        /// Показывает, ялвяется ли метод итерфейса предназначенным для расчета смесей
        /// </summary>
        bool IsBlend { get; }

        /// <summary>
        /// Имя метода расчета
        /// </summary>
        ComputeType Type { get; }

        /// <summary>
        /// Название метода, отображаемое в интерфейсе пользователя
        /// </summary>
        string Caption { get; }

        /// <summary>
        /// Определяет видимость поля
        /// </summary>
        /// <param name="field"></param>
        /// <returns></returns>
        Visibility IsVisible(string field);

        /// <summary>
        /// Если есть неизвестное лицо - возвращает false
        /// </summary>
        /// <param name="field"></param>
        /// <returns></returns>
        bool IsEnabled(string field);
        string FieldCaption(string field);


        ObservableCollection<ComputeProfile> Profiles { get; }

        /// <summary>
        /// Настройки расчета:
        /// Options[0]: P – вероятность случайного совпадения
        /// Options[1]: LR – отношение правдоподобия
        /// Options[2]: PP – вероятность идентичности /родства
        /// </summary>
        ObservableCollection<ComputeOptions> Options { get; }

        /// <summary>
        /// Количество профилей в коллекции Profiles
        /// </summary>
        int Count { get; }

        /// <summary>
        /// Порядковый номер метода в наборе методов
        /// </summary>
        double Ord { get; }

        /// <summary>
        /// Расчет вероятности 
        /// </summary>
        void Compute(ComputeTable ct);

    }

    public class ComputeProfile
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
                    case ComputeOptionType.lr:
                        return PluggersRes.r_method_option_lr;
                    case ComputeOptionType.pp:
                        return PluggersRes.r_method_option_pp;
                    default:
                        return PluggersRes.r_method_direct;
                }
            } 
        }

        public ComputeOptionType Type {get; set;}

        /// <summary>
        /// Если true - считать, false - не считать
        /// </summary>
        public bool Value { get; set; }
    }

    public enum ComputeOptionType
    {
        p,
        lr,
        pp
    }



    public enum ComputeType
    {
        #region blend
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
        /// Прямой метод расчета
        /// </summary>
        r_direct,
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
