using Kato.KDebugger.Runtime;
using Kato.KDebugger.Runtime.DebugPanel.TabSystem;

namespace Kato.KDebugger.Tabs.BugReports
{
    public sealed class KTabBugReportsControl : KTabControl
    {
        public const string TabId = "kdebugger.bug_reports";

        public override string Id => TabId;
    }

    public static partial class KDebugTabExtension
    {
        public static KTabBugReportsControl GetBugReports(this KDebug.KDebugPanelTabs _)
        {
            return KDebug.GetTabControl<KTabBugReportsControl>(KTabBugReportsControl.TabId);
        }
    }
}