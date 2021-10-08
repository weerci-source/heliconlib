using LiteGL.CommonSet;
using LiteGL.Model;
using System.Collections.ObjectModel;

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
        /// Показывает, что расчет содержит значения для отношения гипотез
        /// </summary>
        bool IsLR { get; set; }

        /// <summary>
        /// Показывает, что расчет содержит PP – вероятность идентичности /родства
        /// </summary>
        bool IsPP { get; set; }

        /// <summary>
        /// Имя метода расчета
        /// </summary>
        ComputeType Type { get; }

        /// <summary>
        /// Название метода, отображаемое в интерфейсе пользователя
        /// </summary>
        string Caption { get; set; }

        ObservableCollection<ComputeProfile> Profiles { get; }

        /// <summary>
        /// Количество профилей в коллекции Profiles
        /// </summary>
        int Count { get; }

        /// <summary>
        /// Порядковый номер метода в наборе методов
        /// </summary>
        double Ord { get; set; }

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


        #endregion
    }

}
