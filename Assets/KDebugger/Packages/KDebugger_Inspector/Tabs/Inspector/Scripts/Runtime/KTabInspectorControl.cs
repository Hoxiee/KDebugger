using System;
using KDebugger;
using KDebugger.Packages.KDebugger_Inspector.Tabs.Inspector;
using KDebugger.Systems.TabSystem;
using UnityEngine;

namespace KDebugger.Packages.KDebugger_Inspector.Tabs.Inspector
{
    public sealed class KTabInspectorControl : KTabControl
    {
        [SerializeField] private TabSettings _settings = new TabSettings();
        
        public TabSettings Settings => _settings;
        
        public override string Id => TabId;
        
        public const string TabId = KDebugConst.TAB_PREFIX + "inspector";
        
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