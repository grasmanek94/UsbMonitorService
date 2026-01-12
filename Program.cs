using System.ServiceProcess;

namespace UsbMonitor
{
    internal static class Program
    {
        public const string ServiceName = "UsbMonitorService";
        public const string DisplayName = "USB Attach Detach Monitoring Service for Event Log";

        public const int BaseEventIdInfo = 1000;
        public const int BaseEventIdWarning = 2000;
        public const int BaseEventIdError = 3000;

        public const int EvendIdOffset_CM_Unregister_Notification = 0;
        public const int EvendIdOffset_CM_Notification_Action = 100;
        public const int EvendIdOffset_ConfigFile = 200;

        public const int CustomEventIdStart = 10000;
        public const string ConfigFile = $"{ServiceName}.conf";

        public const StartType ServiceStartType = StartType.AutoStart;

        static int Main(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("Usage: --install|--uninstall|--service|--console");
                return 1;
            }

            switch (args[0].ToLowerInvariant())
            {
                case "--install":
                    return ServiceHelper.Install(ServiceName, DisplayName, ServiceStartType);
                case "--uninstall":
                    return ServiceHelper.Uninstall(ServiceName);
                case "--service":
                    ServiceBase.Run(new UsbMonitorWindowsService());
                    return 0;
                case "--console":
                    using (var runner = new UsbEventMonitor())
                    {
                        runner.Start();
                        Console.WriteLine("[INFO] Listening for USB arrivals/removals via CM_Register_Notification. Ctrl+C to exit.");
                        var quit = new ManualResetEvent(false);
                        Console.CancelKeyPress += (_, e) => { e.Cancel = true; quit.Set(); };
                        quit.WaitOne();
                    }
                    return 0;

                default:
                    Console.WriteLine($"Unknown argument: {args[0]}");
                    return 1;
            }
        }
    }

}
