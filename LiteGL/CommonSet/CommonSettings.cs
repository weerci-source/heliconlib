using System;
using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Navigation;

namespace LiteGL.CommonSet
{
    public class CommonSettings : BaseNotify, IDataErrorInfo
    {
        private static readonly object syncRoot = new Object();
        private static CommonSettings _CommonSettings;
        public static CommonSettings Get
        {
            get
            {
                lock (syncRoot)
                {
                    if (_CommonSettings == null)
                    {
                        _CommonSettings = new CommonSettings();
                        _CommonSettings.Load();
                    }
                }
                return _CommonSettings;
            }
        }

        public void Load()
        {
            SettingSerialize s = SettingSerialize.Load();
            if (s != null)
            {
                // Confirms
                EnableConfirmLocusAllDelete = s.EnableConfirmLocusAllDelete;
                EnableConfirmAlleleAllDelete = s.EnableConfirmAlleleAllDelete;
                EnableConfirmLocusDelete = s.EnableConfirmLocusDelete;
                EnableConfirmAlleleDelete = s.EnableConfirmAlleleDelete;
                EnableConfirmProfileDelete = s.EnableConfirmProfileDelete;
                EnableConfirmSynonymDelete = s.EnableConfirmSynonymDelete;
                EnableConfirmPopulationDelete = s.EnableConfirmPopulationDelete;

                // Color
                PControl = new SolidColorBrush(s.PControl);
                PFromFile = new SolidColorBrush(s.PFromFile);
                PCreated = new SolidColorBrush(s.PCreated);
                PControl = new SolidColorBrush(s.PControl);
                PExpert = new SolidColorBrush(s.PExpert);
                PEqualProfile = new SolidColorBrush(s.PEqualProfile);
                PEqualAllele = new SolidColorBrush(s.PEqualAllele);
                PNotEqualAllele = new SolidColorBrush(s.PNotEqualAllele);
                PWrongLocusAllele = new SolidColorBrush(s.PWrongLocusAllele);
                PNotCalcLocus = new SolidColorBrush(s.PNotCalcLocus);

                // Visible profiles
                VisibleControl = s.VisbleControl;
                VisibleExpert = s.VisibleExpert;
                VisibleProfile = s.VisibleProfile;

                // Interface
                VisibleMenu = s.VisbleMenu;
                VisibleToolBar = s.VisibleToolBar;
                VisibleStatusBar = s.VisibleStatusBar;
                VisibleNewProject = Common.Routing.BoolToCollapsed(s.VisibleNewProject);
                VisibleLoadProject = Common.Routing.BoolToCollapsed(s.VisibleLoadProject);
                VisibleSaveProject = Common.Routing.BoolToCollapsed(s.VisibleSaveProject);
                VisibleOpenProfile = Common.Routing.BoolToCollapsed(s.VisibleOpenProfile);
                VisibleLoadProfile = Common.Routing.BoolToCollapsed(s.VisibleLoadProfile);
                VisibleAddProfile = Common.Routing.BoolToCollapsed(s.VisibleAddProfile);
                VisibleEditProfile = Common.Routing.BoolToCollapsed(s.VisibleEditProfile);
                VisibleDeleteProfile = Common.Routing.BoolToCollapsed(s.VisibleDeleteProfile);
                VisibleGenTable = Common.Routing.BoolToCollapsed(s.VisibleGenTable);
                VisibleCompare = Common.Routing.BoolToCollapsed(s.VisibleCompare);
                VisibleCognation = Common.Routing.BoolToCollapsed(s.VisibleCognation);
                VisibleBlend = Common.Routing.BoolToCollapsed(s.VisibleBlend);
                VisibleSettings = Common.Routing.BoolToCollapsed(s.VisibleSettings);
                VisibleLocus = Common.Routing.BoolToCollapsed(s.VisibleLocus);
                VisibleExpertButton = Common.Routing.BoolToCollapsed(s.VisibleExpertButton);
                VisibleHelp = Common.Routing.BoolToCollapsed(s.VisibleHelp);

                // Setting
                AdminTimeElapsed = s.AdminTimeElapsed == 0 ? ADMIN_TIME_ELAPSED : s.AdminTimeElapsed;
                ModerTimeElapsed = s.ModerTimeElapsed == 0 ? MODER_TIME_ELAPSED : s.ModerTimeElapsed;
                Lang = s.Lang;
                UserMessageElapsed = s.UserMessageElapsed;

                // Calculation
                Pmin = s.Pmin;
                MutationCount = s.MutationCount;
                DecimalPlaceCount = s.DecimalPlaceCount;
                ViewResult = s.ViewResult;
                CalcAvg = s.CalcAvg;
            }
            else // Set value by default
            {
                // Confirms
                enableConfirmAlleleAllDelete = endableConfirmLocusAllDelete = enableConfirmProfileDelete =
                enableConfirmAlleleDelete = endableConfirmLocusDelete = EnableConfirmSynonymDelete = EnableConfirmPopulationDelete = true;

                // Color
                RestoreColor();

                // Visible profiles
                VisibleControl = VisibleExpert = VisibleProfile = true;

                // Interface
                VisibleMenu = VisibleToolBar = VisibleStatusBar = true;
                VisibleNewProject = VisibleLoadProject = VisibleSaveProject = VisibleLoadProfile =
                VisibleOpenProfile = VisibleAddProfile = VisibleEditProfile = VisibleDeleteProfile =
                VisibleGenTable = VisibleCompare = VisibleCognation = VisibleBlend = VisibleSettings =
                VisibleLocus = VisibleExpertButton = VisibleHelp = Visibility.Visible;

                // Setting
                AdminTimeElapsed = ADMIN_TIME_ELAPSED;
                ModerTimeElapsed = MODER_TIME_ELAPSED;
                Lang = LANG_DEFAULT;
                UserMessageElapsed = TIME_CLOSE_MESSAGE;

                // Calculation
                Pmin = true;
                MutationCount = MUTATION_COUNT;
                DecimalPlaceCount = 3;
                ViewResult = 4;
                CalcAvg = 1;
            }
        }

        /// <summary>
        /// Сохраняет проекты на локальном диске
        /// </summary>        
        public void Save()
        {
            new SettingSerialize().SaveSetting(this);
        }

        #region Confirms settings

        /// <summary>
        /// Устанавливается подтверждение на удаление локуса для всех пользователей
        /// </summary>
        private bool endableConfirmLocusAllDelete;
        public bool EnableConfirmLocusAllDelete { get => endableConfirmLocusAllDelete; set { endableConfirmLocusAllDelete = value; OnPropertyChanged("EnableConfirmLocusAllDelete"); } }

        /// <summary>
        /// Устанавливается подтверждение на удаление аллели для всех пользователей
        /// </summary>
        private bool enableConfirmAlleleAllDelete;
        public bool EnableConfirmAlleleAllDelete { get => enableConfirmAlleleAllDelete; set { enableConfirmAlleleAllDelete = value; OnPropertyChanged("EnableConfirmAlleleAllDelete"); } }

        /// <summary>
        /// Устанавливается подтверждение на удаление локуса
        /// </summary>
        private bool endableConfirmLocusDelete;
        public bool EnableConfirmLocusDelete { get => endableConfirmLocusDelete; set { endableConfirmLocusDelete = value; OnPropertyChanged("EnableConfirmLocusDelete"); } }

        /// <summary>
        /// Устанавливается подтверждение на удаление аллали
        /// </summary>
        private bool enableConfirmAlleleDelete;
        public bool EnableConfirmAlleleDelete { get => enableConfirmAlleleDelete; set { enableConfirmAlleleDelete = value; OnPropertyChanged("EnableConfirmAlleleDelete"); } }

        /// <summary>
        /// Устанавливается подтверждение на удаление профиля
        /// </summary>
        private bool enableConfirmProfileDelete;
        public bool EnableConfirmProfileDelete { get => enableConfirmProfileDelete; set { enableConfirmProfileDelete = value; OnPropertyChanged("EnableConfirmProfileDelete"); } }

        /// <summary>
        /// Устанавливается подтверждение на удаление синонима
        /// </summary>
        private bool enableConfirmSynonymDelete;
        public bool EnableConfirmSynonymDelete { get => enableConfirmSynonymDelete; set { enableConfirmSynonymDelete = value; OnPropertyChanged("EnableConfirmSynonymDelete"); } }

        /// <summary>
        /// Устанавливается подтверждение на удаление популяции
        /// </summary>
        private bool enableConfirmPopulationDelete;
        public bool EnableConfirmPopulationDelete { get => enableConfirmPopulationDelete; set { enableConfirmPopulationDelete = value; OnPropertyChanged("EnableConfirmPopulationDelete"); } }


        #endregion

        #region Collor settings

        /// <summary>
        /// Цвет для профиля загруженного из файла
        /// </summary>
        private SolidColorBrush pFromFile;
        public SolidColorBrush PFromFile { get => pFromFile; set { pFromFile = value; OnPropertyChanged("PFromFile"); } }

        /// <summary>
        /// Цвет для профиля созданного вручную
        /// </summary>
        private SolidColorBrush pCreated;
        public SolidColorBrush PCreated { get => pCreated; set { pCreated = value; OnPropertyChanged("PCreated"); } }

        /// <summary>
        /// Цвет для пофиля эксперта
        /// </summary>
        private SolidColorBrush pExpert;
        public SolidColorBrush PExpert { get => pExpert; set { pExpert = value; OnPropertyChanged("PExpert"); } }

        /// <summary>
        /// Цвет для контроля
        /// </summary>
        private SolidColorBrush pControl;
        public SolidColorBrush PControl { get => pControl; set { pControl = value; OnPropertyChanged("PControl"); } }

        /// <summary>
        /// Цвет для совпавших профилей
        /// </summary>
        private SolidColorBrush pEqualProfile;
        public SolidColorBrush PEqualProfile { get => pEqualProfile; set { pEqualProfile = value; OnPropertyChanged("PEqualProfile"); } }

        /// <summary>
        /// Цвет для совпавших аллелей
        /// </summary>
        private SolidColorBrush pEqualAllele;
        public SolidColorBrush PEqualAllele { get => pEqualAllele; set { pEqualAllele = value; OnPropertyChanged("PEqualAllele"); } }

        /// <summary>
        /// Цвет для совпавших не совпавших аллелей
        /// </summary>
        private SolidColorBrush pNotEqualAllele;
        public SolidColorBrush PNotEqualAllele { get => pNotEqualAllele; set { pNotEqualAllele = value; OnPropertyChanged("PNotEqualAllele"); } }

        /// <summary>
        /// Цвет для неправильных локусов и аллелей
        /// </summary>
        private SolidColorBrush pWrongLocusAllele;
        public SolidColorBrush PWrongLocusAllele { get => pWrongLocusAllele; set { pWrongLocusAllele = value; OnPropertyChanged("PWrongLocusAllele"); } }

        /// <summary>
        /// Цвет для локусов не участвующих в расчете
        /// </summary>
        private SolidColorBrush pNotCalcLocus;
        public SolidColorBrush PNotCalcLocus { get => pNotCalcLocus; set { pNotCalcLocus = value; OnPropertyChanged("PNotCalcLocus"); } }

        /// <summary>
        /// Восстанавливаются значения цветов по умолчанию
        /// </summary>
        public void RestoreColor()
        {
            PFromFile = new SolidColorBrush(Colors.Black);
            PCreated = new SolidColorBrush(Colors.DarkGray);
            PExpert = new SolidColorBrush(Colors.Green);
            PControl = new SolidColorBrush(Colors.Blue);
            PEqualProfile = new SolidColorBrush(Colors.Red);
            PEqualAllele = new SolidColorBrush(Colors.GreenYellow);
            PNotEqualAllele = new SolidColorBrush(Colors.Pink);
            PWrongLocusAllele = new SolidColorBrush(Colors.Salmon);
            PNotCalcLocus = new SolidColorBrush(Colors.DarkGray);
        }

        #endregion

        #region Visible profiles

        /// <summary>
        /// Определяет видимость профилей с типом Контроль
        /// </summary>
        private bool _VisbleControl;
        public bool VisibleControl { get => _VisbleControl; set { _VisbleControl = value; OnPropertyChanged("VisbleControl"); } }

        /// <summary>
        /// Определяет видимость профилей с типом Эксперт
        /// </summary>
        private bool _VisibleExpert;
        public bool VisibleExpert { get => _VisibleExpert; set { _VisibleExpert = value; OnPropertyChanged("VisibleExpert"); } }

        /// <summary>
        /// Определяет видимость профилей с типом Профиль
        /// </summary>
        private bool _VisibleProfile;
        public bool VisibleProfile { get => _VisibleProfile; set { _VisibleProfile = value; OnPropertyChanged("VisibleProfile"); } }

        #endregion

        #region Interface

        /// <summary>
        /// Определяет видимость меню
        /// </summary>
        private bool _VisibleMenu;
        public bool VisibleMenu { get => _VisibleMenu; set { _VisibleMenu = value; OnPropertyChanged("VisibleMenu"); } }

        /// <summary>
        /// Определяет видимость панели кнопок
        /// </summary>
        private bool _VisibleToolBar;
        public bool VisibleToolBar { get => _VisibleToolBar; set { _VisibleToolBar = value; OnPropertyChanged("VisibleToolBar"); } }

        /// <summary>
        /// Определяет видимость строки состояния
        /// </summary>
        private bool _VisibleStatusBar;
        public bool VisibleStatusBar { get => _VisibleStatusBar; set { _VisibleStatusBar = value; OnPropertyChanged("VisibleStatusBar"); } }

        /// <summary>
        /// Определяет видимость кнопки Новый проект
        /// </summary>
        private Visibility _VisibleNewProject;
        public Visibility VisibleNewProject { get => _VisibleNewProject; set { _VisibleNewProject = value; OnPropertyChanged("VisibleNewProject"); } }
        public bool NewProjectChecked
        {
            get
            {
                return _VisibleNewProject == Visibility.Visible;
            }
            set
            {
                _VisibleNewProject = value == true ? Visibility.Visible : Visibility.Collapsed;
                OnPropertyChanged("VisibleNewProject");
            }
        }

        /// <summary>
        /// Определяет видимость кнопки Новый проект
        /// </summary>
        private Visibility _VisibleLoadProject;
        public Visibility VisibleLoadProject { get => _VisibleLoadProject; set { _VisibleLoadProject = value; OnPropertyChanged("VisibleLoadProject"); } }
        public bool LoadProjectChecked
        {
            get
            {
                return _VisibleLoadProject == Visibility.Visible;
            }
            set
            {
                _VisibleLoadProject = value ? Visibility.Visible : Visibility.Collapsed;
                OnPropertyChanged("VisibleLoadProject");
            }
        }

        /// <summary>
        /// Определяет видимость кнопки Сохранить проект
        /// </summary>
        private Visibility _VisibleSaveProject;
        public Visibility VisibleSaveProject { get => _VisibleSaveProject; set { _VisibleSaveProject = value; OnPropertyChanged("VisibleSaveProject"); } }
        public bool SaveProjectChecked
        {
            get
            {
                return _VisibleSaveProject == Visibility.Visible;
            }
            set
            {
                _VisibleSaveProject = value == true ? Visibility.Visible : Visibility.Collapsed;
                OnPropertyChanged("VisibleSaveProject");
            }
        }

        /// <summary>
        /// Определяет видимость кнопки Открыть профиль
        /// </summary>
        private Visibility _VisibleOpenProfile;
        public Visibility VisibleOpenProfile { get => _VisibleOpenProfile; set { _VisibleOpenProfile = value; OnPropertyChanged("VisibleOpenProfile"); } }
        public bool OpenProfileChecked
        {
            get
            {
                return _VisibleOpenProfile == Visibility.Visible;
            }
            set
            {
                _VisibleOpenProfile = value ? Visibility.Visible : Visibility.Collapsed;
                OnPropertyChanged("VisibleOpenProfile");
            }
        }

        /// <summary>
        /// Определяет видимость кнопки Загрузить профиль
        /// </summary>
        private Visibility _VisibleLoadProfile;
        public Visibility VisibleLoadProfile { get => _VisibleLoadProfile; set { _VisibleLoadProfile = value; OnPropertyChanged("VisibleLoadProfile"); } }
        public bool LoadProfileChecked
        {
            get
            {
                return _VisibleLoadProfile == Visibility.Visible;
            }
            set
            {
                _VisibleLoadProfile = value ? Visibility.Visible : Visibility.Collapsed;
                OnPropertyChanged("VisibleLoadProfile");
            }
        }

        /// <summary>
        /// Определяет видимость кнопки Добавить профиль
        /// </summary>
        private Visibility _VisibleAddProfile;
        public Visibility VisibleAddProfile { get => _VisibleAddProfile; set { _VisibleAddProfile = value; OnPropertyChanged("VisibleAddProfile"); } }
        public bool AddProfileChecked
        {
            get
            {
                return _VisibleAddProfile == Visibility.Visible;
            }
            set
            {
                _VisibleAddProfile = value ? Visibility.Visible : Visibility.Collapsed;
                OnPropertyChanged("VisibleAddProfile");
            }
        }

        /// <summary>
        /// Определяет видимость кнопки Добавить профиль
        /// </summary>
        private Visibility _VisibleEditProfile;
        public Visibility VisibleEditProfile { get => _VisibleEditProfile; set { _VisibleEditProfile = value; OnPropertyChanged("VisibleEditProfile"); } }
        public bool EditProfileChecked
        {
            get
            {
                return _VisibleEditProfile == Visibility.Visible;
            }
            set
            {
                _VisibleEditProfile = value ? Visibility.Visible : Visibility.Collapsed;
                OnPropertyChanged("VisibleEditProfile");
            }
        }

        /// <summary>
        /// Определяет видимость кнопки Добавить профиль
        /// </summary>
        private Visibility _VisibleDeleteProfile;
        public Visibility VisibleDeleteProfile { get => _VisibleDeleteProfile; set { _VisibleDeleteProfile = value; OnPropertyChanged("VisibleDeleteProfile"); } }
        public bool DeleteProfileChecked
        {
            get
            {
                return _VisibleDeleteProfile == Visibility.Visible;
            }
            set
            {
                _VisibleDeleteProfile = value ? Visibility.Visible : Visibility.Collapsed;
                OnPropertyChanged("VisibleDeleteProfile");
            }
        }

        /// <summary>
        /// Определяет видимость кнопки "Таблица генотипов"
        /// </summary>
        private Visibility _VisibleGenTable;
        public Visibility VisibleGenTable { get => _VisibleGenTable; set { _VisibleGenTable = value; OnPropertyChanged("VisibleGenTable"); } }
        public bool GenTableChecked
        {
            get
            {
                return _VisibleGenTable == Visibility.Visible;
            }
            set
            {
                _VisibleGenTable = value ? Visibility.Visible : Visibility.Collapsed;
                OnPropertyChanged("VisibleGenTable");
            }
        }

        /// <summary>
        /// Определяет видимость кнопки "Таблица генотипов"
        /// </summary>
        private Visibility _VisibleCompare;
        public Visibility VisibleCompare { get => _VisibleCompare; set { _VisibleCompare = value; OnPropertyChanged("VisibleCompare"); } }
        public bool CompareChecked
        {
            get
            {
                return _VisibleCompare == Visibility.Visible;
            }
            set
            {
                _VisibleCompare = value ? Visibility.Visible : Visibility.Collapsed;
                OnPropertyChanged("VisibleCompare");
            }
        }

        /// <summary>
        /// Определяет видимость кнопки "Родство"
        /// </summary>
        private Visibility _VisibleCognation;
        public Visibility VisibleCognation { get => _VisibleCognation; set { _VisibleCognation = value; OnPropertyChanged("VisibleCognation"); } }
        public bool CognationChecked
        {
            get
            {
                return _VisibleCognation == Visibility.Visible;
            }
            set
            {
                _VisibleCognation = value ? Visibility.Visible : Visibility.Collapsed;
                OnPropertyChanged("VisibleCognation");
            }
        }

        /// <summary>
        /// Определяет видимость кнопки "Смесь"
        /// </summary>
        private Visibility _VisibleBlend;
        public Visibility VisibleBlend { get => _VisibleBlend; set { _VisibleBlend = value; OnPropertyChanged("VisibleBlend"); } }
        public bool BlendChecked
        {
            get
            {
                return _VisibleBlend == Visibility.Visible;
            }
            set
            {
                _VisibleBlend = value ? Visibility.Visible : Visibility.Collapsed;
                OnPropertyChanged("VisibleBlend");
            }
        }

        /// <summary>
        /// Определяет видимость кнопки "Настройки"
        /// </summary>
        private Visibility _VisibleSettings;
        public Visibility VisibleSettings { get => _VisibleSettings; set { _VisibleSettings = value; OnPropertyChanged("VisibleSettings"); } }
        public bool SettingsChecked
        {
            get
            {
                return _VisibleSettings == Visibility.Visible;
            }
            set
            {
                _VisibleSettings = value == true ? Visibility.Visible : Visibility.Collapsed;
                OnPropertyChanged("VisibleSettings");
            }
        }

        /// <summary>
        /// Определяет видимость кнопки "Локусы"
        /// </summary>
        private Visibility _VisibleLocus;
        public Visibility VisibleLocus { get => _VisibleLocus; set { _VisibleLocus = value; OnPropertyChanged("VisibleLocus"); } }
        public bool LocusChecked
        {
            get
            {
                return _VisibleLocus == Visibility.Visible;
            }
            set
            {
                _VisibleLocus = value ? Visibility.Visible : Visibility.Collapsed;
                OnPropertyChanged("VisibleLocus");
            }
        }

        /// <summary>
        /// Определяет видимость кнопки "Эксперты"
        /// </summary>
        private Visibility _VisibleExpertButton;
        public Visibility VisibleExpertButton { get => _VisibleExpertButton; set { _VisibleExpertButton = value; OnPropertyChanged("VisibleExpertButton"); } }
        public bool ExpertChecked
        {
            get
            {
                return _VisibleExpertButton == Visibility.Visible;
            }
            set
            {
                _VisibleExpertButton = value ? Visibility.Visible : Visibility.Collapsed;
                OnPropertyChanged("VisibleExpertButton");
            }
        }

        /// <summary>
        /// Определяет видимость кнопки "Помощь"
        /// </summary>
        private Visibility _VisibleHelp;
        public Visibility VisibleHelp { get => _VisibleHelp; set { _VisibleHelp = value; OnPropertyChanged("VisibleHelp"); } }
        public bool HelpChecked
        {
            get
            {
                return _VisibleHelp == Visibility.Visible;
            }
            set
            {
                _VisibleHelp = value ? Visibility.Visible : Visibility.Collapsed;
                OnPropertyChanged("VisibleHelp");
            }
        }

        #endregion

        #region Setting

        private bool _Pmin;
        /// <summary>
        /// Определяются параметры расчета, если true - расчет ведется по минимальной частоте заданной в базе данных
        /// </summary>
        public bool Pmin { get => _Pmin; set { _Pmin = value; OnPropertyChanged("Pmin"); } }
        
        private int _AdminTimeElapsed;
        /// <summary>
        /// Определяет время отображения функционала администратора
        /// </summary>
        public int AdminTimeElapsed { get => _AdminTimeElapsed; set { _AdminTimeElapsed = value; IsEnabledAdminButton = true; OnPropertyChanged("AdminTimeElapsed"); } }

        private bool _IsEnabledAdminButton = false;
        /// <summary>
        /// Доступность кнопки сохранить изменения в параметрах администрирования
        /// </summary>
        // TODO Разобраться  зачем это здесь, может лучше перенести в SettingsVM ?
        public bool IsEnabledAdminButton { get => _IsEnabledAdminButton; set { _IsEnabledAdminButton = value; OnPropertyChanged("IsEnabledAdminButton"); } }

        private int _ModerTimeElapsed;
        /// <summary>
        /// Определяет время отображения функционала модератора
        /// </summary>
        public int ModerTimeElapsed { get => _ModerTimeElapsed; set { _ModerTimeElapsed = value; OnPropertyChanged("ModerTimeElapsed"); } }

        private int _Lang = 2;
        /// <summary>
        /// Выбор языка по умолчанию
        /// </summary>
        public int Lang { get => _Lang; set { _Lang = value; OnPropertyChanged("Lang"); } }

        private int _ViewResult = 1;
        /// <summary>
        /// Выбор метода отображения десятичного значения
        /// </summary>
        public int ViewResult { get => _ViewResult; set { _ViewResult = value; OnPropertyChanged("ViewResult"); } }

        private int _CalcAvg;
        /// <summary>
        /// Выбор метода вычисления среднего значения:
        /// 1 - среденее значение
        /// 2 - медиана
        /// </summary>
        public int CalcAvg { get => _CalcAvg; set { _CalcAvg = value; OnPropertyChanged("CalcAvg"); } }

        private int _PopulationId = 1;
        /// <summary>
        /// Выбор значения по умолчанию для популяции
        /// </summary>
        public int PopulationId { get => _PopulationId; set { _PopulationId = value; OnPropertyChanged("PopulationId"); } }


        private TimeSpan _UserMessageElapsed = new TimeSpan(0, 0, 5);
        /// <summary>
        /// Определяет время отображения сообщения о возникшей ошибке
        /// </summary>
        public TimeSpan UserMessageElapsed { get => _UserMessageElapsed; set { _UserMessageElapsed = value; OnPropertyChanged("UserMessageElapsed"); } }

        private int _MutationCount = 2;
        /// <summary>
        /// Определяет количество мутаций в разных локусах, после которого расчет прекращается, поскольку генотипы считаются не совпадающими
        /// </summary>
        public int MutationCount { get => _MutationCount; set { _MutationCount = value; OnPropertyChanged("MutationCount"); } }

        private int _DecimalPlaceCount = 3;
        /// <summary>
        /// Определяет количество знаков отображаемых после запятой в десятичных цифрах
        /// </summary>
        public int DecimalPlaceCount { get => _DecimalPlaceCount; set { _DecimalPlaceCount = value; OnPropertyChanged("DecimalPlaceCount"); } }

        #endregion

        #region Constants

#if DEBUG
        //public string FILE_SET = @"C:\Users\dima\Documents\Projects\LiteGeneLib\LiteGL\bin\Debug\LglSetting.xml";
        public string FILE_SET = @"C:\Users\admin\Documents\LiteGeneLib\LiteGL\bin\Debug\LglSetting.xml";
#else
        public string FILE_SET = Common.Routing.CheckDomainBase(AppDomain.CurrentDomain.BaseDirectory) + "\\LglSetting.xml";
#endif

#if TRIAL
        public Visibility TRIAL_VIEW => Visibility.Collapsed;
#else
        public Visibility TRIAL_VIEW => Visibility.Visible;
#endif

        #endregion

        #region DataErrorInfo

        public string Error => throw new NotImplementedException();

        public string this[string columnName]
        {
            get
            {
                string error = string.Empty;

                switch (columnName)
                {
                    case "ModerTimeElapsed":
                        try
                        {
                            Convert.ToInt32(ModerTimeElapsed);
                        }
                        catch (Exception err)
                        {
                            error = err.Message;
                        }
                        break;

                    default:
                        break;
                }

                return error;
            }
        }

        #endregion

        public string FILE_WORD = "Word files (*.doc, *.docx, *.rtf)|*.doc;*.docx;*.rtf|All files (*.*)|*.*";
        public string FILE_EXCEL = "Excel files(*.xlt, *.xls, *.xlsx, *.xlsm)|*.xlt;*.xls;*.xlsx;*.xlsm|All files(*.*)|*.*";
        public string TEMP_PATH => $@"{Path.GetTempPath()}C8450CDD19B746B2BF3ABB20DCBB08D1.lg";


        public int UNLIM_POSITION = 100000000;
        public int MIN_PSWD_LENGTH = 6;
        public int ADMIN_TIME_ELAPSED = 15;
        public int MODER_TIME_ELAPSED = 15;
        public int LANG_DEFAULT = 2;
        public TimeSpan TIMER_INTERVAL = new TimeSpan(0,0,5);
        
        /// <summary>
        /// Интервал времения для закрытия сообщения пользователю
        /// </summary>
        public TimeSpan TIME_CLOSE_MESSAGE = new TimeSpan(0, 0, 5);

        /// <summary>
        /// Количество мутаций после превышения которой генотип считается не совпадающим
        /// </summary>
        public int MUTATION_COUNT = 2;
    }
}
