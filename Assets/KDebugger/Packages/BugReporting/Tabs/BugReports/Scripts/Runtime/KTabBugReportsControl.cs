using System;
using KDebugger.Packages.BugReporting.Tabs.BugReports;
using KDebugger.Systems.TabSystem;
using UnityEngine;

namespace KDebugger.Packages.BugReporting.Tabs.BugReports
{
    public sealed class KTabBugReportsControl : KTabControl
    {
        [SerializeField] private TabSettings _settings = new TabSettings();
        
        public TabSettings Settings => _settings;
        
        public override string Id => TAB_ID;
        
        public const string TAB_ID = KDebugConst.TAB_PREFIX + "bug_reports";
        
        [Serializable]
        public sealed class TabSettings : KTabSettings
        {
            
        }
    }
}

public static class KTabBugReportsControlExtension
{
    internal static KTabBugReportsControl GetBugReports(this KDebug.KDebugPanelTabs _)
    {
        return KDebug.DebugPanel.TabController.GetTabControl<KTabBugReportsControl>(KTabBugReportsControl.TAB_ID);
    }
}
