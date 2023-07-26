using System;
using JetBrains.Annotations;
using KDebugger.Core.ServiceLocator;
using KDebugger.Plugins.ShizoGames.PlayerPrefsAccessor;
using KDebugger.Plugins.TriInspector;
using KDebugger.Services.Panel;
using KDebugger.Services.Tabs;
using KDebugger.Tabs;
using KDebugger.Tabs.PlayerPrefs.Main;
using KDebugger.Tabs.PlayerPrefs.Popups;
using UnityEngine;

// ReSharper disable once CheckNamespace
namespace KDebugger.Tabs
{
    [DeclareFoldoutGroup("Views", Expanded = true)]
    [DeclareFoldoutGroup("Popups", Expanded = true)]
    [DeclareFoldoutGroup("Other", Expanded = true)]
    public sealed class PlayerPrefsTab : DebugTab, IDebugTabSettings
    {
        public TabAPI API { get; private set; }
        public DebugTabSettings Settings { get; set; } = new TabSettings();
        
        [GroupNext("Views")]
        [SerializeField] private PlayerPrefsTabMainView _mainView;

        [GroupNext("Popups")]
        [SerializeField] private PlayerPrefsInfoPopup _infoPopup;
        [SerializeField] private AddPlayerPrefsPopup _addPopup;
        
        [GroupNext("Other")]
        [SerializeField] private RectTransform _notAvailableMessage;

        [Resolve] private IDebugPanel _debugPanel;
        
        #region Tab Callbacks

        protected override void OnPreSetup(TabController controller)
        {
            API = new TabAPI(this, (TabSettings) Settings);

            _mainView.Setup(this);
        }

        protected override void OnSetup()
        {
            if (PPrefsAccessor.IsSupportedOnCurrentPlatform)
            {
                Show_MainView();
            }
            else
            {
                if (((TabSettings)Settings).DisableTabIfNotAvailable)
                {
                    _debugPanel.Tabs.Remove(_debugPanel.Tabs.Get<PlayerPrefsTab>());
                }
                
                Show_NotAvailableMessage();
            }
        }
        
        protected override void OnDispose()
        {
        }
        
        internal override void OnTabEnter()
        {
            _mainView.Refresh();
        }
        
        internal override void OnTabExit()
        {
            if (PPrefsAccessor.IsSupportedOnCurrentPlatform)
            {
                _addPopup.Hide();
            }
        }
        
        internal override void OnTabReload()
        {
            _mainView.Refresh();
        }
        
        #endregion
        
        #region Private API

        // API for use within this class.

        
        
        #endregion

        #region Internal API

        // API used inside the module by other elements of this module,
        // it is recommended to mark all methods in this block with the access modifier internal.
        
        internal void Show_MainView()
        {
            _mainView.gameObject.SetActive(true);
            _notAvailableMessage.gameObject.SetActive(false);
            
            _mainView.Refresh();
        }
        
        internal void Show_InfoPopup(PPrefsEntry entry)
        {
            _infoPopup.ShowEntry(entry);
        }
        
        internal void Show_AddPlayerPrefsPopup()
        {
            _addPopup.Show();
        }
        
        internal void Show_NotAvailableMessage()
        {
            _mainView.gameObject.SetActive(false);
            _notAvailableMessage.gameObject.SetActive(true);
        }

        internal void DeleteKey(string key)
        {
            UnityEngine.PlayerPrefs.DeleteKey(key);
            
            _mainView.Refresh();
        }
        
        internal void SetValueToEntry(PPrefsEntry entry)
        {
            switch (entry.Type)
            {
                case PlayerPrefsType.String:
                    UnityEngine.PlayerPrefs.SetString(entry.Key, entry.Value);
                    break;
                case PlayerPrefsType.Float:
                    if (float.TryParse(entry.Value, out var floatValue))
                    {
                        UnityEngine.PlayerPrefs.SetFloat(entry.Key, floatValue);
                    }
                    break;
                case PlayerPrefsType.Int:
                    if (int.TryParse(entry.Value, out var intValue))
                    {
                        UnityEngine.PlayerPrefs.SetInt(entry.Key, intValue);
                    }
                    break;
            }
            
            _mainView.Refresh();
        }
        
        internal void MainView_Refresh()
        {
            _mainView.Refresh();
        }
        
        #endregion

        #region Public API

        // API can have any scope. It is desirable to specify private, so that it is possible to access the API
        // only through a layer in the form of an internal TabAPI class.
        
        private bool AvailableOnThisPlatform()
        {
            return PPrefsAccessor.IsSupportedOnCurrentPlatform;
        }

        #endregion
    
        public readonly struct TabAPI
        {
            internal readonly PlayerPrefsTab TabInstance;
            internal readonly TabSettings TabSettings;
                
            public TabAPI(PlayerPrefsTab tab, TabSettings settings)
            {
                TabInstance = tab;
                TabSettings = settings;
            }

            [PublicAPI]
            public bool IsAvailableOnThisPlatform()
            {
                return TabInstance.AvailableOnThisPlatform();
            }
        }
        
        [Serializable]
        public sealed class TabSettings : DebugTabSettings
        {
            [SerializeField] private bool _disableTabIfNotAvailable;
            [SerializeField] private bool _readOnly;
            
            [Space]
            [SerializeField] private bool _hideUnnecessaryPrefs = true;
            
            [ShowIf(nameof(_hideUnnecessaryPrefs))]
            [SerializeField] private string[] _hiddenPlayerPrefs = Array.Empty<string>();

            public bool DisableTabIfNotAvailable => _disableTabIfNotAvailable;
            public bool ReadOnly => _readOnly;
            
            public bool HideUnnecessaryPrefs => _hideUnnecessaryPrefs;
            public string[] HiddenPlayerPrefs => _hiddenPlayerPrefs;
        }
    }
}

public sealed partial class DebugToolsContainer
{
    private PlayerPrefsTab.TabAPI _playerPrefs;
    
    public PlayerPrefsTab.TabAPI PlayerPrefs => !_playerPrefs.TabInstance
        ? _playerPrefs = DebugPanel.Tabs.Has<PlayerPrefsTab>()
            ? DebugPanel.Tabs.Get<PlayerPrefsTab>().API
            : default
        : _playerPrefs;
}