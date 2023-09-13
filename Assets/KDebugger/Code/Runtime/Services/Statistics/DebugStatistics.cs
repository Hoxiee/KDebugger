using System;
using System.Collections.Generic;
using System.Globalization;
using KDebugger.Core.ServiceLocator;
using KDebugger.Services.Statistics.Stats.Base;
using KDebugger.Services.Statistics.UnityProfiler;
using KDebugger.Workflow;
using Unity.Profiling;
using UnityEngine;

namespace KDebugger.Services.Statistics
{
    [DefaultExecutionOrder(-30999)]
    public sealed class DebugStatistics : DebugBehaviour, IDebugStatistics
    {
        private readonly Dictionary<string, ProfilerStat> _profilerStats = new Dictionary<string, ProfilerStat>();
        
        private DebugStat[] _debugStats;
        
        protected override void Awaked()
        {
            var debugStats = new List<DebugStat>();

            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                foreach (var type in assembly.GetTypes())
                {
                    if (type.IsAbstract || !typeof(DebugStat).IsAssignableFrom(type)) continue;

                    var instance = (DebugStat)Activator.CreateInstance(type);

                    instance.EnsureServicesWithAttributes();

                    debugStats.Add(instance);
                }
            }

            _debugStats = debugStats.ToArray();
        }
        
        protected override void Enabled()
        {
            foreach (var pair in _profilerStats)
            {
                pair.Value.Start();
            }
        }
        
        protected override void Disabled()
        {
            foreach (var pair in _profilerStats)
            {
                pair.Value.Stop();
            }
        }
        
        protected override void Destroyed()
        {
            foreach (var pair in _profilerStats)
            {
                pair.Value.Dispose();
            }
        }
        
        internal override void OnTick()
        {
            foreach (var stat in _debugStats)
            {
                stat.Update();
            }
        }
        
        public T GetStat<T>() where T : DebugStat
        {
            for (var i = 0; i < _debugStats.Length - 1; i++)
            {
                if (_debugStats[i].GetType() == typeof(T))
                {
                    return (T)_debugStats[i];
                }
            }
            
            return null;
        }
        
        public string GetProfilerStat(ProfilerCategory category, string statName, bool valueWithCache = false)
        {
            var key = $"{category.ToString()}::{statName}";
            
            if (!_profilerStats.TryGetValue(key, out var stat))
            {
                var newStat = new ProfilerStat(category, statName);
                
                _profilerStats.Add(key, newStat);
                
                newStat.Start();
                
                return "init...";
            }

            if (!stat.Recorder.Valid)
            {
                return "not valid";
            }
            
            if (!stat.Recorder.IsRunning)
            {
                return "running...";
            }
            
            return valueWithCache ? stat.GetCachedValue() : stat.GetValue();
        }
    }
    
    internal static class UnityProfilerRecorderExtension
    {
        public static long GetRawValue(this ProfilerRecorder recorder)
        {
            return recorder.LastValue;
        }
        
        public static string GetFormattedValue(this ProfilerRecorder recorder)
        {
            return recorder.LastValue.ToString("N0", NumberFormatInfo.CurrentInfo);
        }
        
        public static string GetFormattedValueWithCaching(this ProfilerRecorder recorder, ref long cachedValue)
        {
            var value = recorder.GetRawValue();
            cachedValue = value == 0 || value == cachedValue * 2 ? cachedValue : value;
            
            return cachedValue.ToString("N0", NumberFormatInfo.CurrentInfo);
        }
    }
}