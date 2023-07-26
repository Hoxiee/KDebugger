using System;
using System.Runtime.CompilerServices;

#if UNITY_2020_2_OR_NEWER
using Unity.Profiling;
#endif

namespace KDebugger.Tabs.PlayerPrefs.Profiling
{
    public sealed class ProfilerStat : IDisposable
    {
#if UNITY_2020_2_OR_NEWER
        public string Name { get; private set; }
        public ProfilerRecorder Recorder { get; private set; }

        private long _cachedValue = -1;

        public ProfilerStat(ProfilerCategory category, string name, int capacity = 1,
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

        [MethodImpl(256)]
        public long GetRawValue() => Recorder.GetRawValue();
        
        [MethodImpl(256)]
        public string GetValue() => Recorder.GetFormattedValue();
        
        [MethodImpl(256)]
        public string GetCachedValue() => Recorder.GetFormattedValueWithCaching(ref _cachedValue);
#else
        public void Dispose()
        {
        }
#endif
    }
}
