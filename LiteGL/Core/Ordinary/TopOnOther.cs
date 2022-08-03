using System;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace LIteGL.Core.Ordinary
{
    public class TopOnOther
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
                    Process prc = p.Where(n => n.MainWindowHandle != IntPtr.Zero).OrderBy(n => n.StartTime).LastOrDefault();
                    if (prc != null)
                        SetForegroundWindow(prc.MainWindowHandle);
                }
            });
        }
    }
}
