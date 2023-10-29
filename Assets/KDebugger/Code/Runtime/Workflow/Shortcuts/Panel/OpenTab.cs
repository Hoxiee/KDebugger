using System;
using JetBrains.Annotations;
using KDebugger.Plugins.TriInspector;
using KDebugger.Services.EventBus;
using KDebugger.Services.Panel;
using KDebugger.Services.Settings;
using UnityEngine;

namespace KDebugger.Workflow.Shortcuts.Panel
{
    [Serializable]
    [UsedImplicitly]
    public struct OpenTab : IDebugShortcutEvent
    {
        [Dropdown("EditorProp_TabList")]
        [SerializeField] private string _tab;
            
        private IDebugPanel _debugPanel;
        
        public void Execute()
        {
            var type = Type.GetType(_tab);
            
            if (type == null) return;
            
            _debugPanel ??= KDebug.Services.Resolve<IDebugPanel>();
            
            _debugPanel?.Tabs.Show(type);
        }

        #region EDITOR - TRI INSPECTOR
        
#if UNITY_EDITOR
        [UsedImplicitly]
        private TriDropdownList<string> EditorProp_TabList
        {
            get
            {
                var list = new TriDropdownList<string>();
                
                if (!KBootSettings.TryGetCurrentSettings(out var settings)) return list;
                
                var tabs = settings.Tabs;
                
                foreach (var definition in tabs)
                {
                    list.Add(definition.Tab.Title, definition.Tab.GetType().AssemblyQualifiedName);
                }
                
                return list;
            }
        }
#endif
        
        #endregion
    }
}