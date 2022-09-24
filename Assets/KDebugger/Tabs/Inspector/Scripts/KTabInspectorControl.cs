using Kato.KDebugger.Runtime;
using Kato.KDebugger.Runtime.DebugPanel.TabSystem;

namespace Kato.KDebugger.Tabs.Inspector
{
    public sealed class KTabInspectorControl : KTabControl
    {
        public const string TabId = "kdebugger.inspector";

        public override string Id => TabId;
    }

    public static partial class KDebugTabExtension
    {
        public static KTabInspectorControl GetInspector(this KDebug debug)
        {
            return debug.GetTabControl<KTabInspectorControl>(KTabInspectorControl.TabId);
        }
    }
}