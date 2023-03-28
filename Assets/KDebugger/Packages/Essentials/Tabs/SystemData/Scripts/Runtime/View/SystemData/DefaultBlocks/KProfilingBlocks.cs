using System.Collections.Generic;
using UnityEngine.Profiling;

#if UNITY_2020_2_OR_NEWER
using KDebugger.Packages.Essentials.Tabs.SystemData.View.SystemData.DefaultBlocks.Profiling;
using UnityEngine;
#endif

namespace KDebugger.Packages.Essentials.Tabs.SystemData.View.SystemData.DefaultBlocks
{
    public sealed class KProfilingBlocks
    {
        private int _sortOrder;

        public KProfilingBlocks(KTabSystemControl tab)
        {
            _sortOrder = tab.Settings.DefaultSortOrder + 300;

#if UNITY_2020_2_OR_NEWER
            var recorder = new GameObject("Profiler Stats Recorder", typeof(KProfilerStatsRecorder));
            recorder.transform.SetParent(KDebug.Container);
#endif
            
            tab.AddLabel("Profiling", _sortOrder++);
            
            _sortOrder += 10;

            Setup_RamUsage(tab);
#if UNITY_2020_2_OR_NEWER
            Setup_CpuUsage(tab);
            Setup_ObjectStatistics(tab);
#endif
            Setup_Audio(tab);
#if UNITY_2020_2_OR_NEWER
            Setup_Rendering(tab);
#endif
        }

        private void Setup_RamUsage(KTabSystemControl tab)
        {
            if (!Profiler.supported) return;
            
            var entries = new List<KInfoEntry>
            {
                KInfoEntry.Field("Reserved",
                    () => $"{(Profiler.GetTotalReservedMemoryLong() / 1048576D).ToString("0.00")} MB"),
                KInfoEntry.Field("Allocated",
                    () => $"{(Profiler.GetTotalAllocatedMemoryLong() / 1048576D).ToString("0.00")} MB"),
            };

            var mono = Profiler.GetMonoUsedSizeLong();
            if (mono > 0)
            {
                entries.Add(KInfoEntry.Field("Mono", () => $"{(mono / 1048576D).ToString("0.00")} MB"));
            }

            tab.AddInfoBlock("RAM USAGE", entries, _sortOrder++, 0.5f);
        }
        
#if UNITY_2020_2_OR_NEWER
        private void Setup_CpuUsage(KTabSystemControl tab)
        {
            var entries = new List<KInfoEntry>
            {
                KInfoEntry.Field("CPU", "null")
            };
            
            if (entries.Count > 0)
            {
                tab.AddInfoBlock("CPU USAGE", entries, _sortOrder++, 1f);
            }
        }
#endif

#if UNITY_2020_2_OR_NEWER
        private void Setup_ObjectStatistics(KTabSystemControl tab)
        {
            var entries = new List<KInfoEntry>
            {
                KInfoEntry.Field("Objects", () => KProfilerStatsRecorder.GetStat("Object Count")),
                KInfoEntry.Field("Game Objects", () => KProfilerStatsRecorder.GetStat("Game Object Count")),
                KInfoEntry.Field("Scene Objects", () => KProfilerStatsRecorder.GetStat("Scene Object Count")),
            };
            
            if (entries.Count > 0)
            {
                tab.AddInfoBlock("Object Statistics", entries, _sortOrder++, 1f);
            }
        }
#endif

        private void Setup_Audio(KTabSystemControl tab)
        {
            tab.AddInfoBlock("Audio", new[]
            {
                KInfoEntry.Field("Volume", () => $"0 dB"),
            }, _sortOrder++, 0);
        }

#if UNITY_2020_2_OR_NEWER
        private void Setup_Rendering(KTabSystemControl tab)
        {
            tab.AddInfoBlock("Rendering Statistics", new[]
            {
                KInfoEntry.Field("Draw Calls", () => KProfilerStatsRecorder.GetStat("Draw Calls Count")),
                KInfoEntry.Field("Triangles", () => KProfilerStatsRecorder.GetStat("Triangles Count")),
                KInfoEntry.Field("Vertices", () => KProfilerStatsRecorder.GetStat("Vertices Count")),
                KInfoEntry.Field("SetPass Calls", () => KProfilerStatsRecorder.GetStat("SetPass Calls Count")),
            }, _sortOrder++, 0.2f);
        }
#endif
    }
}