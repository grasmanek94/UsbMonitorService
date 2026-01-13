using System.Diagnostics;

namespace UsbMonitor
{
    internal class Logger
    {
        static public void Log(EventLogEntryType event_type, int event_id, string msg)
        {
            if (event_type == EventLogEntryType.Error)
            {
                Console.Error.WriteLine($"[{event_type.ToString()}:{event_id}] {msg}");
            }
            else
            {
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

                    EventLog.WriteEntry(Program.ServiceName, msg, event_type, event_id);
                }
                catch { /* ignore */ }
            }
        }

        static public void LogInfo(int event_id, string msg)
        {
            Log(EventLogEntryType.Information, Program.BaseEventIdInfo + event_id, msg);
        }

        static public void LogWarning(int event_id, string msg)
        {
            Log(EventLogEntryType.Warning, Program.BaseEventIdWarning + event_id, msg);
        }

        static public void LogError(int event_id, string msg)
        {
            Log(EventLogEntryType.Error, Program.BaseEventIdError + event_id, msg);
        }
    }
}
