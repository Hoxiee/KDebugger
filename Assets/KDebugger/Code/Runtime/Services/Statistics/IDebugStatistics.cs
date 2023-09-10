using KDebugger.Core.ServiceLocator;
using KDebugger.Services.Statistics.Stats.Base;
using Unity.Profiling;

namespace KDebugger.Services.Statistics
{
    public interface IDebugStatistics : IDebugService
    {
        T GetStat<T>() where T : DebugStat;
        string GetProfilerStat(ProfilerCategory category, string statName, bool valueWithCache = false);
    }
}