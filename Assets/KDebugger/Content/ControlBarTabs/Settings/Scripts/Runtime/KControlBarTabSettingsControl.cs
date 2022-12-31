using KDebugger;
using KDebugger.ControlBarTabs.Settings;
using KDebugger.Systems.TabSystem;

namespace KDebugger.ControlBarTabs.Settings
{
    public sealed class KControlBarTabSettingsControl : KTabControl
    {
        public const string TabId = KDebugConst.ControlBarTabPrefix + "settings";

        public override string Id => TabId;
    }
}

public static class KControlBarTabSettingsControlExtension
{
    public static KControlBarTabSettingsControl GetSettings(this KDebug.KDebugPanelTabs _)
    {
        return KDebug.DebugPanel.TabController.GetTabControl<KControlBarTabSettingsControl>(KControlBarTabSettingsControl.TabId);
    }
}