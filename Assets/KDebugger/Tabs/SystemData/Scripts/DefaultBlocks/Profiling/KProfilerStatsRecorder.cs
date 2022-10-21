using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;

namespace KDebugger.Tabs.SystemData.DefaultBlocks.Profiling
{
    public sealed class KProfilerStatsRecorder : MonoBehaviour
    {
#if UNITY_2020_2_OR_NEWER
        private static Dictionary<string, KProfilerStat> Stats = new Dictionary<string, KProfilerStat>();

        private void Awake()
        {
            AddStat(ProfilerCategory.Render, "Object Count");
            AddStat(ProfilerCategory.Render, "Game Object Count");
            AddStat(ProfilerCategory.Render, "Scene Object Count");
            
            AddStat(ProfilerCategory.Render, "Draw Calls Count");
            AddStat(ProfilerCategory.Render, "Vertices Count");
            AddStat(ProfilerCategory.Render, "Triangles Count");
            AddStat(ProfilerCategory.Render, "SetPass Calls Count");
        }
        
        private void OnDestroy()
        {
            foreach (var (_, value) in Stats)
            {
                value.Dispose();
            }
        }

        private void OnEnable()
        {
            foreach (var (_, value) in Stats)
            {
                value.Start();
            }
        }

        private void OnDisable()
        {
            foreach (var (_, value) in Stats)
            {
                value.Stop();
            }
        }
        
        public static string GetStat(string stat)
        {
            return Stats.ContainsKey(stat) ? Stats[stat].GetCachedValue() : "null";
        }

        private static void AddStat(ProfilerCategory category, string name, int capacity = 1,
            ProfilerRecorderOptions options = ProfilerRecorderOptions.Default)
        {
            if (Stats.ContainsKey(name)) return;
            
            var stat = new KProfilerStat(category, name, capacity, options);
            
            Stats.Add(stat.Name, stat);
        }

        private static void RemoveStat(KProfilerStat stat)
        {
            if (!Stats.ContainsKey(stat.Name)) return;
            
            Stats.Remove(stat.Name);
        }
#endif

//         public static string Get_CPU_Cpu()
//         {
// #if UNITY_2020_2_OR_NEWER
//             return _cpu.GetFormattedValue();
// #else
//             return "Not supported";
// #endif
//         }
    }

#if UNITY_2020_2_OR_NEWER
    internal static class KProfileStatsRecorderExtension
    {
        public static long GetRawValue(this ProfilerRecorder recorder)
        {
            return recorder.Valid ? recorder.LastValue : 0;
        }
        
        public static string GetFormattedValue(this ProfilerRecorder recorder)
        {
            return recorder.Valid ? recorder.LastValue.ToString("N0", KDebugConst.UsedNumberFormat) : "Not valid";
        }
        
        public static string GetFormattedValueWithCaching(this ProfilerRecorder recorder, ref long cachedValue)
        {
            var value = recorder.GetRawValue();
            cachedValue = value == 0 || value == cachedValue * 2 ? cachedValue : value;
            
            return recorder.Valid ? cachedValue.ToString("N0", KDebugConst.UsedNumberFormat) : "Not valid";
        }
    }
#endif
}