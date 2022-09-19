using Kato.KDebugger.Runtime;
using Kato.KDebugger.Runtime.DebugPanel.TabSystem;

namespace Kato.KDebugger.Tabs.Console
{
    public sealed class KTabConsoleControl : KTabControl
    {
        public const string TabId = "kdebugger.console";

        public override string Id => TabId;

        public void AddConsoleEntry()
        {
            
        }
    }

    public static partial class KDebugTabExtension
    {
        public static KTabConsoleControl Console(this KDebug debug)
        {
            return debug.GetTabControl<KTabConsoleControl>(KTabConsoleControl.TabId);
        }
    }
}