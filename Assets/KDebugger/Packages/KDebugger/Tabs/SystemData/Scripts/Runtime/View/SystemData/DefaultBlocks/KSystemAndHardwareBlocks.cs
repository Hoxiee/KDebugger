using KDebugger.Utility;
using UnityEngine;

#if UNITY_STANDALONE
using System.Collections.Generic;
using System.IO;
#endif

namespace KDebugger.Packages.KDebugger.Tabs.SystemData.View.SystemData.DefaultBlocks
{
    public sealed class KSystemAndHardwareBlocks
    {
        private int _sortOrder;

        public KSystemAndHardwareBlocks(KTabSystemControl tab)
        {
            _sortOrder = tab.Settings.DefaultSortOrder + 400;
            
            tab.AddLabel("System & Hardware", _sortOrder++);
            
            _sortOrder += 10;
            
            Setup_System(tab);
            Setup_Memory(tab);
            Setup_Cpu(tab);
            Setup_Gpu(tab);
            Setup_Display(tab);
            Setup_Battery(tab);
            Setup_Storage(tab);
            Setup_iOS(tab);
            Setup_Unity(tab);
        }

        private void Setup_System(KTabSystemControl tab)
        {
            tab.AddInfoBlock("System", new[]
            {
                KInfoEntry.Field("Operating System", SystemInfo.operatingSystem),
                KInfoEntry.Field("Device Name", SystemInfo.deviceName),
                KInfoEntry.Field("Device Type", SystemInfo.deviceType),
                KInfoEntry.Field("Device Model", SystemInfo.deviceModel),
            }, _sortOrder++);
        }

        private void Setup_Memory(KTabSystemControl tab)
        {
            tab.AddInfoBlock("Memory", new[]
            {
                KInfoEntry.Field("System Memory", KSizeFormatter.FromMegabytes(SystemInfo.systemMemorySize)),
            }, _sortOrder++);
        }

        private void Setup_Cpu(KTabSystemControl tab)
        {
            tab.AddInfoBlock("CPU", new[]
            {
                KInfoEntry.Field("CPU Type", SystemInfo.processorType),
                KInfoEntry.Field("CPU Count", SystemInfo.processorCount),
                KInfoEntry.Field("CPU Frequency", () => $"{SystemInfo.processorFrequency}MHz"),
            }, _sortOrder++);
        }

        private void Setup_Gpu(KTabSystemControl tab)
        {
            tab.AddInfoBlock("GPU", new[]
            {
                KInfoEntry.Field("Device Name", SystemInfo.graphicsDeviceName),
                KInfoEntry.Field("Device Vendor", SystemInfo.graphicsDeviceVendor),
                KInfoEntry.Field("Device Version", SystemInfo.graphicsDeviceVersion),
                KInfoEntry.Field("Graphics Memory", () => KSizeFormatter.FromMegabytes(SystemInfo.graphicsMemorySize)),
            }, _sortOrder++);
        }

        private void Setup_Display(KTabSystemControl tab)
        {
            tab.AddInfoBlock("Display", new[]
            {
                KInfoEntry.Field("Resolution", () => $"{Screen.width}x{Screen.height}@{Screen.currentResolution.refreshRate}"),
                KInfoEntry.Field("DPI", () => Screen.dpi),
                KInfoEntry.Field("Fullscreen Mode", () => Screen.fullScreenMode),
                KInfoEntry.Field("Fullscreen", () => Screen.fullScreen),
                KInfoEntry.Field("Orientation", () => Screen.orientation),
            }, _sortOrder++, 5f);
        }

        private void Setup_Battery(KTabSystemControl tab)
        {
            tab.AddInfoBlock("Battery", new[]
            {
                KInfoEntry.Field("Status", () => SystemInfo.batteryStatus),
                KInfoEntry.Field("Charge", () => $"{((byte) (SystemInfo.batteryLevel * 100)).ToString()}%"),
            }, _sortOrder++, 10f);
        }

        private void Setup_Storage(KTabSystemControl tab)
        {
#if UNITY_STANDALONE
            var entries = new List<KInfoEntry>();

            foreach (var drive in DriveInfo.GetDrives())
            {
                entries.Add(KInfoEntry.Label($"Drive {drive.VolumeLabel}"));

                if (!drive.IsReady) continue;

                entries.Add(KInfoEntry.Field("  Drive Type", () => drive.DriveType));
                entries.Add(KInfoEntry.Field("  Total", () => KSizeFormatter.FromBytes(drive.TotalSize)));
                entries.Add(KInfoEntry.Field("  Free", () => KSizeFormatter.FromBytes(drive.TotalFreeSpace)));
            }

            tab.AddInfoBlock("Storage", entries, _sortOrder++);
#endif
        }

        private void Setup_iOS(KTabSystemControl tab)
        {
#if UNITY_IOS
            tab.AddInfoBlock("iOS", new[]
            {
                KInfoEntry.Field("Generation", UnityEngine.iOS.Device.generation),
                KInfoEntry.Field("Ad Tracking", UnityEngine.iOS.Device.advertisingTrackingEnabled),
            }, _sortOrder++);
#endif
        }

        private void Setup_Unity(KTabSystemControl tab)
        {
#if ENABLE_IL2CPP
            const bool il2CPP = true;
#else
            const bool il2CPP = false;
#endif
            
            tab.AddInfoBlock("Unity", new[]
            {
                KInfoEntry.Field("Install Mode", Application.installMode),
                KInfoEntry.Field("Platform", Application.platform),
                KInfoEntry.Field("System Language", Application.systemLanguage),
                KInfoEntry.Field("Debug Build", Debug.isDebugBuild),
                KInfoEntry.Field("Unity Pro", Application.HasProLicense()),
                KInfoEntry.Field("IL2CPP", il2CPP),
                KInfoEntry.Field("Sandbox", Application.sandboxType),
                KInfoEntry.Field("Unity Version", Application.unityVersion),
                KInfoEntry.Field("Application Version", Application.version),
                KInfoEntry.Field("KDebugger Version", VersionInfo.Version),
            }, _sortOrder++);
        }
    }
}
