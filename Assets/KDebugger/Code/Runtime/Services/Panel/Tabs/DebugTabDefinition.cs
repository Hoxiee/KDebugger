using System;
using UnityEngine;

namespace KDebugger.Services.Panel.Tabs
{
    [Serializable]
    public sealed class DebugTabDefinition
    {
        [SerializeField] private DebugTab _tab;
        
        [SerializeReference] private DebugTabSettings _tabSettings;
        
        public DebugTab Tab => _tab;
        public DebugTabSettings TabSettings => _tabSettings;

        internal DebugTabDefinition(DebugTab tab)
        {
            _tab = tab;
            _tabSettings = _tab is IDebugTabSettings tabSettings ? tabSettings.Settings : null;
        }
    }
}