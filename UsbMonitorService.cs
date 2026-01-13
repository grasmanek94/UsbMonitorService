using System.ComponentModel;
using Vanara.PInvoke;
using static Vanara.PInvoke.CfgMgr32;

namespace UsbMonitor
{
    public sealed class UsbEventMonitor : IDisposable
    {
        private SafeHCMNOTIFICATION? NotificationHandle = null;
        private CM_NOTIFY_CALLBACK? Callback;
        private bool Started;
        private string? ConfigFilePath = null;
        private Dictionary<string, int>? EventIdDeviceOffsets;

        private const int EvendIdOffset_ConfigFile_NotFound = Program.EvendIdOffset_ConfigFile + 0;
        private const int EvendIdOffset_ConfigFile_ParsingError = Program.EvendIdOffset_ConfigFile + 1;
        private const int EvendIdOffset_ConfigFile_Success = Program.EvendIdOffset_ConfigFile + 2;

        private const int EventIdCount_CM_Notification_Action = 10;

        public void Start()
        {
            if (Started)
            {
                return;
            }

            Callback = OnNotify;

            var cr = CM_Register_Notification(CM_NOTIFY_FILTER.AllDevices, default, Callback, out NotificationHandle);
            if (cr != CONFIGRET.CR_SUCCESS)
            {
                throw new Win32Exception($"CM_Register_Notification failed: {cr}");
            }

            ConfigFilePath = Path.Combine(AppContext.BaseDirectory, Program.ConfigFile);
            ParseConfigFile();

            Started = true;
        }

        private Win32Error Handle(string instance_id, CM_NOTIFY_ACTION action)
        {
            Logger.LogInfo(Program.EvendIdOffset_CM_Notification_Action + (int)action, $"{instance_id}");

            if(EventIdDeviceOffsets != null && EventIdDeviceOffsets.TryGetValue(instance_id, out var offset))
            {
                Logger.Log(System.Diagnostics.EventLogEntryType.Information, Program.CustomEventIdStart + (EventIdCount_CM_Notification_Action * offset) + (int)action, $"{instance_id}");
            }

            return Win32Error.ERROR_SUCCESS;
        }

        private Win32Error OnNotify(HCMNOTIFICATION hNotify, IntPtr context, CM_NOTIFY_ACTION action, IntPtr pEventData, uint cbEventDataSize)
        {
            try
            {
                unsafe
                {

                    if (action == CM_NOTIFY_ACTION.CM_NOTIFY_ACTION_DEVICEINSTANCESTARTED ||
                        action == CM_NOTIFY_ACTION.CM_NOTIFY_ACTION_DEVICEINSTANCEREMOVED)
                    {
                        CM_NOTIFY_EVENT_DATA* eventData = (CM_NOTIFY_EVENT_DATA*)pEventData;
                        if (eventData->FilterType == CM_NOTIFY_FILTER_TYPE.CM_NOTIFY_FILTER_TYPE_DEVICEINSTANCE)
                        {
                            return Handle(new string(eventData->u.DeviceInstance.InstanceId), action);
                        }

                        /*switch (eventData->FilterType)
                        {
                            case CM_NOTIFY_FILTER_TYPE.CM_NOTIFY_FILTER_TYPE_DEVICEHANDLE:
                                if (action == CM_NOTIFY_ACTION.CM_NOTIFY_ACTION_DEVICECUSTOMEVENT)
                                    Debug.WriteLine($"Custom event {eventData->u.DeviceHandle.EventGuid}.");

                                var instanceId2 = new string(eventData->u.DeviceInstance.InstanceId);
                                Debug.WriteLine($"[CM_NOTIFY_FILTER_TYPE_DEVICEHANDLE] Notification for {instanceId2}: {action}");

                                break;

                            case CM_NOTIFY_FILTER_TYPE.CM_NOTIFY_FILTER_TYPE_DEVICEINSTANCE:
                                var instanceId = new string(eventData->u.DeviceInstance.InstanceId);
                                Debug.WriteLine($"[CM_NOTIFY_FILTER_TYPE_DEVICEINSTANCE] Notification for {instanceId}: {action}");
                                break;

                            case CM_NOTIFY_FILTER_TYPE.CM_NOTIFY_FILTER_TYPE_DEVICEINTERFACE:
                                var symbolicLink = new string(eventData->u.DeviceInterface.SymbolicLink);
                                Debug.WriteLine($"[CM_NOTIFY_FILTER_TYPE_DEVICEINTERFACE] Notification for {eventData->u.DeviceInterface.ClassGuid} linked {symbolicLink}: {action}");
                                break;
                        }*/
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(Program.EvendIdOffset_CM_Notification_Action + (int)action, "[ERROR] " + ex);
            }

            return Win32Error.ERROR_SUCCESS;
        }

        public void ParseConfigFile()
        {
            if (File.Exists(ConfigFilePath))
            {
                try
                {
                    EventIdDeviceOffsets = ConfigFileLoader.LoadNumberStringPairs(ConfigFilePath);
                }
                catch (Exception ex)
                {
                    Logger.LogError(EvendIdOffset_ConfigFile_ParsingError, ex.Message);
                }

                if (EventIdDeviceOffsets != null)
                {
                    Logger.LogInfo(EvendIdOffset_ConfigFile_Success, $"Loaded config file '{ConfigFilePath}' with {EventIdDeviceOffsets.Count} valid entries.");
                }
            }
            else
            {
                Logger.LogWarning(EvendIdOffset_ConfigFile_NotFound, $"Config file '{ConfigFilePath}' not found.");
            }

        }

        public void Dispose()
        {
            if (NotificationHandle != null)
            {
                // Do NOT call from inside the callback; unregister on stop/dispose. 
                var cr = CM_Unregister_Notification(NotificationHandle);
                if (cr != CONFIGRET.CR_SUCCESS)
                {
                    Logger.LogWarning(Program.EvendIdOffset_CM_Unregister_Notification + (int)cr, $"CM_Unregister_Notification failed with code {cr}");
                }
                NotificationHandle = null;
            }
        }
    }
}