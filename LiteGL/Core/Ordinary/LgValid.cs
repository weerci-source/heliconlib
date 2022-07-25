using LiteGL.CommonSet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LIteGL.Core.Ordinary
{
    public class LgValid
    {
        public static bool CheckEmptyString(string propertyName, string value, LgValid valid)
        {
            bool res = string.IsNullOrEmpty(value);
            if (res)
                valid.AddError(propertyName, LgValid.ERR_EMPTY_STRING);
            else
                valid.RemoveError(propertyName, LgValid.ERR_EMPTY_STRING);

            return res;
        }

        public static bool CheckDouble(string propertyName, string value, LgValid valid)
        {
            bool res = Double.TryParse(value, out double d);
            if (!res)
                valid.AddError(propertyName, LgValid.ERR_NOT_DOUBLE);
            else
                valid.RemoveError(propertyName, LgValid.ERR_NOT_DOUBLE);

            return res;
        }

        public static bool CheckDoubleInterval(string propertyName, double value, double left, double right, LgValid valid)
        {
            bool res = value <= right && value >= left;
            if (!res)
                valid.AddError(propertyName, LgValid.ERR_FREQ_OUT_RANGE);
            else
                valid.RemoveError(propertyName, LgValid.ERR_FREQ_OUT_RANGE);

            return res;
        }


        public bool HasErrors => errors.Count > 0;

        public void AddError(string propertyName, string error)
        {
            if (!errors.ContainsKey(propertyName))
                errors[propertyName] = new List<string>();

            if (!errors[propertyName].Contains(error))
                errors[propertyName].Add(error);
        }

        public void RemoveError(string propertyName, string error)
        {
            if (errors.ContainsKey(propertyName) &&
                errors[propertyName].Contains(error))
            {
                errors[propertyName].Remove(error);
                if (errors[propertyName].Count == 0) errors.Remove(propertyName);
            }
        }

        public string Error(string propertyName)
        {
            return !errors.ContainsKey(propertyName) ? string.Empty : String.Join(Environment.NewLine, errors[propertyName]);
        }

        private readonly Dictionary<String, List<String>> errors = new Dictionary<string, List<string>>();

        public static string ERR_MIN_FREQ => PluggersRes.exception_min_freq;
        public static string ERR_EMPTY_STRING => PluggersRes.exception_emty_string;
        public static string ERR_NOT_DOUBLE => PluggersRes.exception_not_double;
        public static string ERR_FREQ_OUT_RANGE => PluggersRes.exception_freq_out_range;

    }
}
