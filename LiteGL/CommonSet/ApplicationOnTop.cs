using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace LiteGL.CommonSet
{
    public class OnTop
    {

        public static void Excel()
        {
            ActivateApp("Excel");
        }

        public static void Word()
        {
            ActivateApp("winword");
        }

        [DllImport("user32.dll", SetLastError = true)]
        static extern bool SetForegroundWindow(IntPtr hWnd);
        static void ActivateApp(string processName)
        {
            Task.Run(() =>
            {
                Process[] p = Process.GetProcessesByName(processName);
                if (p != null)
                {
                    Process prc = p.Where(n => n.MainWindowHandle != IntPtr.Zero).OrderBy(n=>n.StartTime).LastOrDefault();
                    if (prc != null)
                        SetForegroundWindow(prc.MainWindowHandle);
                }
            });
        }
    }
}
