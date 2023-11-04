using System;
using JetBrains.Annotations;
using KDebugger.Services.EventBus;
using UnityEngine;

namespace KDebugger.Services.Panel.Shortcuts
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
            
            if (_debugPanel == null) return;

            if (_debugPanel.IsVisible && _debugPanel.Tabs.ActiveTabIndex == _index)
            {
                _debugPanel.Hide();
            }
            else
            {
                _debugPanel.Show(_index);
            }
        }
    }
}