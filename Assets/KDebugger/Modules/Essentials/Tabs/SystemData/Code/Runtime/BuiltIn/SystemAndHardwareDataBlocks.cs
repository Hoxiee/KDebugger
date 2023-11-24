using System.Collections.Generic;
using System.Globalization;
using System.IO;
using KDebugger.Plugins.ShizoGames.ShizoUtility;
using UnityEngine;

namespace KDebugger.Tabs.SystemData.BuiltIn
{
    internal static class SystemAndHardwareDataBlocks
    {
        private static SystemTab.TabAPI _tab;
        private static int _sortIndex;
        
        public static void Install(SystemTab.TabAPI tabAPI, int sortIndexModifier)
        {
            _tab = tabAPI;
            _sortIndex = _tab.TabSettings.DefaultSortIndex + sortIndexModifier;
            
            _tab.AddLabel("System & Hardware", _sortIndex++);
            
            _sortIndex += 10;

            Setup_System();
            Setup_Memory();
            Setup_Cpu();
            Setup_Gpu();
            Setup_Display();
            Setup_Battery();
            Setup_Storage();
            Setup_iOS();
            Setup_Unity();
        }

        private static void Setup_System()
        {
            _tab.AddTextBlock("System", new[]
            {
                TextDataEntry.Field("Operating System", SystemInfo.operatingSystem),
                TextDataEntry.Field("Device Name", SystemInfo.deviceName),
                TextDataEntry.Field("Device Type", SystemInfo.deviceType),
                TextDataEntry.Field("Device Model", SystemInfo.deviceModel),
            }, sortIndex: _sortIndex++);
        }

        private static void Setup_Memory()
        {
            _tab.AddTextBlock("Memory", new[]
            {
                TextDataEntry.Field("System Memory", SizeFormatter.FromMegabytes(SystemInfo.systemMemorySize)), 
            }, sortIndex: _sortIndex++);
        }
        
        private static void Setup_Cpu()
        {
            _tab.AddTextBlock("CPU", new[]
            {
                TextDataEntry.Field("CPU Type", SystemInfo.processorType),
                TextDataEntry.Field("CPU Count", SystemInfo.processorCount.ToString()),
                TextDataEntry.Field("CPU Frequency", () => $"{SystemInfo.processorFrequency.ToString()}MHz"),
            }, sortIndex: _sortIndex++);
        }
        
        private static void Setup_Gpu()
        {
            _tab.AddTextBlock("GPU", new[]
            {
                TextDataEntry.Field("Device Name", SystemInfo.graphicsDeviceName),
                TextDataEntry.Field("Device Vendor", SystemInfo.graphicsDeviceVendor),
                TextDataEntry.Field("Device Version", SystemInfo.graphicsDeviceVersion),
                TextDataEntry.Field("Graphics Memory", () => SizeFormatter.FromMegabytes(SystemInfo.graphicsMemorySize)),
            }, sortIndex: _sortIndex++);
        }
        
        private static void Setup_Display()
        {
            _tab.AddTextBlock("Display", new[]
            {
                TextDataEntry.Field("Resolution", () => 
#if UNITY_2021_2_OR_NEWER
                    $"{Screen.width.ToString()} x {Screen.height.ToString()} @ " +
                    $"{Screen.currentResolution.refreshRateRatio.value.ToString(CultureInfo.CurrentCulture)}Hz"),
#else
                    $"{Screen.width.ToString()} x {Screen.height.ToString()} @ {Screen.currentResolution.refreshRate.ToString()}Hz"),
#endif
                TextDataEntry.Field("VSync Count", () => QualitySettings.vSyncCount.ToString()),
                TextDataEntry.Field("DPI", () => Screen.dpi.ToString(CultureInfo.CurrentCulture)),
                TextDataEntry.Field("Fullscreen Mode", () => Screen.fullScreenMode),
                TextDataEntry.Field("Fullscreen", () => Screen.fullScreen),
                TextDataEntry.Field("Orientation", () => Screen.orientation),
            }, sortIndex: _sortIndex++, refreshTime: 5f);
        }

        private static void Setup_Battery()
        {
            _tab.AddTextBlock("Battery", new[]
            {
                TextDataEntry.Field("Status", () => SystemInfo.batteryStatus),
                TextDataEntry.Field("Charge", () => $"{((byte) (SystemInfo.batteryLevel * 100)).ToString()}%"),
            }, sortIndex: _sortIndex++, refreshTime: 10f);
        }

        private static void Setup_Storage()
        {
#if UNITY_STANDALONE
            var entries = new List<TextDataEntry>();

            foreach (var drive in DriveInfo.GetDrives())
            {
                entries.Add(TextDataEntry.Label($"Drive {drive.VolumeLabel}"));

                if (!drive.IsReady) continue;

                entries.Add(TextDataEntry.Field("  Drive Type", () => drive.DriveType));
                entries.Add(TextDataEntry.Field("  Total", () => SizeFormatter.FromBytes(drive.TotalSize)));
                entries.Add(TextDataEntry.Field("  Free", () => SizeFormatter.FromBytes(drive.TotalFreeSpace)));
            }

            _tab.AddTextBlock("Storage", entries, sortIndex: _sortIndex++, refreshTime: 600);
#endif
        }

        private static void Setup_iOS()
        {
#if UNITY_IOS
            _tab.AddTextBlock("iOS", new[]
            {
                TextDataEntry.Field("Generation", UnityEngine.iOS.Device.generation),
                TextDataEntry.Field("Ad Tracking", UnityEngine.iOS.Device.advertisingTrackingEnabled),
            }, sortIndex: _sortIndex++);
#endif
        }

        private static void Setup_Unity()
        {
#if ENABLE_IL2CPP
            const bool il2CPP = true;
#else
            const bool il2CPP = false;
#endif
            
            _tab.AddTextBlock("Unity", new[]
            {
                TextDataEntry.Field("Install Mode", Application.installMode),
                TextDataEntry.Field("Platform", Application.platform),
                TextDataEntry.Field("System Language", Application.systemLanguage),
                TextDataEntry.Field("Debug Build", Debug.isDebugBuild),
                TextDataEntry.Field("Unity Pro", Application.HasProLicense()),
                TextDataEntry.Field("IL2CPP", il2CPP),
                TextDataEntry.Field("Sandbox", Application.sandboxType),
                TextDataEntry.Field("Unity Version", Application.unityVersion),
                TextDataEntry.Field("Application Version", Application.version),
                TextDataEntry.Field("KDebugger Version", VersionInfo.VERSION),
            }, sortIndex: _sortIndex++);
        }
    }
}