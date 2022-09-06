using LiteGL.Data;
using System;
using System.IO;
using System.Text;
using System.Windows.Media;
using System.Xml.Serialization;

namespace LiteGL.CommonSet
{
    [Serializable]
    public class SettingSerialize
    {
        public SettingSerialize() { }

        #region Properties

        // Confirms
        public bool EnableConfirmLocusAllDelete { get; set; }
        public bool EnableConfirmAlleleAllDelete { get; set; }
        public bool EnableConfirmLocusDelete { get; set; }
        public bool EnableConfirmAlleleDelete { get; set; }
        public bool EnableConfirmProfileDelete { get; set; }
        public bool EnableConfirmSynonymDelete { get; set; }
        public bool EnableConfirmPopulationDelete { get; set; }

        // Colors
        public Color PFromFile { get; set; }
        public Color PCreated { get; set; }
        public Color PControl { get; set; }
        public Color PExpert { get; set; }
        public Color PEqualProfile { get; set; }
        public Color PEqualAllele { get; set; }
        public Color PNotEqualAllele { get; set; }
        public Color PWrongLocusAllele { get; set; }
        public Color PNotCalcLocus { get; set; }

        // Visible profiles
        public bool VisbleControl { get; set; }
        public bool VisibleExpert { get; set; }
        public bool VisibleProfile { get; set; }

        // Interface
        public bool VisbleMenu { get; set; }
        public bool VisibleToolBar { get; set; }
        public bool VisibleStatusBar { get; set; }
        public bool VisibleNewProject { get; set; }
        public bool VisibleLoadProject { get; set; }
        public bool VisibleSaveProject { get; set; }
        public bool VisibleOpenProfile { get; set; }
        public bool VisibleLoadProfile { get; set; }
        public bool VisibleAddProfile { get; set; }
        public bool VisibleEditProfile { get; set; }
        public bool VisibleDeleteProfile { get; set; }
        public bool VisibleGenTable { get; set; }
        public bool VisibleCompare { get; set; }
        public bool VisibleCognation { get; set; }
        public bool VisibleBlend { get; set; }
        public bool VisibleSettings { get; set; }
        public bool VisibleLocus { get; set; }
        public bool VisibleExpertButton { get; set; }
        public bool VisibleHelp { get; set; }

        // Setting
        public int AdminTimeElapsed { get; set; }
        public int ModerTimeElapsed { get; set; }
        public int PassLength { get; set; }
        public int Lang { get; set; }
        public TimeSpan UserMessageElapsed { get; set; }

        // Calculation
        public bool Pmin { get; set; }
        public int MutationCount { get; set; } = 2;
        public int ViewResult { get; set; } = 3;
        public int CalcAvg { get; set; } = 1;
        public int DecimalPlaceCount { get; set; } = 4;
        public int PopulationId { get; set; } = 1;

        #endregion

        #region Serialize

        public void SaveSetting(CommonSettings megaCSettings)
        {
            //Confirmation
            EnableConfirmLocusAllDelete = megaCSettings.EnableConfirmLocusAllDelete;
            EnableConfirmAlleleAllDelete = megaCSettings.EnableConfirmAlleleAllDelete;
            EnableConfirmLocusDelete = megaCSettings.EnableConfirmLocusDelete;
            EnableConfirmAlleleDelete = megaCSettings.EnableConfirmAlleleDelete;
            EnableConfirmProfileDelete = megaCSettings.EnableConfirmProfileDelete;
            EnableConfirmSynonymDelete = megaCSettings.EnableConfirmSynonymDelete;
            EnableConfirmPopulationDelete = megaCSettings.EnableConfirmPopulationDelete;

            // Colors
            PFromFile = megaCSettings.PFromFile.Color;
            PCreated = megaCSettings.PCreated.Color;
            PControl = megaCSettings.PControl.Color;
            PExpert = megaCSettings.PExpert.Color;
            PEqualProfile = megaCSettings.PEqualProfile.Color;
            PEqualAllele = megaCSettings.PEqualAllele.Color;
            PNotEqualAllele = megaCSettings.PNotEqualAllele.Color;
            PWrongLocusAllele = megaCSettings.PWrongLocusAllele.Color;
            PNotCalcLocus = megaCSettings.PNotCalcLocus.Color;

            // Visible profiles
            VisbleControl = megaCSettings.VisibleControl;
            VisibleExpert = megaCSettings.VisibleExpert;
            VisibleProfile = megaCSettings.VisibleProfile;

            // Interface
            VisbleMenu = megaCSettings.VisibleMenu;
            VisibleToolBar = megaCSettings.VisibleToolBar;
            VisibleStatusBar = megaCSettings.VisibleStatusBar;
            VisibleNewProject = Common.Routing.CollapsedToBool(megaCSettings.VisibleNewProject);
            VisibleLoadProject = Common.Routing.CollapsedToBool(megaCSettings.VisibleLoadProject);
            VisibleSaveProject = Common.Routing.CollapsedToBool(megaCSettings.VisibleSaveProject);
            VisibleOpenProfile = Common.Routing.CollapsedToBool(megaCSettings.VisibleOpenProfile);
            VisibleLoadProfile = Common.Routing.CollapsedToBool(megaCSettings.VisibleLoadProfile);
            VisibleAddProfile = Common.Routing.CollapsedToBool(megaCSettings.VisibleAddProfile);
            VisibleEditProfile = Common.Routing.CollapsedToBool(megaCSettings.VisibleEditProfile);
            VisibleDeleteProfile = Common.Routing.CollapsedToBool(megaCSettings.VisibleDeleteProfile);
            VisibleGenTable = Common.Routing.CollapsedToBool(megaCSettings.VisibleGenTable);
            VisibleCompare = Common.Routing.CollapsedToBool(megaCSettings.VisibleCompare);
            VisibleCognation = Common.Routing.CollapsedToBool(megaCSettings.VisibleCognation);
            VisibleBlend = Common.Routing.CollapsedToBool(megaCSettings.VisibleBlend);
            VisibleSettings = Common.Routing.CollapsedToBool(megaCSettings.VisibleSettings);
            VisibleLocus = Common.Routing.CollapsedToBool(megaCSettings.VisibleLocus);
            VisibleExpertButton = Common.Routing.CollapsedToBool(megaCSettings.VisibleExpertButton);
            VisibleHelp = Common.Routing.CollapsedToBool(megaCSettings.VisibleHelp);

            // Setting
            AdminTimeElapsed = megaCSettings.AdminTimeElapsed;
            ModerTimeElapsed = megaCSettings.ModerTimeElapsed;
            Lang = megaCSettings.Lang;
            UserMessageElapsed = megaCSettings.UserMessageElapsed;

            // Calculation
            Pmin = megaCSettings.Pmin;
            MutationCount = megaCSettings.MutationCount;
            ViewResult = megaCSettings.ViewResult;
            PopulationId = megaCSettings.PopulationId;
            CalcAvg = megaCSettings.CalcAvg;
            DecimalPlaceCount = megaCSettings.DecimalPlaceCount;

            Save(this);
        }

        private static readonly XmlSerializer formatter = new XmlSerializer(typeof(SettingSerialize));
        public static void Save(SettingSerialize settingSerialize)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                formatter.Serialize(stream, settingSerialize);
                Fb.Dictionary.SaveSettingToDb(Settings.Item(NC.config), Settings.Item(NC.config), Encoding.UTF8.GetString(stream.ToArray()));
            }
        }
        public static SettingSerialize Load()
        {
            string s = Fb.Dictionary.LoadSettingFromDb(Settings.Item(NC.config));
            if (s == null)
                return null;

            using (MemoryStream ms = new MemoryStream(Encoding.UTF8.GetBytes(s)))
            {
                try
                {
                    return (SettingSerialize)formatter.Deserialize(ms);
                }
                catch
                {
                    return null;
                }
            }
        }

        #endregion
    }

}
