using System;
using KDebugger;
using KDebugger.Systems.TabSystem;
using KDebugger.Tabs.Widgets;
using UnityEngine;

namespace KDebugger.Tabs.Widgets
{
    public sealed class KTabWidgetsControl : KTabControl
    {
        [SerializeField] private TabSettings _settings = new TabSettings();
        
        public TabSettings Settings => _settings;
        
        public override string Id => TabId;
        
        public const string TabId = KDebugConst.TabPrefix + "widgets";
        
        [Serializable]
        public class TabSettings : KTabSettings
        {
            
        }
    }
}

public static class KTabWidgetsControlExtension
{
    public static KTabWidgetsControl GetWidgets(this KDebug.KDebugPanelTabs _)
    {
        return KDebug.DebugPanel.TabController.GetTabControl<KTabWidgetsControl>(KTabWidgetsControl.TabId);
    }
}