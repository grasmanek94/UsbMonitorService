using System.Diagnostics;

namespace UsbMonitor
{
    internal class Logger
    {
        static public void Log(EventLogEntryType event_type, int event_id, string msg)
        {
            int base_event_id = Program.BaseEventIdInfo;
            if (event_type == EventLogEntryType.Error)
            {
                base_event_id = Program.BaseEventIdError;
                Console.Error.WriteLine($"[{event_type.ToString()}:{event_id}] {msg}");
            }
            else
            {
                if (event_type == EventLogEntryType.Warning)
                {
                    base_event_id = Program.BaseEventIdWarning;
                }
                Console.WriteLine($"[{event_type.ToString()}:{event_id}] {msg}");
            }

            if (!Environment.UserInteractive)
            {
                try
                {
                    if (!EventLog.SourceExists(Program.ServiceName))
                    {
                        EventLog.CreateEventSource(Program.ServiceName, "Application");
                    }

                    EventLog.WriteEntry(Program.ServiceName, msg, event_type, base_event_id + event_id);
                }
                catch { /* ignore */ }
            }
        }

        static public void LogInfo(int event_id, string msg)
        {
            Log(EventLogEntryType.Information, event_id, msg);
        }

        static public void LogWarning(int event_id, string msg)
        {
            Log(EventLogEntryType.Warning, event_id, msg);
        }

        static public void LogError(int event_id, string msg)
        {
            Log(EventLogEntryType.Error, event_id, msg);
        }
    }
}
