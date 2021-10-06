using LiteGL.Data;
using System;
using System.Collections.Generic;

namespace LiteGL.CommonSet
{
    public class CommonRes : BaseNotify
    {
        private static readonly object syncRoot = new object();
        private static CommonRes _CommonRes;
        public static CommonRes Get
        {
            get
            {
                lock (syncRoot)
                {
                    if (_CommonRes == null)
                        _CommonRes = new CommonRes();
                }
                return _CommonRes;
            }
        }

        private string _MainWindow_Restore;
        public string MainWindow_Restore { get => _MainWindow_Restore; set { _MainWindow_Restore = value; OnPropertyChanged("MainWindow_Restore"); } }

        private string _MainWindow_Max;
        public string MainWindow_Max { get => _MainWindow_Max; set { _MainWindow_Max = value; OnPropertyChanged("MainWindow_Max"); } }

        private string _MainWindow_Min;
        public string MainWindow_Min { get => _MainWindow_Min; set { _MainWindow_Min = value; OnPropertyChanged("MainWindow_Min"); } }

        private string _MessageExclamation;
        public string MessageExclamation { get => _MessageExclamation; set { _MessageExclamation = value; OnPropertyChanged("MessageExclamation"); } }

        private string _SettingsWindow_PswdChange;
        public string SettingsWindow_PswdChange { get => _SettingsWindow_PswdChange; set { _SettingsWindow_PswdChange = value; OnPropertyChanged("SettingsWindow_PswdChange"); } }

        private string _CardCreateIK;
        public string CardCreateIK { get => _CardCreateIK; set { _CardCreateIK = value; OnPropertyChanged("CardCreateIK"); } }

        private string _CardExportToFile;
        public string CardExportToFile { get => _CardExportToFile; set { _CardExportToFile = value; OnPropertyChanged("CardExportToFile"); } }

        private string _MessageManyAllele;
        public string MessageManyAllele { get => _MessageManyAllele; set { _MessageManyAllele = value; OnPropertyChanged("MessageManyAllele"); } }

        private string _MainWindow_UnloadCardExcel;
        public string MainWindow_UnloadCardExcel { get => _MainWindow_UnloadCardExcel; set { _MainWindow_UnloadCardExcel = value; OnPropertyChanged("MainWindow_UnloadCardExcel"); } }

        private string _MainWindows_ExprotIsDone;
        public string MainWindows_ExprotIsDone { get => _MainWindows_ExprotIsDone; set { _MainWindows_ExprotIsDone = value; OnPropertyChanged("MainWindows_ExprotIsDone"); } }

        private string _MainWindow_ExportToCard;
        public string MainWindow_ExportToCard { get => _MainWindow_ExportToCard; set { _MainWindow_ExportToCard = value; OnPropertyChanged("MainWindow_ExportToCard"); } }

        private string _SettingsLoadTemplate;
        public string SettingsLoadTemplate { get => _SettingsLoadTemplate; set { _SettingsLoadTemplate = value; OnPropertyChanged("SettingsLoadTemplate"); } }

        private string _SettingsSaveTemplate;
        public string SettingsSaveTemplate { get => _SettingsSaveTemplate; set { _SettingsSaveTemplate = value; OnPropertyChanged("SettingsSaveTemplate"); } }

        private string _OpenFolderDialogCard;
        public string OpenFolderDialogCard { get => _OpenFolderDialogCard; set { _OpenFolderDialogCard = value; OnPropertyChanged("OpenFolderDialogCard"); } }

        private string _TempateCreateCard;
        public string TempateCreateCard { get => _TempateCreateCard; set { _TempateCreateCard = value; OnPropertyChanged("TempateCreateCard"); } }

        private string _TemplateDNKName;
        public string TemplateDNKName { get => _TemplateDNKName; set { _TemplateDNKName = value; OnPropertyChanged("TemplateDNKName"); } }

        private string _TemplateIK2Name;
        public string TemplateIK2Name { get => _TemplateIK2Name; set { _TemplateIK2Name = value; OnPropertyChanged("TemplateIK2Name"); } }

        private string _TemplateIKLName;
        public string TemplateIKLName { get => _TemplateIKLName; set { _TemplateIKLName = value; OnPropertyChanged("TemplateIKLName"); } }

        private string _TemplateName;
        public string TemplateName { get => _TemplateName; set { _TemplateName = value; OnPropertyChanged("TemplateName"); } }

        private string _TemplateDNK;
        public string TemplateDNK { get => _TemplateDNK; set { _TemplateDNK = value; OnPropertyChanged("TemplateDNK"); } }

        private string _TemplateIK2;
        public string TemplateIK2 { get => _TemplateIK2; set { _TemplateIK2 = value; OnPropertyChanged("TemplateIK2"); } }

        private string _TemplateIKL;
        public string TemplateIKL { get => _TemplateIKL; set { _TemplateIKL = value; OnPropertyChanged("TemplateIKL"); } }

        private string _LocusWindow_UA_ChangeFreq;
        public string LocusWindow_UA_ChangeFreq { get => _LocusWindow_UA_ChangeFreq; set { _LocusWindow_UA_ChangeFreq = value; OnPropertyChanged("LocusWindow_UA_ChangeFreq"); } }

        private string _MessageLocuses;
        public string MessageLocuses { get => _MessageLocuses; set { _MessageLocuses = value; OnPropertyChanged("MessageLocuses"); } }

        private string _MessageAllelies;
        public string MessageAllelies { get => _MessageAllelies; set { _MessageAllelies = value; OnPropertyChanged("MessageAllelies"); } }

        private string _WrongLocusError;
        public string WrongLocusError { get => _WrongLocusError; set { _WrongLocusError = value; OnPropertyChanged("WrongLocusError"); } }

        private string _MainWindow_Activate;
        public string MainWindow_Activate { get => _MainWindow_Activate; set { _MainWindow_Activate = value; OnPropertyChanged("MainWindow_Activate"); } }

        private string _BlendWindow_Reason8;
        public string BlendWindow_Reason8 { get => _BlendWindow_Reason8; set { _BlendWindow_Reason8 = value; OnPropertyChanged("BlendWindow_Reason8"); } }

        private string _TrialWindow_DontSave1;
        public string TrialWindow_DontSave1 { get => _TrialWindow_DontSave1; set { _TrialWindow_DontSave1 = value; OnPropertyChanged("TrialWindow_DontSave1"); } }

        private string _BlendWindow_Reason7;
        public string BlendWindow_Reason7 { get => _BlendWindow_Reason7; set { _BlendWindow_Reason7 = value; OnPropertyChanged("BlendWindow_Reason7"); } }

        private string _CompareWindow_ResultR_1;
        public string CompareWindow_ResultR_1 { get => _CompareWindow_ResultR_1; set { _CompareWindow_ResultR_1 = value; OnPropertyChanged("CompareWindow_ResultR_1"); } }

        private string _CompareWindow_ResultD_1;
        public string CompareWindow_ResultD_1 { get => _CompareWindow_ResultD_1; set { _CompareWindow_ResultD_1 = value; OnPropertyChanged("CompareWindow_ResultD_1"); } }


        private string _CompareWindow_ResultLR_1;
        public string CompareWindow_ResultLR_1 { get => _CompareWindow_ResultLR_1; set { _CompareWindow_ResultLR_1 = value; OnPropertyChanged("CompareWindow_ResultLR_1"); } }

        private string _MainWindow_LookHelp;
        public string MainWindow_LookHelp { get => _MainWindow_LookHelp; set { _MainWindow_LookHelp = value; OnPropertyChanged("MainWindow_LookHelp"); } }

        private string _TrialWindow_DontSave;
        public string TrialWindow_DontSave { get => _TrialWindow_DontSave; set { _TrialWindow_DontSave = value; OnPropertyChanged("TrialWindow_DontSave"); } }

        private string _ProfileWindow_ProfileCopied;
        public string ProfileWindow_ProfileCopied { get => _ProfileWindow_ProfileCopied; set { _ProfileWindow_ProfileCopied = value; OnPropertyChanged("ProfileWindow_ProfileCopied"); } }

        private string _ProfileWindow_CopyProfile;
        public string ProfileWindow_CopyProfile { get => _ProfileWindow_CopyProfile; set { _ProfileWindow_CopyProfile = value; OnPropertyChanged("ProfileWindow_CopyProfile"); } }

        private string _SettingsWindow_ElapsedSet;
        public string SettingsWindow_ElapsedSet { get => _SettingsWindow_ElapsedSet; set { _SettingsWindow_ElapsedSet = value; OnPropertyChanged("SettingsWindow_ElapsedSet"); } }

        private string _ExceptionNotExpertControl;
        public string ExceptionNotExpertControl { get => _ExceptionNotExpertControl; private set { _ExceptionNotExpertControl = value; OnPropertyChanged("ExceptionNotExpertControl"); } }

        private string _AdminPswd_Confirm;
        public string AdminPswd_Confirm { get => _AdminPswd_Confirm; private set { _AdminPswd_Confirm = value; OnPropertyChanged("AdminPswd_Confirm"); } }

        private string _AdminUser;
        public string AdminUser { get => _AdminUser; private set { _AdminUser = value; OnPropertyChanged("AdminUser"); } }

        private string _ModeratorUser;
        public string ModeratorUser { get => _ModeratorUser; private set { _ModeratorUser = value; OnPropertyChanged("ModeratorUser"); } }

        private string _AdminPswd_Message;
        public string AdminPswd_Message { get => _AdminPswd_Message; private set { _AdminPswd_Message = value; OnPropertyChanged("AdminPswd_Message"); } }

        private string _AdminPswd_Pswd;
        public string AdminPswd_Pswd { get => _AdminPswd_Pswd; private set { _AdminPswd_Pswd = value; OnPropertyChanged("AdminPswd_Pswd"); } }

        private string _AdminPswd_Title;
        public string AdminPswd_Title { get => _AdminPswd_Title; private set { _AdminPswd_Title = value; OnPropertyChanged("AdminPswd_Title"); } }

        private string _AlleleDialogWindow_Freq;
        public string AlleleDialogWindow_Freq { get => _AlleleDialogWindow_Freq; private set { _AlleleDialogWindow_Freq = value; OnPropertyChanged("AlleleDialogWindow_Freq"); } }

        private string _AlleleDialogWindow_Name;
        public string AlleleDialogWindow_Name { get => _AlleleDialogWindow_Name; private set { _AlleleDialogWindow_Name = value; OnPropertyChanged("AlleleDialogWindow_Name"); } }

        private string _BlendWindow_Allaged;
        public string BlendWindow_Allaged { get => _BlendWindow_Allaged; private set { _BlendWindow_Allaged = value; OnPropertyChanged("BlendWindow_Allaged"); } }

        private string _BlendWindow_Blend;
        public string BlendWindow_Blend { get => _BlendWindow_Blend; private set { _BlendWindow_Blend = value; OnPropertyChanged("BlendWindow_Blend"); } }

        private string _BlendWindow_First;
        public string BlendWindow_First { get => _BlendWindow_First; private set { _BlendWindow_First = value; OnPropertyChanged("BlendWindow_First"); } }

        private string _BlendWindow_Known;
        public string BlendWindow_Known { get => _BlendWindow_Known; private set { _BlendWindow_Known = value; OnPropertyChanged("BlendWindow_Known"); } }

        private string _BlendWindow_known_p1_name;
        public string BlendWindow_known_p1_name { get => _BlendWindow_known_p1_name; private set { _BlendWindow_known_p1_name = value; OnPropertyChanged("BlendWindow_known_p1_name"); } }

        private string _BlendWindow_KnownPerson;
        public string BlendWindow_KnownPerson { get => _BlendWindow_KnownPerson; private set { _BlendWindow_KnownPerson = value; OnPropertyChanged("BlendWindow_KnownPerson"); } }

        private string _BlendWindow_Method1;
        public string BlendWindow_Method1 { get => _BlendWindow_Method1; private set { _BlendWindow_Method1 = value; OnPropertyChanged("BlendWindow_Method1"); } }

        private string _BlendWindow_Method2;
        public string BlendWindow_Method2 { get => _BlendWindow_Method2; private set { _BlendWindow_Method2 = value; OnPropertyChanged("BlendWindow_Method2"); } }

        private string _BlendWindow_Method3;
        public string BlendWindow_Method3 { get => _BlendWindow_Method3; private set { _BlendWindow_Method3 = value; OnPropertyChanged("BlendWindow_Method3"); } }

        private string _BlendWindow_Method4;
        public string BlendWindow_Method4 { get => _BlendWindow_Method4; private set { _BlendWindow_Method4 = value; OnPropertyChanged("BlendWindow_Method4"); } }

        private string _BlendWindow_Method5;
        public string BlendWindow_Method5 { get => _BlendWindow_Method5; private set { _BlendWindow_Method5 = value; OnPropertyChanged("BlendWindow_Method5"); } }

        private string _BlendWindow_Method6;
        public string BlendWindow_Method6 { get => _BlendWindow_Method6; private set { _BlendWindow_Method6 = value; OnPropertyChanged("BlendWindow_Method6"); } }

        private string _BlendWindow_Method7;
        public string BlendWindow_Method7 { get => _BlendWindow_Method7; private set { _BlendWindow_Method7 = value; OnPropertyChanged("BlendWindow_Method7"); } }

        private string _BlendWindow_Method8;
        public string BlendWindow_Method8 { get => _BlendWindow_Method8; private set { _BlendWindow_Method8 = value; OnPropertyChanged("BlendWindow_Method8"); } }

        private string _BlendWindow_p1_p2_name;
        public string BlendWindow_p1_p2_name { get => _BlendWindow_p1_p2_name; private set { _BlendWindow_p1_p2_name = value; OnPropertyChanged("BlendWindow_p1_p2_name"); } }

        private string _BlendWindow_Persons;
        public string BlendWindow_Persons { get => _BlendWindow_Persons; private set { _BlendWindow_Persons = value; OnPropertyChanged("BlendWindow_Persons"); } }

        private string _BlendWindow_Reason1;
        public string BlendWindow_Reason1 { get => _BlendWindow_Reason1; private set { _BlendWindow_Reason1 = value; OnPropertyChanged("BlendWindow_Reason1"); } }

        private string _BlendWindow_Reason2;
        public string BlendWindow_Reason2 { get => _BlendWindow_Reason2; private set { _BlendWindow_Reason2 = value; OnPropertyChanged("BlendWindow_Reason2"); } }

        private string _BlendWindow_Reason3;
        public string BlendWindow_Reason3 { get => _BlendWindow_Reason3; private set { _BlendWindow_Reason3 = value; OnPropertyChanged("BlendWindow_Reason3"); } }

        private string _BlendWindow_Reason4;
        public string BlendWindow_Reason4 { get => _BlendWindow_Reason4; private set { _BlendWindow_Reason4 = value; OnPropertyChanged("BlendWindow_Reason4"); } }

        private string _BlendWindow_Reason5;
        public string BlendWindow_Reason5 { get => _BlendWindow_Reason5; private set { _BlendWindow_Reason5 = value; OnPropertyChanged("BlendWindow_Reason5"); } }

        private string _BlendWindow_Reason6;
        public string BlendWindow_Reason6 { get => _BlendWindow_Reason6; private set { _BlendWindow_Reason6 = value; OnPropertyChanged("BlendWindow_Reason6"); } }

        private string _ExceptionLoadFile;
        public string ExceptionLoadFile { get => _ExceptionLoadFile; private set { _ExceptionLoadFile = value; OnPropertyChanged("ExceptionLoadFile"); } }

        private string _BlendWindow_Second;
        private string _BlendWindow_select_method;
        private string _BlendWindow_Third;
        private string _BlendWindow_Unknown;
        private string _Button_Cancel;
        private string _Button_Clear;
        private string _Button_Ok;
        private string _Button_Restore;
        private string _Button_Save;
        private string _Button_Close;
        private string _CognationPresenter_MethodNull;
        private string _CognationPresenter_MethodOneKnownPresumed;
        private string _CognationPresenter_MethodOneParent;
        private string _CognationPresenter_MethodTwoTwoProspective;
        private string _CognationWindow_Excel;
        private string _CognationWindow_Known_Parent;
        private string _CognationWindow_Locus;
        private string _CognationWindow_LocusMismatch;
        private string _CognationWindow_LocusMismatchText;
        private string _CognationWindow_Reason1;
        private string _CognationWindow_Title;
        private string _CognationWindow_Word;
        private string _ColorLegend_Controls;
        private string _ColorLegend_Experts;
        private string _ColorLegend_FromFile;
        private string _ColorLegend_Profiles;
        private string _ColorLegend_WrongLocusAllele;
        private string _CompareWindow_Child;
        private string _CompareWindow_DirectF;
        private string _CompareWindow_DirectHypo;
        private string _CompareWindow_Formula;
        private string _CompareWindow_FreqAllele;
        private string _CompareWindow_Inverse;
        private string _CompareWindow_Invert;
        private string _CompareWindow_ParentFirst;
        private string _CompareWindow_ParentSecond;
        private string _CompareWindow_Result;
        private string _CompareWindow_ResultD;
        private string _CompareWindow_ResultLR;
        private string _CompareWindow_ResultR;
        private string _CompareWindow_ReverseF;
        private string _CompareWindow_ReverseHypo;
        private string _CompareWindow_Total;
        private string _DirectIdentity_Message;
        private string _ExceptionApplication;
        private string _ExceptionBaseInfo;
        private string _ExceptionBaseWarrning;
        private string _ExceptionExistsAlleleForLocus;
        private string _ExceptionFileExError;
        private string _ExceptionInstallExcel;
        private string _ExceptionInstallWord;
        private string _ExceptionLocusFileFound;
        private string _ExceptionNullLocusName;
        private string _ExceptionTemplateFound;
        private string _ExceptionUniqueAlleleName;
        private string _ExceptionUniqueLocusName;
        private string _ExceptionHeightVersion;
        private string _GeneTable_Title;
        private string _GeneTable_UploadToExcel;
        private string _GeneTable_UploadToWord;
        private string _LocusDialogWindow_IsCalc;
        private string _LocusDialogWindow_LocusName;
        private string _LocusDialogWindow_MinFreq;
        private string _LocusWindow_AlleleAdd;
        private string _LocusWindow_AlleleDelete;
        private string _LocusWindow_AlleleEdit;
        private string _LocusWindow_Allelies;
        private string _LocusWindow_Excel;
        private string _LocusWindow_Freq;
        private string _LocusWindow_LocusAdd;
        private string _LocusWindow_LocusDelete;
        private string _LocusWindow_LocusEdit;
        private string _LocusWindow_Synonym;
        private string _LocusWindow_SynonymAdd;
        private string _LocusWindow_SynonymDelete;
        private string _LocusWindow_SynonymEdit;
        private string _LocusWindow_Title;
        private string _LocusWindows_LocusDown;
        private string _LocusWindows_LocusUp;
        private string _MainWindow_About;
        private string _MainWindow_Action;
        private string _MainWindow_Admin;
        private string _MainWindow_Close;
        private string _MainWindow_Cognation;
        private string _MainWindow_Compare;
        private string _MainWindow_Counting;
        private string _MainWindow_Experts;
        private string _MainWindow_File;
        private string _MainWindow_Help;
        private string _MainWindow_LoadProfject;
        private string _MainWindow_Locuses;
        private string _MainWindow_Mix;
        private string _MainWindow_NewProfject;
        private string _MainWindow_NewProjectTitle;
        private string _MainWindow_SaveProject;
        private string _MainWindow_SaveProjectDialog;
        private string _MainWindow_Settings;
        private string _MainWindow_TableOfGene;
        private string _MainWindow_Title;
        private string _MessageDeleteAllele;
        private string _MessageDeleteAlleleFromLocus;
        private string _MessageDeleteAlleles;
        private string _MessageDeleteLocus;
        private string _MessageDeleteLocuses;
        private string _MessageDeleteProfile;
        private string _MessageDeleteProfiles;
        private string _MessageDeleteSynonym;
        private string _MessageDeleteSynonyms;
        private string _MessageErrorAuthorization;
        private string _MessageRestoreColor;
        private string _Open_Profile;
        private string _OpenGenotypeFile_Title;
        private string _ProfileFromFileWindow_Title;
        private string _ProfileWindow_AddAlleles;
        private string _ProfileWindow_AddProfile;
        private string _ProfileWindow_Alleles;
        private string _ProfileWindow_AllLocuses;
        private string _ProfileWindow_DeleteAlleles;
        private string _ProfileWindow_DeleteProfile;
        private string _ProfileWindow_DirectIdentification;
        private string _ProfileWindow_EditProfile;
        private string _ProfileWindow_LoadProfile;
        private string _ProfileWindow_NameProfile;
        private string _ProfileWindow_Profiles;
        private string _ProfileWindow_SelectedLocuses;
        private string _ProfileWindow_Title;
        private string _ProfileWindow_TypeProfile;
        private string _ResearchMethod_Direct;
        private string _ResearchMethod_Likelihood;
        private string _ResearchMethod_None;
        private string _ResearchMethod_Title;
        private string _SelectAlleleDialog_Title;
        private string _SettingsWindow_Confirmations;
        private string _SettingsWindow_ConfirmDeleteAllele;
        private string _SettingsWindow_ConfirmDeleteLocus;
        private string _SettingsWindow_ConfirmDeleteProfile;
        private string _SettingsWindow_ConfirmDeleteSynonym;
        private string _SettingsWindow_ShowMenu;
        private string _SettingsWindow_ShowStatusBar;
        private string _SettingsWindow_ShowToolBar;
        private string _SettingsWindow_Title;
        private string _SettingsWindow_ViewControl;
        private string _SettingsWindow_ViewExpert;
        private string _SettingsWindow_ViewExpertTitle;
        private string _SettingsWindow_ViewProfile;
        private string _SettingsWindows_Actions;
        private string _SettingsWindows_Admin;
        private string _SettingsWindows_Clear;
        private string _SettingsWindows_ClearPswdMessage;
        private string _SettingsWindows_CloseAdmin;
        private string _SettingsWindows_Controls;
        private string _SettingsWindows_Create;
        private string _SettingsWindows_ErrorLengthConvert;
        private string _SettingsWindows_ErrorLengthPswd;
        private string _SettingsWindows_ErrorTimeConvert;
        private string _SettingsWindows_Experts;
        private string _SettingsWindows_FromFile;
        private string _SettingsWindows_Interface;
        private string _SettingsWindows_MatchingAllele;
        private string _SettingsWindows_MatchingProfile;
        private string _SettingsWindows_MissingAllele;
        private string _SettingsWindows_NewPswd;
        private string _SettingsWindows_NewPswdMessage;
        private string _SettingsWindows_NotMatchedAllele;
        private string _SettingsWindows_Other;
        private string _SettingsWindows_PassLength;
        private string _SettingsWindows_Profiles;
        private string _SettingsWindows_Projects;
        private string _SettingsWindows_Research;
        private string _SettingsWindows_StructOfFile;
        private string _SettingsWindows_TemplateReport;
        private string _SettingsWindows_TemplateSaved;
        private string _SettingsWindows_TextLighting;
        private string _SettingsWindows_TimeCloseAdmin;
        private string _SettingsWindows_Uncalculated;
        private string _SettingsWindows_Lang;
        private string _SettingsWindows_CopyDb;
        private string _CopyDb_Title;
        private string _SettingsWindows_CopySaved;
        private string _PasswordRule;
        private string _ModeratorPasswordRule;
        private string _ImportExpert;
        private string _ExportExpert;
        private string _TrialWindow_Caption;
        private string _TrialWindow_Text;
        private string _TrialWindow_SaveKey;
        private string _TrialWindow_Success;
        private string _SettingsWindows_ImpExp;
        private string _SettingsWindow_PriorityP;
        private string _SettingWindow_Library;
        private string _SettingsWindows_Export;
        private string _SettingsWindow_Import;
        private string _SettingWindows_Pswd;
        private string _SettingsWindow_CloseMdAfter;
        private string _SettingsWindow_Sec;
        private string _SettingsWindow_Pswds;
        private string _SettingsWindow_CloseNow;
        private string _SettingWindows_Return;
        private string _SettingsWindow_FullReturn;
        private string _SettingsWindow_DS;
        private string _SettingsWindow_NewAdmin;
        private string _SettingsWindow_NewModer;
        private string _SettingsWindows_TempAllele;
        private string _SettingsWindows_DeleteAllTempAllele;
        private int _VersionDb;

        #region public

        public int VersionDb { get => _VersionDb; set { _VersionDb = value; OnPropertyChanged("VersionDb"); } }
        public string SettingsWindows_DeleteAllTempAllele { get => _SettingsWindows_DeleteAllTempAllele; private set { _SettingsWindows_DeleteAllTempAllele = value; OnPropertyChanged("SettingsWindows_DeleteAllTempAllele"); } }
        public string SettingsWindows_TempAllele { get => _SettingsWindows_TempAllele; private set { _SettingsWindows_TempAllele = value; OnPropertyChanged("SettingsWindows_TempAllele"); } }
        public string ProfileWindow_ImportExpert { get => _ImportExpert; private set { _ImportExpert = value; OnPropertyChanged("ImportExpert"); } }
        public string ProfileWindow_ExportExpert { get => _ExportExpert; private set { _ExportExpert = value; OnPropertyChanged("ExportExpert"); } }
        public string BlendWindow_Second { get => _BlendWindow_Second; private set { _BlendWindow_Second = value; OnPropertyChanged("BlendWindow_Second"); } }
        public string BlendWindow_select_method { get => _BlendWindow_select_method; private set { _BlendWindow_select_method = value; OnPropertyChanged("BlendWindow_select_method"); } }
        public string BlendWindow_Third { get => _BlendWindow_Third; private set { _BlendWindow_Third = value; OnPropertyChanged("BlendWindow_Third"); } }
        public string BlendWindow_Unknown { get => _BlendWindow_Unknown; private set { _BlendWindow_Unknown = value; OnPropertyChanged("BlendWindow_Unknown"); } }
        public string Button_Cancel { get => _Button_Cancel; private set { _Button_Cancel = value; OnPropertyChanged("Button_Cancel"); } }
        public string Button_Clear { get => _Button_Clear; private set { _Button_Clear = value; OnPropertyChanged("Button_Clear"); } }
        public string Button_Ok { get => _Button_Ok; private set { _Button_Ok = value; OnPropertyChanged("Button_Ok"); } }
        public string Button_Restore { get => _Button_Restore; private set { _Button_Restore = value; OnPropertyChanged("Button_Restore"); } }
        public string Button_Close { get => _Button_Close; private set { _Button_Close = value; OnPropertyChanged("Button_Close"); } }
        public string Button_Save { get => _Button_Save; private set { _Button_Save = value; OnPropertyChanged("Button_Save"); } }
        public string CognationPresenter_MethodNull { get => _CognationPresenter_MethodNull; private set { _CognationPresenter_MethodNull = value; OnPropertyChanged("CognationPresenter_MethodNull"); } }
        public string CognationPresenter_MethodOneKnownPresumed { get => _CognationPresenter_MethodOneKnownPresumed; private set { _CognationPresenter_MethodOneKnownPresumed = value; OnPropertyChanged("CognationPresenter_MethodOneKnownPresumed"); } }
        public string CognationPresenter_MethodOneParent { get => _CognationPresenter_MethodOneParent; private set { _CognationPresenter_MethodOneParent = value; OnPropertyChanged("CognationPresenter_MethodOneParent"); } }
        public string CognationPresenter_MethodTwoTwoProspective { get => _CognationPresenter_MethodTwoTwoProspective; private set { _CognationPresenter_MethodTwoTwoProspective = value; OnPropertyChanged("CognationPresenter_MethodTwoTwoProspective"); } }
        public string CognationWindow_Excel { get => _CognationWindow_Excel; private set { _CognationWindow_Excel = value; OnPropertyChanged("CognationWindow_Excel"); } }
        public string CognationWindow_Known_Parent { get => _CognationWindow_Known_Parent; private set { _CognationWindow_Known_Parent = value; OnPropertyChanged("CognationWindow_Known_Parent"); } }
        public string CognationWindow_Locus { get => _CognationWindow_Locus; private set { _CognationWindow_Locus = value; OnPropertyChanged("CognationWindow_Locus"); } }
        public string CognationWindow_LocusMismatch { get => _CognationWindow_LocusMismatch; private set { _CognationWindow_LocusMismatch = value; OnPropertyChanged("CognationWindow_LocusMismatch"); } }
        public string CognationWindow_LocusMismatchText { get => _CognationWindow_LocusMismatchText; private set { _CognationWindow_LocusMismatchText = value; OnPropertyChanged("CognationWindow_LocusMismatchText"); } }
        public string CognationWindow_Reason1 { get => _CognationWindow_Reason1; private set { _CognationWindow_Reason1 = value; OnPropertyChanged("CognationWindow_Reason1"); } }
        public string CognationWindow_Title { get => _CognationWindow_Title; private set { _CognationWindow_Title = value; OnPropertyChanged("CognationWindow_Title"); } }
        public string CognationWindow_Word { get => _CognationWindow_Word; private set { _CognationWindow_Word = value; OnPropertyChanged("CognationWindow_Word"); } }
        public string ColorLegend_Controls { get => _ColorLegend_Controls; private set { _ColorLegend_Controls = value; OnPropertyChanged("ColorLegend_Controls"); } }
        public string ColorLegend_Experts { get => _ColorLegend_Experts; private set { _ColorLegend_Experts = value; OnPropertyChanged("ColorLegend_Experts"); } }
        public string ColorLegend_FromFile { get => _ColorLegend_FromFile; private set { _ColorLegend_FromFile = value; OnPropertyChanged("ColorLegend_FromFile"); } }
        public string ColorLegend_Profiles { get => _ColorLegend_Profiles; private set { _ColorLegend_Profiles = value; OnPropertyChanged("ColorLegend_Profiles"); } }
        public string ColorLegend_WrongLocusAllele { get => _ColorLegend_WrongLocusAllele; private set { _ColorLegend_WrongLocusAllele = value; OnPropertyChanged("ColorLegend_WrongLocusAllele"); } }
        public string CompareWindow_Child { get => _CompareWindow_Child; private set { _CompareWindow_Child = value; OnPropertyChanged("CompareWindow_Child"); } }
        public string CompareWindow_DirectF { get => _CompareWindow_DirectF; private set { _CompareWindow_DirectF = value; OnPropertyChanged("CompareWindow_DirectF"); } }
        public string CompareWindow_DirectHypo { get => _CompareWindow_DirectHypo; private set { _CompareWindow_DirectHypo = value; OnPropertyChanged("CompareWindow_DirectHypo"); } }
        public string CompareWindow_Formula { get => _CompareWindow_Formula; private set { _CompareWindow_Formula = value; OnPropertyChanged("CompareWindow_Formula"); } }
        public string CompareWindow_FreqAllele { get => _CompareWindow_FreqAllele; private set { _CompareWindow_FreqAllele = value; OnPropertyChanged("CompareWindow_FreqAllele"); } }
        public string CompareWindow_Inverse { get => _CompareWindow_Inverse; private set { _CompareWindow_Inverse = value; OnPropertyChanged("CompareWindow_Inverse"); } }
        public string CompareWindow_Invert { get => _CompareWindow_Invert; private set { _CompareWindow_Invert = value; OnPropertyChanged("CompareWindow_Invert"); } }
        public string CompareWindow_ParentFirst { get => _CompareWindow_ParentFirst; private set { _CompareWindow_ParentFirst = value; OnPropertyChanged("CompareWindow_ParentFirst"); } }
        public string CompareWindow_ParentSecond { get => _CompareWindow_ParentSecond; private set { _CompareWindow_ParentSecond = value; OnPropertyChanged("CompareWindow_ParentSecond"); } }
        public string CompareWindow_Result { get => _CompareWindow_Result; private set { _CompareWindow_Result = value; OnPropertyChanged("CompareWindow_Result"); } }
        public string CompareWindow_ResultD { get => _CompareWindow_ResultD; private set { _CompareWindow_ResultD = value; OnPropertyChanged("CompareWindow_ResultD"); } }
        public string CompareWindow_ResultLR { get => _CompareWindow_ResultLR; private set { _CompareWindow_ResultLR = value; OnPropertyChanged("CompareWindow_ResultLR"); } }
        public string CompareWindow_ResultR { get => _CompareWindow_ResultR; private set { _CompareWindow_ResultR = value; OnPropertyChanged("CompareWindow_ResultR"); } }
        public string CompareWindow_ReverseF { get => _CompareWindow_ReverseF; private set { _CompareWindow_ReverseF = value; OnPropertyChanged("CompareWindow_ReverseF"); } }
        public string CompareWindow_ReverseHypo { get => _CompareWindow_ReverseHypo; private set { _CompareWindow_ReverseHypo = value; OnPropertyChanged("CompareWindow_ReverseHypo"); } }
        public string CompareWindow_Total { get => _CompareWindow_Total; private set { _CompareWindow_Total = value; OnPropertyChanged("CompareWindow_Total"); } }
        public string DirectIdentity_Message { get => _DirectIdentity_Message; private set { _DirectIdentity_Message = value; OnPropertyChanged("DirectIdentity_Message"); } }
        public string ExceptionApplication { get => _ExceptionApplication; private set { _ExceptionApplication = value; OnPropertyChanged("ExceptionApplication"); } }
        public string ExceptionBaseInfo { get => _ExceptionBaseInfo; private set { _ExceptionBaseInfo = value; OnPropertyChanged("ExceptionBaseInfo"); } }
        public string ExceptionBaseWarrning { get => _ExceptionBaseWarrning; private set { _ExceptionBaseWarrning = value; OnPropertyChanged("ExceptionBaseWarrning"); } }
        public string ExceptionExistsAlleleForLocus { get => _ExceptionExistsAlleleForLocus; private set { _ExceptionExistsAlleleForLocus = value; OnPropertyChanged("ExceptionExistsAlleleForLocus"); } }
        public string ExceptionFileExError { get => _ExceptionFileExError; private set { _ExceptionFileExError = value; OnPropertyChanged("ExceptionFileExError"); } }
        public string ExceptionInstallExcel { get => _ExceptionInstallExcel; private set { _ExceptionInstallExcel = value; OnPropertyChanged("ExceptionInstallExcel"); } }
        public string ExceptionInstallWord { get => _ExceptionInstallWord; private set { _ExceptionInstallWord = value; OnPropertyChanged("ExceptionInstallWord"); } }
        public string ExceptionLocusFileFound { get => _ExceptionLocusFileFound; private set { _ExceptionLocusFileFound = value; OnPropertyChanged("ExceptionLocusFileFound"); } }
        public string ExceptionNullLocusName { get => _ExceptionNullLocusName; private set { _ExceptionNullLocusName = value; OnPropertyChanged("ExceptionNullLocusName"); } }
        public string ExceptionTemplateFound { get => _ExceptionTemplateFound; private set { _ExceptionTemplateFound = value; OnPropertyChanged("ExceptionTemplateFound"); } }
        public string ExceptionUniqueAlleleName { get => _ExceptionUniqueAlleleName; private set { _ExceptionUniqueAlleleName = value; OnPropertyChanged("ExceptionUniqueAlleleName"); } }
        public string ExceptionUniqueLocusName { get => _ExceptionUniqueLocusName; private set { _ExceptionUniqueLocusName = value; OnPropertyChanged("ExceptionUniqueLocusName"); } }
        public string ExceptionHeightVersion { get => _ExceptionHeightVersion; private set { _ExceptionHeightVersion = value; OnPropertyChanged("ExceptionHeightVersion"); } }
        public string GeneTable_Title { get => _GeneTable_Title; private set { _GeneTable_Title = value; OnPropertyChanged("GeneTable_Title"); } }
        public string GeneTable_UploadToExcel { get => _GeneTable_UploadToExcel; private set { _GeneTable_UploadToExcel = value; OnPropertyChanged("GeneTable_UploadToExcel"); } }
        public string GeneTable_UploadToWord { get => _GeneTable_UploadToWord; private set { _GeneTable_UploadToWord = value; OnPropertyChanged("GeneTable_UploadToWord"); } }
        public string LocusDialogWindow_IsCalc { get => _LocusDialogWindow_IsCalc; private set { _LocusDialogWindow_IsCalc = value; OnPropertyChanged("LocusDialogWindow_IsCalc"); } }
        public string LocusDialogWindow_LocusName { get => _LocusDialogWindow_LocusName; private set { _LocusDialogWindow_LocusName = value; OnPropertyChanged("LocusDialogWindow_LocusName"); } }
        public string LocusDialogWindow_MinFreq { get => _LocusDialogWindow_MinFreq; private set { _LocusDialogWindow_MinFreq = value; OnPropertyChanged("LocusDialogWindow_MinFreq"); } }
        public string LocusWindow_AlleleAdd { get => _LocusWindow_AlleleAdd; private set { _LocusWindow_AlleleAdd = value; OnPropertyChanged("LocusWindow_AlleleAdd"); } }
        public string LocusWindow_AlleleDelete { get => _LocusWindow_AlleleDelete; private set { _LocusWindow_AlleleDelete = value; OnPropertyChanged("LocusWindow_AlleleDelete"); } }
        public string LocusWindow_AlleleEdit { get => _LocusWindow_AlleleEdit; private set { _LocusWindow_AlleleEdit = value; OnPropertyChanged("LocusWindow_AlleleEdit"); } }
        public string LocusWindow_Allelies { get => _LocusWindow_Allelies; private set { _LocusWindow_Allelies = value; OnPropertyChanged("LocusWindow_Allelies"); } }
        public string LocusWindow_Excel { get => _LocusWindow_Excel; private set { _LocusWindow_Excel = value; OnPropertyChanged("LocusWindow_Excel"); } }
        public string LocusWindow_Freq { get => _LocusWindow_Freq; private set { _LocusWindow_Freq = value; OnPropertyChanged("LocusWindow_Freq"); } }
        public string LocusWindow_LocusAdd { get => _LocusWindow_LocusAdd; private set { _LocusWindow_LocusAdd = value; OnPropertyChanged("LocusWindow_LocusAdd"); } }
        public string LocusWindow_LocusDelete { get => _LocusWindow_LocusDelete; private set { _LocusWindow_LocusDelete = value; OnPropertyChanged("LocusWindow_LocusDelete"); } }
        public string LocusWindow_LocusEdit { get => _LocusWindow_LocusEdit; private set { _LocusWindow_LocusEdit = value; OnPropertyChanged("LocusWindow_LocusEdit"); } }
        public string LocusWindow_Synonym { get => _LocusWindow_Synonym; private set { _LocusWindow_Synonym = value; OnPropertyChanged("LocusWindow_Synonym"); } }
        public string LocusWindow_SynonymAdd { get => _LocusWindow_SynonymAdd; private set { _LocusWindow_SynonymAdd = value; OnPropertyChanged("LocusWindow_SynonymAdd"); } }
        public string LocusWindow_SynonymDelete { get => _LocusWindow_SynonymDelete; private set { _LocusWindow_SynonymDelete = value; OnPropertyChanged("LocusWindow_SynonymDelete"); } }
        public string LocusWindow_SynonymEdit { get => _LocusWindow_SynonymEdit; private set { _LocusWindow_SynonymEdit = value; OnPropertyChanged("LocusWindow_SynonymEdit"); } }
        public string LocusWindow_Title { get => _LocusWindow_Title; private set { _LocusWindow_Title = value; OnPropertyChanged("LocusWindow_Title"); } }
        public string LocusWindows_LocusDown { get => _LocusWindows_LocusDown; private set { _LocusWindows_LocusDown = value; OnPropertyChanged("LocusWindows_LocusDown"); } }
        public string LocusWindows_LocusUp { get => _LocusWindows_LocusUp; private set { _LocusWindows_LocusUp = value; OnPropertyChanged("LocusWindows_LocusUp"); } }
        public string MainWindow_About { get => _MainWindow_About; private set { _MainWindow_About = value; OnPropertyChanged("MainWindow_About"); } }
        public string MainWindow_Action { get => _MainWindow_Action; private set { _MainWindow_Action = value; OnPropertyChanged("MainWindow_Action"); } }
        public string MainWindow_Admin { get => _MainWindow_Admin; private set { _MainWindow_Admin = value; OnPropertyChanged("MainWindow_Admin"); } }
        public string MainWindow_Close { get => _MainWindow_Close; private set { _MainWindow_Close = value; OnPropertyChanged("MainWindow_Close"); } }
        public string MainWindow_Cognation { get => _MainWindow_Cognation; private set { _MainWindow_Cognation = value; OnPropertyChanged("MainWindow_Cognation"); } }
        public string MainWindow_Compare { get => _MainWindow_Compare; private set { _MainWindow_Compare = value; OnPropertyChanged("MainWindow_Compare"); } }
        public string MainWindow_Counting { get => _MainWindow_Counting; private set { _MainWindow_Counting = value; OnPropertyChanged("MainWindow_Counting"); } }
        public string MainWindow_Experts { get => _MainWindow_Experts; private set { _MainWindow_Experts = value; OnPropertyChanged("MainWindow_Experts"); } }
        public string MainWindow_File { get => _MainWindow_File; private set { _MainWindow_File = value; OnPropertyChanged("MainWindow_File"); } }
        public string MainWindow_Help { get => _MainWindow_Help; private set { _MainWindow_Help = value; OnPropertyChanged("MainWindow_Help"); } }
        public string MainWindow_LoadProfject { get => _MainWindow_LoadProfject; private set { _MainWindow_LoadProfject = value; OnPropertyChanged("MainWindow_LoadProfject"); } }
        public string MainWindow_Locuses { get => _MainWindow_Locuses; private set { _MainWindow_Locuses = value; OnPropertyChanged("MainWindow_Locuses"); } }
        public string MainWindow_Mix { get => _MainWindow_Mix; private set { _MainWindow_Mix = value; OnPropertyChanged("MainWindow_Mix"); } }
        public string MainWindow_NewProfject { get => _MainWindow_NewProfject; private set { _MainWindow_NewProfject = value; OnPropertyChanged("MainWindow_NewProfject"); } }
        public string MainWindow_NewProjectTitle { get => _MainWindow_NewProjectTitle; private set { _MainWindow_NewProjectTitle = value; OnPropertyChanged("MainWindow_NewProjectTitle"); } }
        public string MainWindow_SaveProject { get => _MainWindow_SaveProject; private set { _MainWindow_SaveProject = value; OnPropertyChanged("MainWindow_SaveProject"); } }
        public string MainWindow_SaveProjectDialog { get => _MainWindow_SaveProjectDialog; private set { _MainWindow_SaveProjectDialog = value; OnPropertyChanged("MainWindow_SaveProjectDialog"); } }
        public string MainWindow_Settings { get => _MainWindow_Settings; private set { _MainWindow_Settings = value; OnPropertyChanged("MainWindow_Settings"); } }
        public string MainWindow_TableOfGene { get => _MainWindow_TableOfGene; private set { _MainWindow_TableOfGene = value; OnPropertyChanged("MainWindow_TableOfGene"); } }
        public string MainWindow_Title { get => _MainWindow_Title; private set { _MainWindow_Title = value; OnPropertyChanged("MainWindow_Title"); } }
        public string MessageDeleteAllele { get => _MessageDeleteAllele; private set { _MessageDeleteAllele = value; OnPropertyChanged("MessageDeleteAllele"); } }
        public string MessageDeleteAlleleFromLocus { get => _MessageDeleteAlleleFromLocus; private set { _MessageDeleteAlleleFromLocus = value; OnPropertyChanged("MessageDeleteAlleleFromLocus"); } }
        public string MessageDeleteAlleles { get => _MessageDeleteAlleles; private set { _MessageDeleteAlleles = value; OnPropertyChanged("MessageDeleteAlleles"); } }
        public string MessageDeleteLocus { get => _MessageDeleteLocus; private set { _MessageDeleteLocus = value; OnPropertyChanged("MessageDeleteLocus"); } }
        public string MessageDeleteLocuses { get => _MessageDeleteLocuses; private set { _MessageDeleteLocuses = value; OnPropertyChanged("MessageDeleteLocuses"); } }
        public string MessageDeleteProfile { get => _MessageDeleteProfile; private set { _MessageDeleteProfile = value; OnPropertyChanged("MessageDeleteProfile"); } }
        public string MessageDeleteProfiles { get => _MessageDeleteProfiles; private set { _MessageDeleteProfiles = value; OnPropertyChanged("MessageDeleteProfiles"); } }
        public string MessageDeleteSynonym { get => _MessageDeleteSynonym; private set { _MessageDeleteSynonym = value; OnPropertyChanged("MessageDeleteSynonym"); } }
        public string MessageDeleteSynonyms { get => _MessageDeleteSynonyms; private set { _MessageDeleteSynonyms = value; OnPropertyChanged("MessageDeleteSynonyms"); } }
        public string MessageErrorAuthorization { get => _MessageErrorAuthorization; private set { _MessageErrorAuthorization = value; OnPropertyChanged("MessageErrorAuthorization"); } }
        public string MessageRestoreColor { get => _MessageRestoreColor; private set { _MessageRestoreColor = value; OnPropertyChanged("MessageRestoreColor"); } }
        public string Open_Profile { get => _Open_Profile; private set { _Open_Profile = value; OnPropertyChanged("Open_Profile"); } }
        public string OpenGenotypeFile_Title { get => _OpenGenotypeFile_Title; private set { _OpenGenotypeFile_Title = value; OnPropertyChanged("OpenGenotypeFile_Title"); } }
        public string ProfileFromFileWindow_Title { get => _ProfileFromFileWindow_Title; private set { _ProfileFromFileWindow_Title = value; OnPropertyChanged("ProfileFromFileWindow_Title"); } }
        public string ProfileWindow_AddAlleles { get => _ProfileWindow_AddAlleles; private set { _ProfileWindow_AddAlleles = value; OnPropertyChanged("ProfileWindow_AddAlleles"); } }
        public string ProfileWindow_AddProfile { get => _ProfileWindow_AddProfile; private set { _ProfileWindow_AddProfile = value; OnPropertyChanged("ProfileWindow_AddProfile"); } }
        public string ProfileWindow_Alleles { get => _ProfileWindow_Alleles; private set { _ProfileWindow_Alleles = value; OnPropertyChanged("ProfileWindow_Alleles"); } }
        public string ProfileWindow_AllLocuses { get => _ProfileWindow_AllLocuses; private set { _ProfileWindow_AllLocuses = value; OnPropertyChanged("ProfileWindow_AllLocuses"); } }
        public string ProfileWindow_DeleteAlleles { get => _ProfileWindow_DeleteAlleles; private set { _ProfileWindow_DeleteAlleles = value; OnPropertyChanged("ProfileWindow_DeleteAlleles"); } }
        public string ProfileWindow_DeleteProfile { get => _ProfileWindow_DeleteProfile; private set { _ProfileWindow_DeleteProfile = value; OnPropertyChanged("ProfileWindow_DeleteProfile"); } }
        public string ProfileWindow_DirectIdentification { get => _ProfileWindow_DirectIdentification; private set { _ProfileWindow_DirectIdentification = value; OnPropertyChanged("ProfileWindow_DirectIdentification"); } }
        public string ProfileWindow_EditProfile { get => _ProfileWindow_EditProfile; private set { _ProfileWindow_EditProfile = value; OnPropertyChanged("ProfileWindow_EditProfile"); } }
        public string ProfileWindow_LoadProfile { get => _ProfileWindow_LoadProfile; private set { _ProfileWindow_LoadProfile = value; OnPropertyChanged("ProfileWindow_LoadProfile"); } }
        public string ProfileWindow_NameProfile { get => _ProfileWindow_NameProfile; private set { _ProfileWindow_NameProfile = value; OnPropertyChanged("ProfileWindow_NameProfile"); } }
        public string ProfileWindow_Profiles { get => _ProfileWindow_Profiles; private set { _ProfileWindow_Profiles = value; OnPropertyChanged("ProfileWindow_Profiles"); } }
        public string ProfileWindow_SelectedLocuses { get => _ProfileWindow_SelectedLocuses; private set { _ProfileWindow_SelectedLocuses = value; OnPropertyChanged("ProfileWindow_SelectedLocuses"); } }
        public string ProfileWindow_Title { get => _ProfileWindow_Title; private set { _ProfileWindow_Title = value; OnPropertyChanged("ProfileWindow_Title"); } }
        public string ProfileWindow_TypeProfile { get => _ProfileWindow_TypeProfile; private set { _ProfileWindow_TypeProfile = value; OnPropertyChanged("ProfileWindow_TypeProfile"); } }
        public string ResearchMethod_Direct { get => _ResearchMethod_Direct; private set { _ResearchMethod_Direct = value; OnPropertyChanged("ResearchMethod_Direct"); } }
        public string ResearchMethod_Likelihood { get => _ResearchMethod_Likelihood; private set { _ResearchMethod_Likelihood = value; OnPropertyChanged("ResearchMethod_Likelihood"); } }
        public string ResearchMethod_None { get => _ResearchMethod_None; private set { _ResearchMethod_None = value; OnPropertyChanged("ResearchMethod_None"); } }
        public string ResearchMethod_Title { get => _ResearchMethod_Title; private set { _ResearchMethod_Title = value; OnPropertyChanged("ResearchMethod_Title"); } }
        public string SelectAlleleDialog_Title { get => _SelectAlleleDialog_Title; private set { _SelectAlleleDialog_Title = value; OnPropertyChanged("SelectAlleleDialog_Title"); } }
        public string SettingsWindow_Confirmations { get => _SettingsWindow_Confirmations; private set { _SettingsWindow_Confirmations = value; OnPropertyChanged("SettingsWindow_Confirmations"); } }
        public string SettingsWindow_ConfirmDeleteAllele { get => _SettingsWindow_ConfirmDeleteAllele; private set { _SettingsWindow_ConfirmDeleteAllele = value; OnPropertyChanged("SettingsWindow_ConfirmDeleteAllele"); } }
        public string SettingsWindow_ConfirmDeleteLocus { get => _SettingsWindow_ConfirmDeleteLocus; private set { _SettingsWindow_ConfirmDeleteLocus = value; OnPropertyChanged("SettingsWindow_ConfirmDeleteLocus"); } }
        public string SettingsWindow_ConfirmDeleteProfile { get => _SettingsWindow_ConfirmDeleteProfile; private set { _SettingsWindow_ConfirmDeleteProfile = value; OnPropertyChanged("SettingsWindow_ConfirmDeleteProfile"); } }
        public string SettingsWindow_ConfirmDeleteSynonym { get => _SettingsWindow_ConfirmDeleteSynonym; private set { _SettingsWindow_ConfirmDeleteSynonym = value; OnPropertyChanged("SettingsWindow_ConfirmDeleteSynonym"); } }
        public string SettingsWindow_ShowMenu { get => _SettingsWindow_ShowMenu; private set { _SettingsWindow_ShowMenu = value; OnPropertyChanged("SettingsWindow_ShowMenu"); } }
        public string SettingsWindow_ShowStatusBar { get => _SettingsWindow_ShowStatusBar; private set { _SettingsWindow_ShowStatusBar = value; OnPropertyChanged("SettingsWindow_ShowStatusBar"); } }
        public string SettingsWindow_ShowToolBar { get => _SettingsWindow_ShowToolBar; private set { _SettingsWindow_ShowToolBar = value; OnPropertyChanged("SettingsWindow_ShowToolBar"); } }
        public string SettingsWindow_Title { get => _SettingsWindow_Title; private set { _SettingsWindow_Title = value; OnPropertyChanged("SettingsWindow_Title"); } }
        public string SettingsWindow_ViewControl { get => _SettingsWindow_ViewControl; private set { _SettingsWindow_ViewControl = value; OnPropertyChanged("SettingsWindow_ViewControl"); } }
        public string SettingsWindow_ViewExpert { get => _SettingsWindow_ViewExpert; private set { _SettingsWindow_ViewExpert = value; OnPropertyChanged("SettingsWindow_ViewExpert"); } }
        public string SettingsWindow_ViewExpertTitle { get => _SettingsWindow_ViewExpertTitle; private set { _SettingsWindow_ViewExpertTitle = value; OnPropertyChanged("SettingsWindow_ViewExpertTitle"); } }
        public string SettingsWindow_ViewProfile { get => _SettingsWindow_ViewProfile; private set { _SettingsWindow_ViewProfile = value; OnPropertyChanged("SettingsWindow_ViewProfile"); } }
        public string SettingsWindows_Actions { get => _SettingsWindows_Actions; private set { _SettingsWindows_Actions = value; OnPropertyChanged("SettingsWindows_Actions"); } }
        public string SettingsWindows_Admin { get => _SettingsWindows_Admin; private set { _SettingsWindows_Admin = value; OnPropertyChanged("SettingsWindows_Admin"); } }
        public string SettingsWindows_Clear { get => _SettingsWindows_Clear; private set { _SettingsWindows_Clear = value; OnPropertyChanged("SettingsWindows_Clear"); } }
        public string SettingsWindows_ClearPswdMessage { get => _SettingsWindows_ClearPswdMessage; private set { _SettingsWindows_ClearPswdMessage = value; OnPropertyChanged("SettingsWindows_ClearPswdMessage"); } }
        public string SettingsWindows_CloseAdmin { get => _SettingsWindows_CloseAdmin; private set { _SettingsWindows_CloseAdmin = value; OnPropertyChanged("SettingsWindows_CloseAdmin"); } }
        public string SettingsWindows_Controls { get => _SettingsWindows_Controls; private set { _SettingsWindows_Controls = value; OnPropertyChanged("SettingsWindows_Controls"); } }
        public string SettingsWindows_Create { get => _SettingsWindows_Create; private set { _SettingsWindows_Create = value; OnPropertyChanged("SettingsWindows_Create"); } }
        public string SettingsWindows_ErrorLengthConvert { get => _SettingsWindows_ErrorLengthConvert; private set { _SettingsWindows_ErrorLengthConvert = value; OnPropertyChanged("SettingsWindows_ErrorLengthConvert"); } }
        public string SettingsWindows_ErrorLengthPswd { get => _SettingsWindows_ErrorLengthPswd; private set { _SettingsWindows_ErrorLengthPswd = value; OnPropertyChanged("SettingsWindows_ErrorLengthPswd"); } }
        public string SettingsWindows_ErrorTimeConvert { get => _SettingsWindows_ErrorTimeConvert; private set { _SettingsWindows_ErrorTimeConvert = value; OnPropertyChanged("SettingsWindows_ErrorTimeConvert"); } }
        public string SettingsWindows_Experts { get => _SettingsWindows_Experts; private set { _SettingsWindows_Experts = value; OnPropertyChanged("SettingsWindows_Experts"); } }
        public string SettingsWindows_FromFile { get => _SettingsWindows_FromFile; private set { _SettingsWindows_FromFile = value; OnPropertyChanged("SettingsWindows_FromFile"); } }
        public string SettingsWindows_Interface { get => _SettingsWindows_Interface; private set { _SettingsWindows_Interface = value; OnPropertyChanged("SettingsWindows_Interface"); } }
        public string SettingsWindows_MatchingAllele { get => _SettingsWindows_MatchingAllele; private set { _SettingsWindows_MatchingAllele = value; OnPropertyChanged("SettingsWindows_MatchingAllele"); } }
        public string SettingsWindows_MatchingProfile { get => _SettingsWindows_MatchingProfile; private set { _SettingsWindows_MatchingProfile = value; OnPropertyChanged("SettingsWindows_MatchingProfile"); } }
        public string SettingsWindows_MissingAllele { get => _SettingsWindows_MissingAllele; private set { _SettingsWindows_MissingAllele = value; OnPropertyChanged("SettingsWindows_MissingAllele"); } }
        public string SettingsWindows_NewPswd { get => _SettingsWindows_NewPswd; private set { _SettingsWindows_NewPswd = value; OnPropertyChanged("SettingsWindows_NewPswd"); } }
        public string SettingsWindows_NewPswdMessage { get => _SettingsWindows_NewPswdMessage; private set { _SettingsWindows_NewPswdMessage = value; OnPropertyChanged("SettingsWindows_NewPswdMessage"); } }
        public string SettingsWindows_NotMatchedAllele { get => _SettingsWindows_NotMatchedAllele; private set { _SettingsWindows_NotMatchedAllele = value; OnPropertyChanged("SettingsWindows_NotMatchedAllele"); } }
        public string SettingsWindows_Other { get => _SettingsWindows_Other; private set { _SettingsWindows_Other = value; OnPropertyChanged("SettingsWindows_Other"); } }
        public string SettingsWindows_PassLength { get => _SettingsWindows_PassLength; private set { _SettingsWindows_PassLength = value; OnPropertyChanged("SettingsWindows_PassLength"); } }
        public string SettingsWindows_Profiles { get => _SettingsWindows_Profiles; private set { _SettingsWindows_Profiles = value; OnPropertyChanged("SettingsWindows_Profiles"); } }
        public string SettingsWindows_Projects { get => _SettingsWindows_Projects; private set { _SettingsWindows_Projects = value; OnPropertyChanged("SettingsWindows_Projects"); } }
        public string SettingsWindows_Research { get => _SettingsWindows_Research; private set { _SettingsWindows_Research = value; OnPropertyChanged("SettingsWindows_Research"); } }
        public string SettingsWindows_StructOfFile { get => _SettingsWindows_StructOfFile; private set { _SettingsWindows_StructOfFile = value; OnPropertyChanged("SettingsWindows_StructOfFile"); } }
        public string SettingsWindows_TemplateReport { get => _SettingsWindows_TemplateReport; private set { _SettingsWindows_TemplateReport = value; OnPropertyChanged("SettingsWindows_TemplateReport"); } }
        public string SettingsWindows_TemplateSaved { get => _SettingsWindows_TemplateSaved; private set { _SettingsWindows_TemplateSaved = value; OnPropertyChanged("SettingsWindows_TemplateSaved"); } }
        public string SettingsWindows_TextLighting { get => _SettingsWindows_TextLighting; private set { _SettingsWindows_TextLighting = value; OnPropertyChanged("SettingsWindows_TextLighting"); } }
        public string SettingsWindows_TimeCloseAdmin { get => _SettingsWindows_TimeCloseAdmin; private set { _SettingsWindows_TimeCloseAdmin = value; OnPropertyChanged("SettingsWindows_TimeCloseAdmin"); } }
        public string SettingsWindows_Uncalculated { get => _SettingsWindows_Uncalculated; private set { _SettingsWindows_Uncalculated = value; OnPropertyChanged("SettingsWindows_Uncalculated"); } }
        public string SettingsWindows_Lang { get => _SettingsWindows_Lang; private set { _SettingsWindows_Lang = value; OnPropertyChanged("SettingsWindows_Lang"); } }
        public string SettingsWindows_CopyDb { get => _SettingsWindows_CopyDb; private set { _SettingsWindows_CopyDb = value; OnPropertyChanged("SettingsWindows_CopyDb"); } }
        public string CopyDb_Title { get => _CopyDb_Title; private set { _CopyDb_Title = value; OnPropertyChanged("CopyDb_Title"); } }
        public string SettingsWindows_CopySaved { get => _SettingsWindows_CopySaved; private set { _SettingsWindows_CopySaved = value; OnPropertyChanged("SettingsWindows_CopySaved"); } }
        public string PasswordRule { get => _PasswordRule; private set { _PasswordRule = value; OnPropertyChanged("PasswordRule"); } }
        public string ModeratorPasswordRule { get => _ModeratorPasswordRule; private set { _ModeratorPasswordRule = value; OnPropertyChanged("ModeratorPasswordRule"); } }
        public string TrialWindow_Caption { get => _TrialWindow_Caption; private set { _TrialWindow_Caption = value; OnPropertyChanged("TrialWindow_Caption"); } }
        public string TrialWindow_Text { get => _TrialWindow_Text; private set { _TrialWindow_Text = value; OnPropertyChanged("TrialWindow_Text"); } }
        public string TrialWindow_SaveKey { get => _TrialWindow_SaveKey; private set { _TrialWindow_SaveKey = value; OnPropertyChanged("TrialWindow_SaveKey"); } }
        public string TrialWindow_Success { get => _TrialWindow_Success; private set { _TrialWindow_Success = value; OnPropertyChanged("TrialWindow_Success"); } }
        public string SettingsWindows_ImpExp { get => _SettingsWindows_ImpExp; private set { _SettingsWindows_ImpExp = value; OnPropertyChanged("SettingsWindows_ImpExp"); } }
        public string SettingsWindow_PriorityP { get => _SettingsWindow_PriorityP; private set { _SettingsWindow_PriorityP = value; OnPropertyChanged("SettingsWindow_PriorityP"); } }
        public string SettingWindow_Library { get => _SettingWindow_Library; private set { _SettingWindow_Library = value; OnPropertyChanged("SettingWindow_Library"); } }
        public string SettingsWindows_Export { get => _SettingsWindows_Export; private set { _SettingsWindows_Export = value; OnPropertyChanged("SettingsWindows_Export"); } }
        public string SettingsWindow_Import { get => _SettingsWindow_Import; private set { _SettingsWindow_Import = value; OnPropertyChanged("SettingsWindow_Import"); } }
        public string SettingWindows_Pswd { get => _SettingWindows_Pswd; private set { _SettingWindows_Pswd = value; OnPropertyChanged("SettingWindows_Pswd"); } }
        public string SettingsWindow_CloseMdAfter { get => _SettingsWindow_CloseMdAfter; private set { _SettingsWindow_CloseMdAfter = value; OnPropertyChanged("SettingsWindow_CloseMdAfter"); } }
        public string SettingsWindow_Sec { get => _SettingsWindow_Sec; private set { _SettingsWindow_Sec = value; OnPropertyChanged("SettingsWindow_Sec"); } }
        public string SettingsWindow_Pswds { get => _SettingsWindow_Pswds; private set { _SettingsWindow_Pswds = value; OnPropertyChanged("SettingsWindow_Pswds"); } }
        public string SettingsWindow_CloseNow { get => _SettingsWindow_CloseNow; private set { _SettingsWindow_CloseNow = value; OnPropertyChanged("SettingsWindow_CloseNow"); } }
        public string SettingWindows_Return { get => _SettingWindows_Return; private set { _SettingWindows_Return = value; OnPropertyChanged("SettingWindows_Return"); } }
        public string SettingsWindow_FullReturn { get => _SettingsWindow_FullReturn; private set { _SettingsWindow_FullReturn = value; OnPropertyChanged("SettingsWindow_FullReturn"); } }
        public string SettingsWindow_DS { get => _SettingsWindow_DS; private set { _SettingsWindow_DS = value; OnPropertyChanged("SettingsWindow_DS"); } }
        public string SettingsWindow_NewAdmin { get => _SettingsWindow_NewAdmin; private set { _SettingsWindow_NewAdmin = value; OnPropertyChanged("SettingsWindow_NewAdmin"); } }
        public string SettingsWindow_NewModer { get => _SettingsWindow_NewModer; private set { _SettingsWindow_NewModer = value; OnPropertyChanged("SettingsWindow_NewModer"); } }

        #endregion

        public void Load()
        {
            Dictionary<string, string> res = Fb.Dictionary.LoadResources(Common.Settings.Lang);
            VersionDb = Fb.Dictionary.GetVersionDb(Fb.Connect);

            AdminPswd_Confirm = res["AdminPswd_Confirm"];
            AdminUser = res["AdminUser"];
            ModeratorUser = res["ModeratorUser"];
            AdminPswd_Message = res["AdminPswd_Message"];
            AdminPswd_Pswd = res["AdminPswd_Pswd"];
            AdminPswd_Title = res["AdminPswd_Title"];
            AlleleDialogWindow_Freq = res["AlleleDialogWindow_Freq"];
            AlleleDialogWindow_Name = res["AlleleDialogWindow_Name"];
            BlendWindow_Allaged = res["BlendWindow_Allaged"];
            BlendWindow_Blend = res["BlendWindow_Blend"];
            BlendWindow_First = res["BlendWindow_First"];
            BlendWindow_Known = res["BlendWindow_Known"];
            BlendWindow_known_p1_name = res["BlendWindow_known_p1_name"];
            BlendWindow_KnownPerson = res["BlendWindow_KnownPerson"];
            BlendWindow_Method1 = res["BlendWindow_Method1"];
            BlendWindow_Method2 = res["BlendWindow_Method2"];
            BlendWindow_Method3 = res["BlendWindow_Method3"];
            BlendWindow_Method4 = res["BlendWindow_Method4"];
            BlendWindow_Method5 = res["BlendWindow_Method5"];
            BlendWindow_Method6 = res["BlendWindow_Method6"];
            BlendWindow_Method7 = res["BlendWindow_Method7"];
            BlendWindow_Method8 = res["BlendWindow_Method8"];
            BlendWindow_p1_p2_name = res["BlendWindow_p1_p2_name"];
            BlendWindow_Persons = res["BlendWindow_Persons"];
            BlendWindow_Reason1 = res["BlendWindow_Reason1"];
            BlendWindow_Reason2 = res["BlendWindow_Reason2"];
            BlendWindow_Reason3 = res["BlendWindow_Reason3"];
            BlendWindow_Reason4 = res["BlendWindow_Reason4"];
            BlendWindow_Reason5 = res["BlendWindow_Reason5"];
            BlendWindow_Reason6 = res["BlendWindow_Reason6"];
            BlendWindow_Second = res["BlendWindow_Second"];
            BlendWindow_select_method = res["BlendWindow_select_method"];
            BlendWindow_Third = res["BlendWindow_Third"];
            BlendWindow_Unknown = res["BlendWindow_Unknown"];
            Button_Cancel = res["Button_Cancel"];
            Button_Clear = res["Button_Clear"];
            Button_Ok = res["Button_Ok"];
            Button_Restore = res["Button_Restore"];
            Button_Save = res["Button_Save"];
            Button_Close = res["Button_Close"];
            CognationPresenter_MethodNull = res["CognationPresenter_MethodNull"];
            CognationPresenter_MethodOneKnownPresumed = res["CognationPresenter_MethodOneKnownPresumed"];
            CognationPresenter_MethodOneParent = res["CognationPresenter_MethodOneParent"];
            CognationPresenter_MethodTwoTwoProspective = res["CognationPresenter_MethodTwoTwoProspective"];
            CognationWindow_Excel = res["CognationWindow_Excel"];
            CognationWindow_Known_Parent = res["CognationWindow_Known_Parent"];
            CognationWindow_Locus = res["CognationWindow_Locus"];
            CognationWindow_LocusMismatch = res["CognationWindow_LocusMismatch"];
            CognationWindow_LocusMismatchText = res["CognationWindow_LocusMismatchText"];
            CognationWindow_Reason1 = res["CognationWindow_Reason1"];
            CognationWindow_Title = res["CognationWindow_Title"];
            CognationWindow_Word = res["CognationWindow_Word"];
            ColorLegend_Controls = res["ColorLegend_Controls"];
            ColorLegend_Experts = res["ColorLegend_Experts"];
            ColorLegend_FromFile = res["ColorLegend_FromFile"];
            ColorLegend_Profiles = res["ColorLegend_Profiles"];
            ColorLegend_WrongLocusAllele = res["ColorLegend_WrongLocusAllele"];
            CompareWindow_Child = res["CompareWindow_Child"];
            CompareWindow_DirectF = res["CompareWindow_DirectF"];
            CompareWindow_DirectHypo = res["CompareWindow_DirectHypo"];
            CompareWindow_Formula = res["CompareWindow_Formula"];
            CompareWindow_FreqAllele = res["CompareWindow_FreqAllele"];
            CompareWindow_Inverse = res["CompareWindow_Inverse"];
            CompareWindow_Invert = res["CompareWindow_Invert"];
            CompareWindow_ParentFirst = res["CompareWindow_ParentFirst"];
            CompareWindow_ParentSecond = res["CompareWindow_ParentSecond"];
            CompareWindow_Result = res["CompareWindow_Result"];
            CompareWindow_ResultD = res["CompareWindow_ResultD"];
            CompareWindow_ResultLR = res["CompareWindow_ResultLR"];
            CompareWindow_ResultR = res["CompareWindow_ResultR"];
            CompareWindow_ReverseF = res["CompareWindow_ReverseF"];
            CompareWindow_ReverseHypo = res["CompareWindow_ReverseHypo"];
            CompareWindow_Total = res["CompareWindow_Total"];
            DirectIdentity_Message = res["DirectIdentity_Message"];
            ExceptionApplication = res["ExceptionApplication"];
            ExceptionBaseInfo = res["ExceptionBaseInfo"];
            ExceptionBaseWarrning = res["ExceptionBaseWarrning"];
            ExceptionExistsAlleleForLocus = res["ExceptionExistsAlleleForLocus"];
            ExceptionFileExError = res["ExceptionFileExError"];
            ExceptionInstallExcel = res["ExceptionInstallExcel"];
            ExceptionInstallWord = res["ExceptionInstallWord"];
            ExceptionLocusFileFound = res["ExceptionLocusFileFound"];
            ExceptionNullLocusName = res["ExceptionNullLocusName"];
            ExceptionTemplateFound = res["ExceptionTemplateFound"];
            ExceptionUniqueAlleleName = res["ExceptionUniqueAlleleName"];
            ExceptionUniqueLocusName = res["ExceptionUniqueLocusName"];
            ExceptionHeightVersion = res["ExceptionHeightVersion"];
            GeneTable_Title = res["GeneTable_Title"];
            GeneTable_UploadToExcel = res["GeneTable_UploadToExcel"];
            GeneTable_UploadToWord = res["GeneTable_UploadToWord"];
            LocusDialogWindow_IsCalc = res["LocusDialogWindow_IsCalc"];
            LocusDialogWindow_LocusName = res["LocusDialogWindow_LocusName"];
            LocusDialogWindow_MinFreq = res["LocusDialogWindow_MinFreq"];
            LocusWindow_AlleleAdd = res["LocusWindow_AlleleAdd"];
            LocusWindow_AlleleDelete = res["LocusWindow_AlleleDelete"];
            LocusWindow_AlleleEdit = res["LocusWindow_AlleleEdit"];
            LocusWindow_Allelies = res["LocusWindow_Allelies"];
            LocusWindow_Excel = res["LocusWindow_Excel"];
            LocusWindow_Freq = res["LocusWindow_Freq"];
            LocusWindow_LocusAdd = res["LocusWindow_LocusAdd"];
            LocusWindow_LocusDelete = res["LocusWindow_LocusDelete"];
            LocusWindow_LocusEdit = res["LocusWindow_LocusEdit"];
            LocusWindow_Synonym = res["LocusWindow_Synonym"];
            LocusWindow_SynonymAdd = res["LocusWindow_SynonymAdd"];
            LocusWindow_SynonymDelete = res["LocusWindow_SynonymDelete"];
            LocusWindow_SynonymEdit = res["LocusWindow_SynonymEdit"];
            LocusWindow_Title = res["LocusWindow_Title"];
            LocusWindows_LocusDown = res["LocusWindows_LocusDown"];
            LocusWindows_LocusUp = res["LocusWindows_LocusUp"];
            MainWindow_About = res["MainWindow_About"];
            MainWindow_Action = res["MainWindow_Action"];
            MainWindow_Admin = res["MainWindow_Admin"];
            MainWindow_Close = res["MainWindow_Close"];
            MainWindow_Cognation = res["MainWindow_Cognation"];
            MainWindow_Compare = res["MainWindow_Compare"];
            MainWindow_Counting = res["MainWindow_Counting"];
            MainWindow_Experts = res["MainWindow_Experts"];
            MainWindow_File = res["MainWindow_File"];
            MainWindow_Help = res["MainWindow_Help"];
            MainWindow_LoadProfject = res["MainWindow_LoadProfject"];
            MainWindow_Locuses = res["MainWindow_Locuses"];
            MainWindow_Mix = res["MainWindow_Mix"];
            MainWindow_NewProfject = res["MainWindow_NewProfject"];
            MainWindow_NewProjectTitle = res["MainWindow_NewProjectTitle"];
            MainWindow_SaveProject = res["MainWindow_SaveProject"];
            MainWindow_SaveProjectDialog = res["MainWindow_SaveProjectDialog"];
            MainWindow_Settings = res["MainWindow_Settings"];
            MainWindow_TableOfGene = res["MainWindow_TableOfGene"];
            MainWindow_Title = res["MainWindow_Title"];
            MessageDeleteAllele = res["MessageDeleteAllele"];
            MessageDeleteAlleleFromLocus = res["MessageDeleteAlleleFromLocus"];
            MessageDeleteAlleles = res["MessageDeleteAlleles"];
            MessageDeleteLocus = res["MessageDeleteLocus"];
            MessageDeleteLocuses = res["MessageDeleteLocuses"];
            MessageDeleteProfile = res["MessageDeleteProfile"];
            MessageDeleteProfiles = res["MessageDeleteProfiles"];
            MessageDeleteSynonym = res["MessageDeleteSynonym"];
            MessageDeleteSynonyms = res["MessageDeleteSynonyms"];
            MessageErrorAuthorization = res["MessageErrorAuthorization"];
            MessageRestoreColor = res["MessageRestoreColor"];
            Open_Profile = res["Open_Profile"];
            OpenGenotypeFile_Title = res["OpenGenotypeFile_Title"];
            ProfileFromFileWindow_Title = res["ProfileFromFileWindow_Title"];
            ProfileWindow_AddAlleles = res["ProfileWindow_AddAlleles"];
            ProfileWindow_AddProfile = res["ProfileWindow_AddProfile"];
            ProfileWindow_Alleles = res["ProfileWindow_Alleles"];
            ProfileWindow_AllLocuses = res["ProfileWindow_AllLocuses"];
            ProfileWindow_DeleteAlleles = res["ProfileWindow_DeleteAlleles"];
            ProfileWindow_DeleteProfile = res["ProfileWindow_DeleteProfile"];
            ProfileWindow_DirectIdentification = res["ProfileWindow_DirectIdentification"];
            ProfileWindow_EditProfile = res["ProfileWindow_EditProfile"];
            ProfileWindow_LoadProfile = res["ProfileWindow_LoadProfile"];
            ProfileWindow_NameProfile = res["ProfileWindow_NameProfile"];
            ProfileWindow_Profiles = res["ProfileWindow_Profiles"];
            ProfileWindow_SelectedLocuses = res["ProfileWindow_SelectedLocuses"];
            ProfileWindow_Title = res["ProfileWindow_Title"];
            ProfileWindow_TypeProfile = res["ProfileWindow_TypeProfile"];
            ResearchMethod_Direct = res["ResearchMethod_Direct"];
            ResearchMethod_Likelihood = res["ResearchMethod_Likelihood"];
            ResearchMethod_None = res["ResearchMethod_None"];
            ResearchMethod_Title = res["ResearchMethod_Title"];
            SelectAlleleDialog_Title = res["SelectAlleleDialog_Title"];
            SettingsWindow_Confirmations = res["SettingsWindow_Confirmations"];
            SettingsWindow_ConfirmDeleteAllele = res["SettingsWindow_ConfirmDeleteAllele"];
            SettingsWindow_ConfirmDeleteLocus = res["SettingsWindow_ConfirmDeleteLocus"];
            SettingsWindow_ConfirmDeleteProfile = res["SettingsWindow_ConfirmDeleteProfile"];
            SettingsWindow_ConfirmDeleteSynonym = res["SettingsWindow_ConfirmDeleteSynonym"];
            SettingsWindow_ShowMenu = res["SettingsWindow_ShowMenu"];
            SettingsWindow_ShowStatusBar = res["SettingsWindow_ShowStatusBar"];
            SettingsWindow_ShowToolBar = res["SettingsWindow_ShowToolBar"];
            SettingsWindow_Title = res["SettingsWindow_Title"];
            SettingsWindow_ViewControl = res["SettingsWindow_ViewControl"];
            SettingsWindow_ViewExpert = res["SettingsWindow_ViewExpert"];
            SettingsWindow_ViewExpertTitle = res["SettingsWindow_ViewExpertTitle"];
            SettingsWindow_ViewProfile = res["SettingsWindow_ViewProfile"];
            SettingsWindows_Actions = res["SettingsWindows_Actions"];
            SettingsWindows_Admin = res["SettingsWindows_Admin"];
            SettingsWindows_Clear = res["SettingsWindows_Clear"];
            SettingsWindows_ClearPswdMessage = res["SettingsWindows_ClearPswdMessage"];
            SettingsWindows_CloseAdmin = res["SettingsWindows_CloseAdmin"];
            SettingsWindows_Controls = res["SettingsWindows_Controls"];
            SettingsWindows_Create = res["SettingsWindows_Create"];
            SettingsWindows_ErrorLengthConvert = res["SettingsWindows_ErrorLengthConvert"];
            SettingsWindows_ErrorLengthPswd = res["SettingsWindows_ErrorLengthPswd"];
            SettingsWindows_ErrorTimeConvert = res["SettingsWindows_ErrorTimeConvert"];
            SettingsWindows_Experts = res["SettingsWindows_Experts"];
            SettingsWindows_FromFile = res["SettingsWindows_FromFile"];
            SettingsWindows_Interface = res["SettingsWindows_Interface"];
            SettingsWindows_MatchingAllele = res["SettingsWindows_MatchingAllele"];
            SettingsWindows_MatchingProfile = res["SettingsWindows_MatchingProfile"];
            SettingsWindows_MissingAllele = res["SettingsWindows_MissingAllele"];
            SettingsWindows_NewPswd = res["SettingsWindows_NewPswd"];
            SettingsWindows_NewPswdMessage = res["SettingsWindows_NewPswdMessage"];
            SettingsWindows_NotMatchedAllele = res["SettingsWindows_NotMatchedAllele"];
            SettingsWindows_Other = res["SettingsWindows_Other"];
            SettingsWindows_PassLength = res["SettingsWindows_PassLength"];
            SettingsWindows_Profiles = res["SettingsWindows_Profiles"];
            SettingsWindows_Projects = res["SettingsWindows_Projects"];
            SettingsWindows_Research = res["SettingsWindows_Research"];
            SettingsWindows_StructOfFile = res["SettingsWindows_StructOfFile"];
            SettingsWindows_TemplateReport = res["SettingsWindows_TemplateReport"];
            SettingsWindows_TemplateSaved = res["SettingsWindows_TemplateSaved"];
            SettingsWindows_TextLighting = res["SettingsWindows_TextLighting"];
            SettingsWindows_TimeCloseAdmin = res["SettingsWindows_TimeCloseAdmin"];
            SettingsWindows_Uncalculated = res["SettingsWindows_Uncalculated"];
            SettingsWindows_Lang = res["SettingsWindows_Lang"];
            SettingsWindows_CopyDb = res["SettingsWindows_CopyDb"];
            CopyDb_Title = res["CopyDb_Title"];
            SettingsWindows_CopySaved = res["SettingsWindows_CopySaved"];
            PasswordRule = res["PasswordRule"];
            ModeratorPasswordRule = res["ModeratorPasswordRule"];
            ProfileWindow_ImportExpert = res["ProfileWindow_ImportExpert"];
            ProfileWindow_ExportExpert = res["ProfileWindow_ExportExpert"];
            ExceptionLoadFile = res["ExceptionLoadFile"];
            ExceptionNotExpertControl = res["ExceptionNotExpertControl"];
            TrialWindow_Caption = res["TrialWindow_Caption"];
            TrialWindow_Text = res["TrialWindow_Text"];
            TrialWindow_SaveKey = res["TrialWindow_SaveKey"];
            TrialWindow_Success = res["TrialWindow_Success"];
            SettingsWindows_ImpExp = res["SettingsWindows_ImpExp"];
            SettingsWindow_PriorityP = res["SettingsWindow_PriorityP"];
            SettingWindow_Library = res["SettingWindow_Library"];
            SettingsWindows_Export = res["SettingsWindows_Export"];
            SettingsWindow_Import = res["SettingsWindow_Import"];
            SettingWindows_Pswd = res["SettingWindows_Pswd"];
            SettingsWindow_CloseMdAfter = res["SettingsWindow_CloseMdAfter"];
            SettingsWindow_Sec = res["SettingsWindow_Sec"];
            SettingsWindow_Pswds = res["SettingsWindow_Pswds"];
            SettingsWindow_CloseNow = res["SettingsWindow_CloseNow"];
            SettingWindows_Return = res["SettingWindows_Return"];
            SettingsWindow_FullReturn = res["SettingsWindow_FullReturn"];
            SettingsWindow_DS = res["SettingsWindow_DS"];
            SettingsWindow_NewAdmin = res["SettingsWindow_NewAdmin"];
            SettingsWindow_NewModer = res["SettingsWindow_NewModer"];
            SettingsWindows_TempAllele = res["SettingsWindows_TempAllele"];
            SettingsWindows_DeleteAllTempAllele = res["SettingsWindows_DeleteAllTempAllele"];
            SettingsWindow_ElapsedSet = res["SettingsWindow_ElapsedSet"];
            ProfileWindow_CopyProfile = res["ProfileWindow_CopyProfile"];
            ProfileWindow_ProfileCopied = res["ProfileWindow_ProfileCopied"];
            TrialWindow_DontSave = res["TrialWindow_DontSave"];
            MainWindow_LookHelp = res["MainWindow_LookHelp"];
            CompareWindow_ResultLR_1 = res["CompareWindow_ResultLR_1"];
            CompareWindow_ResultD_1 = res["CompareWindow_ResultD_1"];
            CompareWindow_ResultR_1 = res["CompareWindow_ResultR_1"];
            BlendWindow_Reason7 = res["BlendWindow_Reason7"];
            TrialWindow_DontSave1 = res["TrialWindow_DontSave1"];
            BlendWindow_Reason8 = res["BlendWindow_Reason8"];
            MainWindow_Activate = res["MainWindow_Activate"];
            WrongLocusError = res["WrongLocusError"];
            MessageAllelies = res["MessageAllelies"];
            MessageLocuses = res["MessageLocuses"];
            LocusWindow_UA_ChangeFreq = res["LocusWindow_UA_ChangeFreq"];
            TemplateIK2 = res["TemplateIK2"];
            TemplateIKL = res["TemplateIKL"];
            TemplateDNK = res["TemplateDNK"];
            TemplateName = res["TemplateName"];
            TemplateIKLName = res["TemplateIKLName"];
            TemplateIK2Name = res["TemplateIK2Name"];
            TemplateDNKName = res["TemplateDNKName"];
            TempateCreateCard = res["TempateCreateCard"];
            OpenFolderDialogCard = res["OpenFolderDialogCard"];
            SettingsSaveTemplate = res["SettingsSaveTemplate"];
            SettingsLoadTemplate = res["SettingsLoadTemplate"]; MainWindow_ExportToCard = res["MainWindow_ExportToCard"];
            MainWindows_ExprotIsDone = res["MainWindows_ExprotIsDone"];
            MainWindow_UnloadCardExcel = res["MainWindow_UnloadCardExcel"];
            MessageManyAllele = res["MessageManyAllele"];
            CardCreateIK = res["CardCreateIK"];
            CardExportToFile = res["CardExportToFile"];
            SettingsWindow_PswdChange = res["SettingsWindow_PswdChange"];
            MessageExclamation = res["MessageExclamation"];
            MainWindow_Min = res["MainWindow_Min"];
            MainWindow_Max = res["MainWindow_Max"];
            MainWindow_Restore = res["MainWindow_Restore"];
        }
}
}