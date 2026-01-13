using System.Runtime.InteropServices;

namespace UsbMonitor
{
    internal enum StartType { DemandStart, AutoStart }

    internal static class Win32
    {
        [Flags] public enum SCM_ACCESS : uint { SC_MANAGER_CONNECT = 0x0001, GENERIC_WRITE = 0x40000000, GENERIC_READ = 0x80000000, ALL_ACCESS = 0xF003F }
        [Flags] public enum SERVICE_ACCESS : uint { SERVICE_QUERY_CONFIG = 0x0001, SERVICE_QUERY_STATUS = 0x0004, SERVICE_STOP = 0x0020, DELETE = 0x00010000, SERVICE_ALL_ACCESS = 0xF01FF }
        public enum SERVICE_TYPE : uint { SERVICE_WIN32_OWN_PROCESS = 0x00000010 }
        public enum SERVICE_START : uint { SERVICE_AUTO_START = 0x00000002, SERVICE_DEMAND_START = 0x00000003 }
        public enum SERVICE_ERROR : uint { SERVICE_ERROR_NORMAL = 0x00000001 }
        public enum SERVICE_CONTROL : uint { STOP = 0x00000001 }

        [StructLayout(LayoutKind.Sequential)]
        public struct SERVICE_STATUS { public uint dwServiceType, dwCurrentState, dwControlsAccepted, dwWin32ExitCode, dwServiceSpecificExitCode, dwCheckPoint, dwWaitHint; }

        [DllImport("advapi32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        public static extern IntPtr OpenSCManager(string? machineName, string? databaseName, SCM_ACCESS dwDesiredAccess);

        [DllImport("advapi32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        public static extern IntPtr CreateService(IntPtr hSCManager, string lpServiceName, string lpDisplayName,
            SERVICE_ACCESS dwDesiredAccess, SERVICE_TYPE dwServiceType, SERVICE_START dwStartType, SERVICE_ERROR dwErrorControl,
            string lpBinaryPathName, string? lpLoadOrderGroup, IntPtr lpdwTagId, string? lpDependencies, string? lpServiceStartName, string? lpPassword);

        [DllImport("advapi32.dll", SetLastError = true)]
        public static extern bool DeleteService(IntPtr hService);

        [DllImport("advapi32.dll", SetLastError = true)]
        public static extern bool CloseServiceHandle(IntPtr hSCObject);

        [DllImport("advapi32.dll", SetLastError = true)]
        public static extern bool ControlService(IntPtr hService, SERVICE_CONTROL dwControl, ref SERVICE_STATUS lpServiceStatus);

        [DllImport("advapi32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        public static extern IntPtr OpenService(IntPtr hSCManager, string lpServiceName, SERVICE_ACCESS dwDesiredAccess);
    }
}
