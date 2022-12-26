using System;
using KDebugger.Systems.TabSystem;
using KDebugger.Tabs.BugReports;
using UnityEngine;

namespace KDebugger.Tabs.BugReports
{
    public sealed class KTabBugReportsControl : KTabControl
    {
        [SerializeField] private TabSettings _settings = new TabSettings();
        
        public TabSettings Settings => _settings;
        
        public override string Id => TabId;
        
        public const string TabId = "kdebugger.bug_reports";
        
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
        return KDebug.DebugPanel.TabController.GetTabControl<KTabBugReportsControl>(KTabBugReportsControl.TabId);
    }
}