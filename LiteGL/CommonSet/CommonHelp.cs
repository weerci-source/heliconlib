using System;

namespace LiteGL.CommonSet
{
    public class CommonHelp
    {
        private static readonly object syncRoot = new Object();
        private static CommonHelp _CommonHelp;
        public static CommonHelp Get
        {
            get
            {
                lock (syncRoot)
                {
                    if (_CommonHelp == null)
                        _CommonHelp = new CommonHelp();
                }
                return _CommonHelp;
            }
        }

        public string File = "LiteGLH.chm";
        public string HelpAbout = "main_form_about.html";
        public string Main = "main_form_id.html";
        public string Gen = "gene_table_id.html";
        public string Locus = "locus_id.html";
        public string ProfileWork = "profile_work_id.html";
        public string SelectAllele = "ctrl_exp_id.html#select_allele_id";
        public string Synonym = "synonim_id.html";
        public string Card = "card_id.html";
        public string SelectProfile = "Select_profile_id.html";
        public string SelectProfile3m = "Select_profile_id3m.html";
        public string Compare = "compare_id.html";
        public string Blend = "blend_id.html";
        public string Cognation = "relation_id.html";
        public string Settings = "settings_id.html";
        public string SettingsInterface = "settings_interface_id.html";
        public string SettingsReports = "settings_reports_id.html";
        public string SettingsExport = "settings_export_id.html";
        public string SettingsModerator = "settings_moderator_id.html";
        public string WorkWithBase = "work_with_base.html";

    }

}
