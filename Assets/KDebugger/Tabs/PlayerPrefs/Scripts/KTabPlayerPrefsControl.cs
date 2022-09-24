using Kato.KDebugger.Runtime;
using Kato.KDebugger.Runtime.DebugPanel.TabSystem;

namespace Kato.KDebugger.Tabs.PlayerPrefs
{
    public sealed class KTabPlayerPrefsControl : KTabControl
    {
        public const string TabId = "kdebugger.player_prefs";

        public override string Id => TabId;
    }

    public static partial class KDebugTabExtension
    {
        public static KTabPlayerPrefsControl GetPlayerPrefs(this KDebug debug)
        {
            return debug.GetTabControl<KTabPlayerPrefsControl>(KTabPlayerPrefsControl.TabId);
        }
    }
}