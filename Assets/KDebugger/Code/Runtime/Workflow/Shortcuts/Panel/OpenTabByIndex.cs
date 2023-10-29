using System;
using JetBrains.Annotations;
using KDebugger.Services.EventBus;
using KDebugger.Services.Panel;
using UnityEngine;

namespace KDebugger.Workflow.Shortcuts.Panel
{
    [Serializable]
    [UsedImplicitly]
    public struct OpenTabByIndex : IDebugShortcutEvent
    {
        [SerializeField] private byte _index;
        
        private IDebugPanel _debugPanel;
        
        public void Execute()
        {
            _debugPanel ??= KDebug.Services.Resolve<IDebugPanel>();

            _debugPanel?.Tabs.ShowByIndex(_index);
        }
    }
}