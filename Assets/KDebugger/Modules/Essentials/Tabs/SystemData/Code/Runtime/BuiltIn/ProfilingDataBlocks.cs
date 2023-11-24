using System;
using System.Collections.Generic;
using System.Globalization;
using KDebugger.Services.Statistics;
using Unity.Profiling;
using UnityEngine.Profiling;

#if UNITY_STANDALONE_WIN
using System.Diagnostics;
#elif UNITY_STANDALONE_OSX

#endif

namespace KDebugger.Tabs.SystemData.BuiltIn
{
    internal static class ProfilingDataBlocks
    {
        private static SystemTab.TabAPI _tab;
        private static int _sortIndex;

        private static IDebugStatistics _statistics;
        
        public static void Install(SystemTab.TabAPI tabAPI, int sortIndexModifier)
        {
            _tab = tabAPI;
            _sortIndex = _tab.TabSettings.DefaultSortIndex + sortIndexModifier;

            _statistics = KDebug.Services.Resolve<IDebugStatistics>();
            
            _tab.AddLabel("Profiling", _sortIndex++);
            
            _sortIndex += 10;

            Setup_RamUsage();
            Setup_CpuUsage();
            Setup_ObjectStatistics();
            // Setup_Audio();
            Setup_Rendering();
        }
        
        private static void Setup_RamUsage()
        {
            if (!Profiler.supported) return;

            var entries = new List<TextDataEntry>
            {
                TextDataEntry.Field("Reserved", 
                    () => $"{(Profiler.GetTotalReservedMemoryLong() / 1048576D).ToString($"0.00")} MB"),
                
                TextDataEntry.Field("Allocated",
                    () => $"{(Profiler.GetTotalAllocatedMemoryLong() / 1048576D).ToString($"0.00")} MB")
            };

            var mono = Profiler.GetMonoUsedSizeLong();
            if (mono > 0)
            {
                entries.Add(TextDataEntry.Field("Mono",() => $"{(mono / 1048576D).ToString($"0.00")} MB"));
            }
            
            entries.Add(TextDataEntry.Field("GC Total", 
                () => $"{(GC.GetTotalMemory(true) / 1048576D).ToString($"0.00")} MB"));
            
            _tab.AddTextBlock("RAM usage", entries, sortIndex: _sortIndex++, refreshTime: 0.5f);
        }

        private static void Setup_CpuUsage()
        {
            var entries = new List<TextDataEntry>();
            
            var counter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
            
            entries.Add(TextDataEntry.Field("Total", () =>
            {
                var currentProcess = Process.GetCurrentProcess();
                
                var cpuUsage = 
                    (float)currentProcess.TotalProcessorTime.TotalSeconds / currentProcess.TotalProcessorTime.TotalSeconds * 100f;
                
                return $"{cpuUsage.ToString(CultureInfo.CurrentCulture)}%";
            }));
            
            _tab.AddTextBlock("CPU usage", entries, sortIndex: _sortIndex++, refreshTime: 1f);
        }

        private static void Setup_ObjectStatistics()
        {
            if (!Profiler.supported) return;
            
            var entries = new List<TextDataEntry>
            {
                TextDataEntry.Field("Objects", () => 
                    _statistics.GetProfilerStat(ProfilerCategory.Render, "Object Count")),
                
                TextDataEntry.Field("Game Objects", () => 
                    _statistics.GetProfilerStat(ProfilerCategory.Render, "Game Object Count")),
                
                TextDataEntry.Field("Scene Objects", () => 
                    _statistics.GetProfilerStat(ProfilerCategory.Render, "Scene Object Count")),
            };
            
            _tab.AddTextBlock("Object Statistics", entries, sortIndex: _sortIndex++, refreshTime: 1f);
        }

        // private static void Setup_Audio()
        // {
        //     var entries = new List<TextDataEntry>
        //     {
        //         TextDataEntry.Field("Volume", () => $"0 dB"),
        //     };
        //
        //     _tab.AddTextBlock("Audio", entries, sortIndex: _sortIndex++, refreshTime: 0);
        //     
        //     // _tab.AddGraphBlock("Audio");
        // }

        private static void Setup_Rendering()
        {
            if (!Profiler.supported) return;

            var entries = new List<TextDataEntry>
            {
                TextDataEntry.Field("Draw Calls", () => 
                    _statistics.GetProfilerStat(ProfilerCategory.Render, "Draw Calls Count", true)),
                
                TextDataEntry.Field("Triangles", () => 
                    _statistics.GetProfilerStat(ProfilerCategory.Render, "Triangles Count", true)),
                
                TextDataEntry.Field("Vertices", () => 
                    _statistics.GetProfilerStat(ProfilerCategory.Render, "Vertices Count", true)),
                
                TextDataEntry.Field("SetPass Calls", () => 
                    _statistics.GetProfilerStat(ProfilerCategory.Render, "SetPass Calls Count", true)),
            };
            
            _tab.AddTextBlock("Rendering Statistics", entries, sortIndex: _sortIndex++, refreshTime: 0.2f);
        }
    }
}