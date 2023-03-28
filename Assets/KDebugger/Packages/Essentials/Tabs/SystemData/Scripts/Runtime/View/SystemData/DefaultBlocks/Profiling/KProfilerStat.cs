using System;

#if UNITY_2020_2_OR_NEWER
using Unity.Profiling;
#endif

namespace KDebugger.Packages.Essentials.Tabs.SystemData.View.SystemData.DefaultBlocks.Profiling
{
    public sealed class KProfilerStat : IDisposable
    {
#if UNITY_2020_2_OR_NEWER
        public string Name { get; private set; }
        public ProfilerRecorder Recorder { get; private set; }

        private long _cachedValue = -1;

        public KProfilerStat(ProfilerCategory category, string name, int capacity = 1,
            ProfilerRecorderOptions options = ProfilerRecorderOptions.Default)
        {
            Name = name;
            
            Recorder = new ProfilerRecorder(category, name, capacity, options);
        }

        public void Dispose()
        {
            Recorder.Dispose();
        }

        public void Start()
        {
            Recorder.Start();
        }

        public void Stop()
        {
            Recorder.Stop();
        }

        public long GetRawValue() => Recorder.GetRawValue();
        public string GetValue() => Recorder.GetFormattedValue();
        public string GetCachedValue() => Recorder.GetFormattedValueWithCaching(ref _cachedValue);
#else
        public void Dispose()
        {
        }
#endif
    }
}
