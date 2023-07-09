using KDebugger.Plugins.ShizoGames.ShizoUtility;

namespace KDebugger.Services.Statistics
{
    public static class StatisticUpdater
    {
        private static DebugStatistics _statistics;
        
        public static void Init(DebugStatistics statistics)
        {
            if (_statistics != null) return;
            
            _statistics = statistics;
            
            StaticUpdater.Add(UpdateEventType.Update, _statistics.Update);
        }
        
        public static void Dispose()
        {
            StaticUpdater.Remove(UpdateEventType.Update, _statistics.Update);
            
            _statistics = null;
        }
    }
}