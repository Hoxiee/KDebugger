using System;
using KDebugger.Packages.KDebugger.ControlBar.Tabs.Settings;
using KDebugger.Packages.KDebugger.ControlBar.Tabs.Settings.View.Settings;
using KDebugger.Systems.ParameterSystem.Parameters.Base;
using KDebugger.Systems.TabSystem;
using UnityEngine;

namespace KDebugger.Packages.KDebugger.ControlBar.Tabs.Settings
{
    public sealed class KControlBarTabSettingsControl : KTabControl
    {
        [Header("Views")]
        [SerializeField] private KSettingsViewer _settingsViewer;
        
        public const string TAB_ID = KDebugConst.CONTROL_BAR_TAB_PREFIX + "settings";

        public override string Id => TAB_ID;

        public KParameterBase AddParameter<T>(string parameterName, string groupName, Func<T> getter, Action<T> setter)
        {
            return _settingsViewer.AddParameter<T>(parameterName, groupName, getter, setter);
        }
    }

}

public static class KControlBarTabSettingsControlExtension
{
    public static KControlBarTabSettingsControl GetSettings(this KDebug.KDebugPanelTabs _)
    {
        return KDebug.DebugPanel.TabController.GetTabControl<KControlBarTabSettingsControl>(KControlBarTabSettingsControl.TAB_ID);
    }
}