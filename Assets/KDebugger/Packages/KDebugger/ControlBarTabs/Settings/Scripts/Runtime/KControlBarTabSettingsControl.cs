using System;
using KDebugger.Packages.KDebugger.ControlBarTabs.Settings.Scripts.Runtime.View.Settings;
using KDebugger.Systems.ParameterSystem.Parameters.Base;
using KDebugger.Systems.TabSystem;
using UnityEngine;

namespace KDebugger.Packages.KDebugger.ControlBarTabs.Settings.Scripts.Runtime
{
    public sealed class KControlBarTabSettingsControl : KTabControl
    {
        [Header("Views")]
        [SerializeField] private KSettingsViewer _settingsViewer;
        
        public const string TabId = KDebugConst.ControlBarTabPrefix + "settings";

        public override string Id => TabId;

        public KParameterBase AddParameter<T>(string name, string group)
        {
            return _settingsViewer.AddParameter<T>(name, group);
        }
    }

    public static class KControlBarTabSettingsControlExtension
    {
        public static KControlBarTabSettingsControl GetSettings(this KDebug.KDebugPanelTabs _)
        {
            return KDebug.DebugPanel.TabController.GetTabControl<KControlBarTabSettingsControl>(KControlBarTabSettingsControl.TabId);
        }
    }
}