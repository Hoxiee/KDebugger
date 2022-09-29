using System;
using Kato.KDebugger.Runtime;
using Kato.KDebugger.Runtime.DebugPanel.TabSystem;
using UnityEngine;

namespace Kato.KDebugger.Tabs.BugReports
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

    public static partial class KDebugTabExtension
    {
        public static KTabBugReportsControl GetBugReports(this KDebug.KDebugPanelTabs _)
        {
            return KDebug.GetTabControl<KTabBugReportsControl>(KTabBugReportsControl.TabId);
        }
    }
}