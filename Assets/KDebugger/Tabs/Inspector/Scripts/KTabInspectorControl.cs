using System;
using Kato.KDebugger.Runtime;
using Kato.KDebugger.Runtime.DebugPanel.TabSystem;
using UnityEngine;

namespace Kato.KDebugger.Tabs.Inspector
{
    public sealed class KTabInspectorControl : KTabControl
    {
        [SerializeField] private TabSettings _settings = new TabSettings();
        
        public TabSettings Settings => _settings;
        
        public override string Id => TabId;
        
        public const string TabId = "kdebugger.inspector";
        
        [Serializable]
        public sealed class TabSettings : KTabSettings
        {
            
        }
    }

    public static partial class KDebugTabExtension
    {
        public static KTabInspectorControl GetInspector(this KDebug.KDebugPanelTabs _)
        {
            return KDebug.GetTabControl<KTabInspectorControl>(KTabInspectorControl.TabId);
        }
    }
}