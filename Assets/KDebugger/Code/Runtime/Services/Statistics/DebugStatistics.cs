using System;
using System.Collections.Generic;
using KDebugger.Core.ServiceLocator;

namespace KDebugger.Services.Statistics
{
    public sealed class DebugStatistics : IDebugService
    {
        private readonly DebugStat[] _debugStats;

        public DebugStatistics()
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
        
        public void Update()
        {
            foreach (var stat in _debugStats)
            {
                stat.Update();
            }
        }
    }
}