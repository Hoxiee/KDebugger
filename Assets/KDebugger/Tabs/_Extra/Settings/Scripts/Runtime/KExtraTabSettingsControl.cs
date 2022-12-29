using KDebugger.Systems.TabSystem;
using KDebugger.Tabs._Extra.Settings;

namespace KDebugger.Tabs._Extra.Settings
{
    public sealed class KExtraTabSettingsControl : KTabControl
    {
        public const string TabId = "kdebugger_extra.settings";

        public override string Id => TabId;
    }
}

public static class KExtraTabSettingsControlExtension
{
    public static KExtraTabSettingsControl GetSettings(this KDebug.KDebugPanelTabs _)
    {
        return KDebug.DebugPanel.TabController.GetTabControl<KExtraTabSettingsControl>(KExtraTabSettingsControl.TabId);
    }
}