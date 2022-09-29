using System;
using Kato.KDebugger.Runtime;
using Kato.KDebugger.Runtime.DebugPanel.TabSystem;
using UnityEngine;

namespace Kato.KDebugger.Tabs.Widgets
{
    public sealed class KTabWidgetsControl : KTabControl
    {
        [SerializeField] private TabSettings _settings = new TabSettings();
        
        public TabSettings Settings => _settings;
        
        public override string Id => TabId;
        
        public const string TabId = "kdebugger.widgets";
        
        [Serializable]
        public class TabSettings : KTabSettings
        {
            
        }
    }

    public static partial class KDebugTabExtension
    {
        public static KTabWidgetsControl GetWidgets(this KDebug.KDebugPanelTabs _)
        {
            return KDebug.GetTabControl<KTabWidgetsControl>(KTabWidgetsControl.TabId);
        }
    }
}