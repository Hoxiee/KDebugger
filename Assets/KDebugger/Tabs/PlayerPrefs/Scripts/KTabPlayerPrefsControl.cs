using System;
using KDebugger.Systems.TabSystem;
using KDebugger.Tabs.PlayerPrefs;
using KDebugger.Tabs.PlayerPrefs.Accessor;
using KDebugger.Tabs.PlayerPrefs.Containers;
using KDebugger.UI.Windows.Popup;
using UnityEngine;

namespace KDebugger.Tabs.PlayerPrefs
{
    public sealed class KTabPlayerPrefsControl : KTabControl
    {
        [SerializeField] private TabSettings _settings = new TabSettings();

        [Header("Containers")]
        [SerializeField] private KPlayerPrefsViewer _playerPrefsViewer;
        [SerializeField] private KPlayerPrefsInfoViewer _playerPrefsInfoViewer;
        [SerializeField] private RectTransform _notSupportedMessage;
        [SerializeField] private KPopupWindow _addPrefsPopupWindow;

        public TabSettings Settings => _settings;

        internal KPlayerPrefsViewer PlayerPrefsViewer => _playerPrefsViewer;
        internal KPlayerPrefsInfoViewer PlayerPrefsInfoViewer => _playerPrefsInfoViewer;

        public override string Id => TabId;

        public const string TabId = "kdebugger.player_prefs";

        protected override void OnTabEnter()
        {
            if (PlayerPrefsAccessor.SupportedOnCurrentPlatform)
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
            if (PlayerPrefsAccessor.SupportedOnCurrentPlatform)
            {
                CloseAddPlayerPrefsPopupWindow();
            }
        }

        internal void OpenAddPlayerPrefsPopupWindow()
        {
            _addPrefsPopupWindow.Open();
        }

        internal void CloseAddPlayerPrefsPopupWindow()
        {
            _addPrefsPopupWindow.Close();
        }

        internal void OpenViewer()
        {
            Open(PlayerPrefsViewers.Viewer);
            
            _playerPrefsViewer.Refresh();
        }

        internal void OpenInfoViewer(PlayerPrefsEntry entry)
        {
            Open(PlayerPrefsViewers.InfoViewer);
            
            _playerPrefsInfoViewer.Setup(entry);
        }

        private void Open(PlayerPrefsViewers viewer)
        {
            _playerPrefsViewer.gameObject.SetActive(viewer == PlayerPrefsViewers.Viewer);
            _playerPrefsInfoViewer.gameObject.SetActive(viewer == PlayerPrefsViewers.InfoViewer);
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

public static partial class KDebugTabExtension
{
    public static KTabPlayerPrefsControl GetPlayerPrefs(this KDebug.KDebugPanelTabs _)
    {
        return KDebug.DebugPanel.TabController.GetTabControl<KTabPlayerPrefsControl>(KTabPlayerPrefsControl.TabId);
    }
}