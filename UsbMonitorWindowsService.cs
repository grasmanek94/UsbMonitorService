using System.Diagnostics;
using System.ServiceProcess;

namespace UsbMonitor
{
    public sealed class UsbMonitorWindowsService : ServiceBase
    {
        private UsbEventMonitor? Runner;

        public UsbMonitorWindowsService()
        {
            ServiceName = Program.ServiceName;
            CanStop = true;
            AutoLog = true;
        }

        protected override void OnStart(string[] args)
        {
            Runner = new UsbEventMonitor();
            Runner.Start();
            EventLog.WriteEntry($"{ServiceName} started.");
        }

        protected override void OnStop()
        {
            Runner?.Dispose();
            Runner = null;
            EventLog.WriteEntry($"{ServiceName} stopped.");
        }
    }

}
