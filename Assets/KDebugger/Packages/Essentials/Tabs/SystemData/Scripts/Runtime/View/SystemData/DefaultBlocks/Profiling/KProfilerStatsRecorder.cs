using UnityEngine;

#if UNITY_2020_2_OR_NEWER
using System.Collections.Generic;
using Unity.Profiling;
#endif

namespace KDebugger.Packages.Essentials.Tabs.SystemData.View.SystemData.DefaultBlocks.Profiling
{
#if UNITY_2020_2_OR_NEWER
    public sealed class KProfilerStatsRecorder : MonoBehaviour
    {
        private static Dictionary<string, KProfilerStat> _stats = new Dictionary<string, KProfilerStat>();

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
            foreach (var statKvp in _stats)
            {
                statKvp.Value.Dispose();
            }
        }

        private void OnEnable()
        {
            foreach (var statKvp in _stats)
            {
                statKvp.Value.Start();
            }
        }

        private void OnDisable()
        {
            foreach (var statKvp in _stats)
            {
                statKvp.Value.Stop();
            }
        }
        
        public static string GetStat(string stat)
        {
            return _stats.ContainsKey(stat) ? _stats[stat].GetCachedValue() : "null";
        }

        private static void AddStat(ProfilerCategory category, string name, int capacity = 1,
            ProfilerRecorderOptions options = ProfilerRecorderOptions.Default)
        {
            if (_stats.ContainsKey(name)) return;
            
            var stat = new KProfilerStat(category, name, capacity, options);
            
            _stats.Add(stat.Name, stat);
        }

        private static void RemoveStat(KProfilerStat stat)
        {
            if (!_stats.ContainsKey(stat.Name)) return;
            
            _stats.Remove(stat.Name);
        }
    }
#endif

#if UNITY_2020_2_OR_NEWER
    internal static class KProfileStatsRecorderExtension
    {
        public static long GetRawValue(this ProfilerRecorder recorder)
        {
            return recorder.Valid ? recorder.LastValue : 0;
        }
        
        public static string GetFormattedValue(this ProfilerRecorder recorder)
        {
            return recorder.Valid ? recorder.LastValue.ToString("N0", KDebugConst.NumberFormat) : "Not valid";
        }
        
        public static string GetFormattedValueWithCaching(this ProfilerRecorder recorder, ref long cachedValue)
        {
            var value = recorder.GetRawValue();
            cachedValue = value == 0 || value == cachedValue * 2 ? cachedValue : value;
            
            return recorder.Valid ? cachedValue.ToString("N0", KDebugConst.NumberFormat) : "Not valid";
        }
    }
#endif
}