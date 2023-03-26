using System;
using KDebugger;
using KDebugger.Packages.KDebugger.Tabs.Widgets;
using KDebugger.Systems.TabSystem;
using UnityEngine;

namespace KDebugger.Packages.KDebugger.Tabs.Widgets
{
    public sealed class KTabWidgetsControl : KTabControl
    {
        [SerializeField] private TabSettings _settings = new TabSettings();
        
        public TabSettings Settings => _settings;
        
        public override string Id => TAB_ID;
        
        public const string TAB_ID = KDebugConst.TAB_PREFIX + "widgets";
        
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
        return KDebug.DebugPanel.TabController.GetTabControl<KTabWidgetsControl>(KTabWidgetsControl.TAB_ID);
    }
}