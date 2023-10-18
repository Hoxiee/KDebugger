using JetBrains.Annotations;
using KDebugger.Core.ServiceLocator;
using UnityEngine;

namespace KDebugger.Services.Logger
{
    [PublicAPI]
    public interface IDebugLogger : IDebugService
    {
        public string Prefix { get; }
        public Color PrefixColor { get; }

        public void Log(object arg);
        public void Log(params object[] arg);
        
        public void LogWarning(object arg);
        public void LogWarning(params object[] args);
        
        public void LogError(object arg);
        public void LogError(params object[] args);
    }
}