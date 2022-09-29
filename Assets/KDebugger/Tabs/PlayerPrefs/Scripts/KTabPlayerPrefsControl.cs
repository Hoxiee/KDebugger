using System;
using Kato.KDebugger.Runtime;
using Kato.KDebugger.Runtime.DebugPanel.TabSystem;
using UnityEngine;

namespace Kato.KDebugger.Tabs.PlayerPrefs
{
    public sealed class KTabPlayerPrefsControl : KTabControl
    {
        [SerializeField] private TabSettings _settings = new TabSettings();
        
        public TabSettings Settings => _settings;
        
        public override string Id => TabId;
        
        public const string TabId = "kdebugger.player_prefs";
        
        [Serializable]
        public class TabSettings : KTabSettings
        {
            
        }
    }

    public static partial class KDebugTabExtension
    {
        public static KTabPlayerPrefsControl GetPlayerPrefs(this KDebug.KDebugPanelTabs _)
        {
            return KDebug.GetTabControl<KTabPlayerPrefsControl>(KTabPlayerPrefsControl.TabId);
        }
    }
}