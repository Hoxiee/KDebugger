using System;
using KDebugger.Plugins.TriInspector;
using KDebugger.Services.EventBus;
using UnityEngine;

namespace KDebugger.Workflow.Shortcuts.Panel
{
    [Serializable]
    public struct OpenTab : IDebugShortcutEvent
    {
        // TODO: Add dropdown attribute
        [Required]
        [SerializeField] private string _tab;
        
        public string Tab => _tab;
        
        public void Execute()
        {
            
        }
    }
}