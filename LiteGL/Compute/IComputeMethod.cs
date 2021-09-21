using LiteGL.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        /// Показывает, ялвяется ли метод итерфейса предназначенным для расчета смесей
        /// </summary>
        bool IsBlend { get; }

        /// <summary>
        /// Имя метода расчета
        /// </summary>
        string Name { get; }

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

        /// <summary>
        /// Проверка на совпадение локсов
        /// </summary>
        bool CheckInclude(ComputeTable ct);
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
    
    }

}
