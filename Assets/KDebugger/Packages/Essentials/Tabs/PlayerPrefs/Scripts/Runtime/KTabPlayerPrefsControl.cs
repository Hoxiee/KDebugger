using System;
using KDebugger.Packages.Essentials.Tabs.PlayerPrefs;
using KDebugger.Packages.Essentials.Tabs.PlayerPrefs.PlayerPrefsAccessor;
using KDebugger.Packages.Essentials.Tabs.PlayerPrefs.View.AddPlayerPref;
using KDebugger.Packages.Essentials.Tabs.PlayerPrefs.View.Info;
using KDebugger.Packages.Essentials.Tabs.PlayerPrefs.View.Viewer;
using KDebugger.Systems.TabSystem;
using UnityEngine;

namespace KDebugger.Packages.Essentials.Tabs.PlayerPrefs
{
    public sealed class KTabPlayerPrefsControl : KTabControl
    {
        [SerializeField] private TabSettings _settings = new TabSettings();

        [Header("Components")]
        [SerializeField] private RectTransform _notSupportedMessage;
        
        [Header("Views")]
        [SerializeField] private KPlayerPrefsViewer _playerPrefsViewer;
        [SerializeField] private KPlayerPrefInfo _playerPrefInfo;
        [SerializeField] private KAddPlayerPref _addPlayerPref;

        public TabSettings Settings => _settings;

        public override string Id => TAB_ID;

        public const string TAB_ID = KDebugConst.TAB_PREFIX + "player_prefs";

        internal KPlayerPrefsViewer PlayerPrefsViewer => _playerPrefsViewer;
        
        protected override void OnTabEnter()
        {
            if (PPrefsAccessor.SupportedOnCurrentPlatform)
            {
                OpenViewer();
            }
            else
            {
                ShowNotSupportedMessage();
            }
        }

        protected override void OnTabExit()
        {
            if (PPrefsAccessor.SupportedOnCurrentPlatform)
            {
                _addPlayerPref.Close();
            }
        }

        internal void OpenViewer()
        {
            _playerPrefsViewer.gameObject.SetActive(true);
            _notSupportedMessage.gameObject.SetActive(false);
            
            _playerPrefsViewer.Refresh();
        }

        internal void OpenInfoViewer(PPrefsEntry entry)
        {
            _playerPrefInfo.SetEntry(entry);
            _playerPrefInfo.Open();
        }

        internal void ShowNotSupportedMessage()
        {
            _playerPrefsViewer.gameObject.SetActive(false);
            _notSupportedMessage.gameObject.SetActive(true);
        }

        [Serializable]
        public class TabSettings : KTabSettings
        {
            [SerializeField] private bool _hideUnnecessaryPrefs = true;
            [SerializeField] private string[] _hiddenPlayerPrefs = Array.Empty<string>();

            public bool HideUnnecessaryPrefs => _hideUnnecessaryPrefs;
            public string[] HiddenPlayerPrefs => _hiddenPlayerPrefs;
        }
    }
}

public static class KTabPlayerPrefsControlExtension
{
    internal static KTabPlayerPrefsControl GetPlayerPrefs(this KDebug.KDebugPanelTabs _)
    {
        return KDebug.DebugPanel.TabController.GetTabControl<KTabPlayerPrefsControl>(KTabPlayerPrefsControl.TAB_ID);
    }
}