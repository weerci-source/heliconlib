using LiteGL.Data;
using LiteGL.Model;
using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;

namespace LiteGL.CommonSet
{
    public static partial class Common
    {
        public static CommonSettings Settings => CommonSettings.Get;
        public static CommonRouting Routing => CommonRouting.Get;
        public static CommonHelp Help => CommonHelp.Get;
        public static CommonRes Res => CommonRes.Get;

        /// <summary>
        /// К локусу добавляет набор аллелей
        /// </summary>
        /// <param name="locusId">Идентификатор локуса в базе</param>
        /// <param name="AlleleIds">Список аллелей, включаемых в локус</param>
        /// <returns></returns>
        public static Locus BuildLocus(int locusId, int[] AlleleIds)
        {
            Locus locus = Fb.Locus.Load(locusId).FirstOrDefault();
            if (locus == null)
                return null;

            var alleles = locus.Allelies.Where(n => AlleleIds.Contains(n.Id));
            locus.Allelies = new ObservableCollection<Allele>(alleles);
            return locus;
        }

        /// <summary>
        /// Возвращает текущий десятичный разделитель системы
        /// </summary>
        public static double GetDouble(string str)
        {
            string separator = CultureInfo.CurrentCulture.NumberFormat.CurrencyDecimalSeparator;
            if (Double.TryParse(str, out double d))
                return d;
            else
                Double.TryParse(str.Replace('.', ',').Replace(",", separator), out d);

            return d;
        }

        /// <summary>
        /// Перевод арабских чисел в римские
        /// </summary>
        /// <param name="number">Арабское число</param>
        /// <returns>Римское </returns>
        public static string ToRoman(int number)
        {
            if ((number < 0) || (number > 3999)) throw new ArgumentOutOfRangeException("insert value betwheen 1 and 3999");
            if (number < 1) return String.Empty;
            if (number >= 1000) return "M" + ToRoman(number - 1000);
            if (number >= 900) return "CM" + ToRoman(number - 900);
            if (number >= 500) return "D" + ToRoman(number - 500);
            if (number >= 400) return "CD" + ToRoman(number - 400);
            if (number >= 100) return "C" + ToRoman(number - 100);
            if (number >= 90) return "XC" + ToRoman(number - 90);
            if (number >= 50) return "L" + ToRoman(number - 50);
            if (number >= 40) return "XL" + ToRoman(number - 40);
            if (number >= 10) return "X" + ToRoman(number - 10);
            if (number >= 9) return "IX" + ToRoman(number - 9);
            if (number >= 5) return "V" + ToRoman(number - 5);
            if (number >= 4) return "IV" + ToRoman(number - 4);
            if (number >= 1) return "I" + ToRoman(number - 1);
            throw new ArgumentOutOfRangeException("something bad happened");
        }
    }

}
