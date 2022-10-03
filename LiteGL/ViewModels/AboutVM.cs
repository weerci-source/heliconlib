using LiteGL.CommonSet;
using LIteGL.Core.MVVM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace LiteGL.ViewModels
{
    public class AboutVM : BaseVM
    {
        public AboutVM() : base()
        {
            AssemblyTitle = getAssemblyTitle();
            AssemblyVersion = getAssemblyVersion();
            AssemblyCopyright = getAssemblyCopyright();
        }

#if TRIAL
        public Visibility IsTrial => Visibility.Visible;
#else
        public Visibility IsTrial => Visibility.Collapsed;
#endif

        public string AssemblyTitle { get; }
        public string AssemblyVersion { get; }
        public string AssemblyCopyright { get; }

        public string getAssemblyVersion()
        {
#if TRIAL
            return $"{AssemblyTitle} version ({Assembly.GetExecutingAssembly().GetName().Version}). {Common.Res.MainWindow_Activate} {TrialConst.Item.DateEnd:dd.MM.yyyy}";
#else
            return $"{AssemblyTitle} version ({Assembly.GetExecutingAssembly().GetName().Version})";
#endif

        }

        public string getAssemblyTitle()
        {
            object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyTitleAttribute), false);
            if (attributes.Length > 0)
            {
                AssemblyTitleAttribute titleAttribute = (AssemblyTitleAttribute)attributes[0];
                if (titleAttribute.Title != "")
                {
                    return titleAttribute.Title.Trim();
                }
            }
            return System.IO.Path.GetFileNameWithoutExtension(Assembly.GetExecutingAssembly().CodeBase);
        }

        public string getAssemblyCopyright()
        {
            object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyCopyrightAttribute), false);
            if (attributes.Length == 0)
            {
                return "";
            }
            return ((AssemblyCopyrightAttribute)attributes[0]).Copyright;
        }

#if TRIAL
        private AllwaysExecCommand<object> _SaveKeyCommand;
        public AllwaysExecCommand<object> SaveKeyCommand => _SaveKeyCommand ?? (_SaveKeyCommand = new AllwaysExecCommand<object>(
           obj =>
           {
               Trial.SaveDlg();
           }, this));
#endif
    }
}
