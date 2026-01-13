using System.ComponentModel;
using System.Diagnostics;

namespace UsbMonitor
{
    internal class ServiceHelper
    {
        public static int Install(string serviceName, string displayName, StartType startType)
        {
            IntPtr scm = Win32.OpenSCManager(null, null, Win32.SCM_ACCESS.GENERIC_WRITE);
            if (scm == IntPtr.Zero) return Error("OpenSCManager failed: " + new Win32Exception().Message);
            try
            {
                string exe = Process.GetCurrentProcess().MainModule!.FileName!;
                string binPath = $"\"{exe}\" --service";

                var service = Win32.CreateService(
                    scm, serviceName, displayName,
                    Win32.SERVICE_ACCESS.SERVICE_ALL_ACCESS,
                    Win32.SERVICE_TYPE.SERVICE_WIN32_OWN_PROCESS,
                    startType == StartType.AutoStart ? Win32.SERVICE_START.SERVICE_AUTO_START : Win32.SERVICE_START.SERVICE_DEMAND_START,
                    Win32.SERVICE_ERROR.SERVICE_ERROR_NORMAL,
                    binPath, null, IntPtr.Zero, null, null, null);

                if (service == IntPtr.Zero) return Error("CreateService failed: " + new Win32Exception().Message);
                Win32.CloseServiceHandle(service);
                Console.WriteLine($"[OK] Service '{serviceName}' installed.");
                return 0;
            }
            finally { Win32.CloseServiceHandle(scm); }
        }

        public static int Uninstall(string serviceName)
        {
            IntPtr scm = Win32.OpenSCManager(null, null, Win32.SCM_ACCESS.GENERIC_WRITE);
            if (scm == IntPtr.Zero) return Error("OpenSCManager failed: " + new Win32Exception().Message);
            try
            {
                IntPtr service = Win32.OpenService(scm, serviceName, Win32.SERVICE_ACCESS.SERVICE_STOP | Win32.SERVICE_ACCESS.DELETE | Win32.SERVICE_ACCESS.SERVICE_QUERY_STATUS);
                if (service == IntPtr.Zero) return Error("OpenService failed: " + new Win32Exception().Message);

                Win32.SERVICE_STATUS status = new Win32.SERVICE_STATUS();
                Win32.ControlService(service, Win32.SERVICE_CONTROL.STOP, ref status);
                if (!Win32.DeleteService(service)) return Error("DeleteService failed: " + new Win32Exception().Message);

                Win32.CloseServiceHandle(service);
                Console.WriteLine($"[OK] Service '{serviceName}' uninstalled.");
                return 0;
            }
            finally { Win32.CloseServiceHandle(scm); }
        }

        public static bool IsInstalled(string serviceName)
        {
            IntPtr scm = Win32.OpenSCManager(null, null, Win32.SCM_ACCESS.SC_MANAGER_CONNECT);
            if (scm == IntPtr.Zero)
            {
                return false;
            }

            try
            {
                IntPtr service = Win32.OpenService(scm, serviceName, Win32.SERVICE_ACCESS.SERVICE_QUERY_CONFIG);
                if (service == IntPtr.Zero)
                {
                    return false;
                }

                Win32.CloseServiceHandle(service);

                return true;
            }
            finally { Win32.CloseServiceHandle(scm); }
        }

        private static int Error(string msg) { Console.Error.WriteLine("[ERR] " + msg); return 2; }
    }
}
