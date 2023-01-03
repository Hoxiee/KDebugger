using System;
using KDebugger;
using KDebugger.Packages.KDebugger.Tabs.PlayerPrefs;
using KDebugger.Packages.KDebugger.Tabs.PlayerPrefs.Plugins.Kato.PlayerPrefsAccessor;
using KDebugger.Packages.KDebugger.Tabs.PlayerPrefs.View.PrefsInfoView;
using KDebugger.Packages.KDebugger.Tabs.PlayerPrefs.View.PrefsView;
using KDebugger.Systems.TabSystem;
using KDebugger.UI.Windows;
using UnityEngine;

namespace KDebugger.Packages.KDebugger.Tabs.PlayerPrefs
{
    public sealed class KTabPlayerPrefsControl : KTabControl
    {
        [SerializeField] private TabSettings _settings = new TabSettings();

        [Header("Containers")]
        [SerializeField] private KPlayerPrefsView _playerPrefsView;
        [SerializeField] private KPlayerPrefsInfoView _playerPrefsInfoView;
        [SerializeField] private RectTransform _notSupportedMessage;
        [SerializeField] private KPopupWindow _addPrefsPopupWindow;

        public TabSettings Settings => _settings;

        public override string Id => TabId;

        public const string TabId = KDebugConst.TabPrefix + "player_prefs";

        internal KPlayerPrefsView PlayerPrefsView => _playerPrefsView;
        internal KPlayerPrefsInfoView PlayerPrefsInfoView => _playerPrefsInfoView;
        
        protected override void OnTabEnter()
        {
            if (PPrefsAccessor.SupportedOnCurrentPlatform)
            {
                OpenViewer();
            }
            else
            {
                Open(PlayerPrefsViewers.NotSupportedMessage);
            }
        }

        protected override void OnTabExit()
        {
            if (PPrefsAccessor.SupportedOnCurrentPlatform)
            {
                CloseAddPlayerPrefsPopupWindow();
            }
        }

        internal void OpenAddPlayerPrefsPopupWindow()
        {
            _addPrefsPopupWindow.Show();
        }

        internal void CloseAddPlayerPrefsPopupWindow()
        {
            _addPrefsPopupWindow.Hide();
        }

        internal void OpenViewer()
        {
            Open(PlayerPrefsViewers.Viewer);
            
            _playerPrefsView.Refresh();
        }

        internal void OpenInfoViewer(PlayerPrefsEntry entry)
        {
            Open(PlayerPrefsViewers.InfoViewer);
            
            _playerPrefsInfoView.Setup(entry);
        }

        private void Open(PlayerPrefsViewers viewer)
        {
            _playerPrefsView.gameObject.SetActive(viewer == PlayerPrefsViewers.Viewer);
            _playerPrefsInfoView.gameObject.SetActive(viewer == PlayerPrefsViewers.InfoViewer);
            _notSupportedMessage.gameObject.SetActive(viewer == PlayerPrefsViewers.NotSupportedMessage);
        }

        [Serializable]
        public class TabSettings : KTabSettings
        {
            [SerializeField] private bool _hideUnnecessaryPrefs = true;
            [SerializeField] private string[] _hiddenPlayerPrefs = Array.Empty<string>();

            public bool HideUnnecessaryPrefs => _hideUnnecessaryPrefs;
            public string[] HiddenPlayerPrefs => _hiddenPlayerPrefs;
        }

        private enum PlayerPrefsViewers
        {
            Viewer,
            InfoViewer,
            NotSupportedMessage,
        }
    }
}

public static class KTabPlayerPrefsControlExtension
{
    internal static KTabPlayerPrefsControl GetPlayerPrefs(this KDebug.KDebugPanelTabs _)
    {
        return KDebug.DebugPanel.TabController.GetTabControl<KTabPlayerPrefsControl>(KTabPlayerPrefsControl.TabId);
    }
}