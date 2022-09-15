using Kato.KDebugger.Runtime;
using Kato.KDebugger.Runtime.DebugPanel.TabSystem;

namespace Kato.KDebugger.Tabs.Widgets
{
    public sealed class KTabWidgetsControl : KTabControl
    {
        public const string TabId = "kdebugger.widgets";

        public override string Id => TabId;
    }

    public static partial class KDebugTabExtension
    {
        public static KTabWidgetsControl Widgets(this KDebug debug)
        {
            return debug.GetTabControl<KTabWidgetsControl>(KTabWidgetsControl.TabId);
        }
    }
}