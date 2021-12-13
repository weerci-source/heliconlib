using HLibCore.MVVM;
using HLibCore.Observer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Data.SQLite;
using System.Reflection;
using System.IO;
using System.Windows.Media;
using HLibCore.Extensions;

namespace HLibCore.Ordinary
{
    public class Settings : BaseNotify
    {
        private static readonly object syncRoot = new Object();
        private static Settings _Settings;
        public static Settings Get
        {
            get
            {
                lock (syncRoot)
                {
                    if (_Settings == null)
                    {
                        _Settings = new Settings();
                    }
                }
                return _Settings;
            }
        }

        private Dictionary<string, SettingRow> _Dic = new Dictionary<string, SettingRow>();

        public void Load()
        {
            using (SQLiteCommand cmd = Common.Connect.CreateCommand())
            {
                cmd.CommandText =
                    $"select name, value, type from HelSettings";
                using (SQLiteDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                        _Dic.Add(r[0].ToString(), new SettingRow { Name = r[0].ToString(), Value = r[1], Type = r[2].ToString() });
                }
                foreach (var prop in typeof(Settings).GetFields(BindingFlags.NonPublic | BindingFlags.Instance).Where(n => n.Name != "_Dic"))
                    prop.SetValue(this, Converters.ConvertSettings.Convert(_Dic[prop.Name.TrimStart('_')]));
            }
        }

        private int Update(string name, string value)
        {
            if (name == null)
                return 0;

            int result;
            using (SQLiteCommand cmd = Common.Connect.CreateCommand())
            {
                cmd.CommandText = "update HelSettings set value = @value where name = @name";
                cmd.Parameters.Add("@name", DbType.String).Value = name;
                cmd.Parameters.Add("@value", DbType.String).Value = value;

                result = cmd.ExecuteNonQuery();
            }

            Common.SysMessage.Start(new SysMessageInfo { MessageType = MessageType.EditSetting, obj = name, obj1 = value });

            return result;

        }

        private object getType(SettingRow row)
        {
            switch (row.Type)
            {
                case "string":
                    return row.Value;
                case "TimeSpan":
                    return new TimeSpan(Convert.ToInt64(row.Value));
                case "bool":
                    return Convert.ToBoolean(row.Value);
                case "color":
                    return new SolidColorBrush();
            }
            return null;
        }

        private string _Lang = string.Empty;
        /// <summary>
        /// User language
        /// </summary>
        public string Lang
        {
            get => _Lang;
            set
            {
                if (value != _Lang)
                {
                    Update("Lang", value);
                    _Lang = value;
                    OnPropertyChanged("Lang");
                }
            }
        }

        private TimeSpan _TimeCloseMessage;
        public TimeSpan TimeCloseMessage
        {
            get => _TimeCloseMessage;
            set
            {
                if (value != _TimeCloseMessage)
                {
                    Update("TimeCloseMessage", value.Ticks.ToString());
                    _TimeCloseMessage = value;
                    OnPropertyChanged("TimeCloseMessage");
                }
            }
        }

        private bool _ConfirtLocusDelete;
        public bool ConfirtLocusDelete
        {
            get => _ConfirtLocusDelete;
            set
            {
                Update("ConfirtLocusDelete", value.ToString());
                _ConfirtLocusDelete = value;
                OnPropertyChanged("ConfirtLocusDelete");
            }
        }

        private bool _ConfirmSynonymDelete;
        public bool ConfirmSynonymDelete
        {
            get => _ConfirmSynonymDelete;
            set
            {
                Update("ConfirmSynonymDelete", value.ToString());
                _ConfirmSynonymDelete = value;
                OnPropertyChanged("ConfirmSynonymDelete");
            }
        }

        private bool _ConfirmAlleleDelete;
        public bool ConfirmAlleleDelete
        {
            get => _ConfirmAlleleDelete;
            set
            {
                Update("ConfirmAlleleDelete", value.ToString());
                _ConfirmAlleleDelete = value;
                OnPropertyChanged("ConfirmAlleleDelete");
            }
        }

        private string _CommonExcelTemplate;
        public string CommonExcelTemplate
        {
            get => _CommonExcelTemplate;
            set
            {
                Update("CommonExcelTemplate", value);
                _CommonExcelTemplate = value;
                OnPropertyChanged("CommonExcelTemplate");
            }
        }

        private SolidColorBrush _ProfileColor;
        public SolidColorBrush ProfileColor
        {
            get => _ProfileColor;
            set
            {
                Update("ProfileColor", Converters.ConvertSettings.ConvertBack(value).ToString());
                _ProfileColor = value;
                OnPropertyChanged("ProfileColor");
            }
        }

        private SolidColorBrush _FromFileColor;
        public SolidColorBrush FromFileColor
        {
            get => _FromFileColor;
            set
            {
                Update("FromFileColor", Converters.ConvertSettings.ConvertBack(value).ToString());
                _FromFileColor = value;
                OnPropertyChanged("FromFileColor");
            }
        }

        private SolidColorBrush _ExpertColor;
        public SolidColorBrush ExpertColor
        {
            get => _ExpertColor;
            set
            {
                Update("ExpertColor", Converters.ConvertSettings.ConvertBack(value).ToString());
                _ExpertColor = value;
                OnPropertyChanged("ExpertColor");
            }
        }

        private SolidColorBrush _ControlColor;
        public SolidColorBrush ControlColor
        {
            get => _ControlColor;
            set
            {
                Update("ControlColor", Converters.ConvertSettings.ConvertBack(value).ToString());
                _ControlColor = value;
                OnPropertyChanged("ControlColor");
            }
        }

        private SolidColorBrush _WrongLocusAlleleColor;
        public SolidColorBrush WrongLocusAlleleColor
        {
            get => _WrongLocusAlleleColor;
            set
            {
                Update("WrongLocusAlleleColor", Converters.ConvertSettings.ConvertBack(value).ToString());
                _WrongLocusAlleleColor = value;
                OnPropertyChanged("WrongLocusAlleleColor");
            }
        }

        private SolidColorBrush _NotCalcColor;
        public SolidColorBrush NotCalcColor
        {
            get => _NotCalcColor;
            set
            {
                Update("NotCalcColor", Converters.ConvertSettings.ConvertBack(value).ToString());
                _NotCalcColor = value;
                OnPropertyChanged("NotCalcColor");
            }
        }

        private int _UnlimPosition;
        public int UnlimPosition
        {
            get => _UnlimPosition;
            set
            {
                Update("UnlimPosition", Converters.ConvertSettings.ConvertBack(value).ToString());
                _UnlimPosition = value;
                OnPropertyChanged("UnlimPosition");
            }
        }


        public string TempPathForReports => $@"{Path.GetTempPath()}C8450CDD19B746B2BF3ABB20DCBB08D1.lg";

    }

    public class SettingRow
    {
        public string Name { get; set; }
        public object Value { get; set; }
        public string Type { get; set; }
    }
}