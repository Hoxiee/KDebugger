using System.Globalization;
using KDebugger.Workflow;

#if UNITY_2020_2_OR_NEWER
using System.Collections.Generic;
using Unity.Profiling;
#endif

namespace KDebugger.Tabs.PlayerPrefs.Profiling
{
#if UNITY_2020_2_OR_NEWER
    public sealed class ProfilerStatsRecorder : DebugBehaviour
    {
        private static readonly Dictionary<string, ProfilerStat> _stats = new Dictionary<string, ProfilerStat>();

        protected override void Awaked()
        {
            AddStat(ProfilerCategory.Render, "Object Count");
            AddStat(ProfilerCategory.Render, "Game Object Count");
            AddStat(ProfilerCategory.Render, "Scene Object Count");
            
            AddStat(ProfilerCategory.Render, "Draw Calls Count");
            AddStat(ProfilerCategory.Render, "Vertices Count");
            AddStat(ProfilerCategory.Render, "Triangles Count");
            AddStat(ProfilerCategory.Render, "SetPass Calls Count");
        }

        protected override void Destroyed()
        {
            foreach (var statKvp in _stats)
            {
                statKvp.Value.Dispose();
            }
        }

        protected override void Enabled()
        {
            foreach (var statKvp in _stats)
            {
                statKvp.Value.Start();
            }
        }

        protected override void Disabled()
        {
            foreach (var statKvp in _stats)
            {
                statKvp.Value.Stop();
            }
        }
        
        public static string GetStat(string stat)
        {
            return _stats.TryGetValue(stat, out var concrete) ? concrete.GetCachedValue() : "null";
        }

        private static void AddStat(ProfilerCategory category, string name, int capacity = 1,
            ProfilerRecorderOptions options = ProfilerRecorderOptions.Default)
        {
            if (_stats.ContainsKey(name)) return;
            
            var stat = new ProfilerStat(category, name, capacity, options);
            
            _stats.Add(stat.Name, stat);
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
            return recorder.Valid ? recorder.LastValue.ToString("N0", NumberFormatInfo.CurrentInfo) : "Not valid";
        }
        
        public static string GetFormattedValueWithCaching(this ProfilerRecorder recorder, ref long cachedValue)
        {
            var value = recorder.GetRawValue();
            cachedValue = value == 0 || value == cachedValue * 2 ? cachedValue : value;
            
            return recorder.Valid ? cachedValue.ToString("N0", NumberFormatInfo.CurrentInfo) : "Not valid";
        }
    }
#endif
}