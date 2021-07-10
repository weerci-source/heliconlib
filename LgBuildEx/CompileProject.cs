using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace LGBuild
{
    /// <summary>
    /// Компилирует проект в триальной и релизной версии
    /// </summary>
    public class CompileProject
    {
        /// <summary>
        /// Компилируются версии проекта
        /// </summary>
        public static void Trial()
        {
            // Устанавливается дата окончания триального периода
            //Common.SetTrialDate();
            Common.CompileExec(Ini.Get.BatTrial, "trial.res");
        }

        public static void Release()
        {
            Common.CompileExec(Ini.Get.BatRelease, "release.res");
        }

        public static void DotfuscateTrial()
        {
            Common.DotExec(Ini.Get.PathToBat + "dotTrial.bat", Ini.Get.PathToBat +@"dotTrial.res");
        }
        public static void DotfuscateRelease()
        {
            Common.DotExec(Ini.Get.PathToBat + "dotRelease.bat", Ini.Get.PathToBat + "dotRelease.res");
        }
    }
}
