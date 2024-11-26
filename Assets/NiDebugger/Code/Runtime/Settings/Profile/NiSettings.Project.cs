using System;
using JetBrains.Annotations;
using UnityEngine;

namespace NiDebugger
{
    internal sealed partial class NiSettings
    {
        [PublicAPI]
        [Flags]
        public enum LogLevelMask
        {
            None,
            Log = 1,
            Warning = 1 << 1,
            Error = 1 << 2,
        }
        
        [PublicAPI]
        [Serializable]
        public sealed class ProjectSettings
        {
            [SerializeField] private LogLevelMask _logLevel = (LogLevelMask)int.MaxValue;
            [SerializeField] private bool _collectGarbageAfterStartup = true;
            [SerializeField] private bool _hideInHierarchy = false;
            
            [SerializeField] private string _description = string.Empty;
            
            public LogLevelMask LogLevel => _logLevel;
            public bool CollectGarbageAfterStartup => _collectGarbageAfterStartup;
            public bool HideInHierarchy => _hideInHierarchy;
            
            public string Description => _description;
        }
    }
}