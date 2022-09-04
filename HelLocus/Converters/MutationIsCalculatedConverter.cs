using LiteGL.Core.Environment;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace HelLocus.Converters
{
    public class MutationIsManualConverter : IValueConverter
    {
        /// <summary>
        /// Если значение мутации вычисляемое - false, иначе - true
        /// </summary>
        /// <param name="value">Идентификатор локуса в базе данных</param>
        /// <returns>Если значение мутации вычисляемое - false, иначе - true</returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int locusId && locusId != 0)
                return !Mutations.Dic[new LKey { LId = locusId, PId = PEnviron.CurrentId }].Item4;

            return false;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
