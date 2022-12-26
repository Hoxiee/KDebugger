using System;
using KDebugger.Systems.TabSystem;
using KDebugger.Tabs.Inspector;
using UnityEngine;

namespace KDebugger.Tabs.Inspector
{
    public sealed class KTabInspectorControl : KTabControl
    {
        [SerializeField] private TabSettings _settings = new TabSettings();
        
        public TabSettings Settings => _settings;
        
        public override string Id => TabId;
        
        public const string TabId = "kdebugger.inspector";
        
        [Serializable]
        public sealed class TabSettings : KTabSettings
        {
            
        }
    }
}

public static class KTabInspectorControlExtension
{
    internal static KTabInspectorControl GetInspector(this KDebug.KDebugPanelTabs _)
    {
        return KDebug.DebugPanel.TabController.GetTabControl<KTabInspectorControl>(KTabInspectorControl.TabId);
    }
}