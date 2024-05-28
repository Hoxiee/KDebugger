using System;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using KDebugger.Core;
using KDebugger.Plugins.ShizoGames.PlayerPrefsAccessor;
using KDebugger.Services.Panel;
using KDebugger.Services.Panel.Tabs;
using KDebugger.Tabs;
using KDebugger.Tabs.PlayerPrefs.Views.Main;
using KDebugger.Tabs.PlayerPrefs.Popups;
using UnityEngine;

// ReSharper disable once CheckNamespace
namespace KDebugger.Tabs
{
    public sealed class PlayerPrefsTab : DebugTab, IDebugTabSettings
    {
        public const string RESOURCES_ROOT = "KDebugger/Modules/kdebugger.playerprefs_editor/Tabs/PlayerPrefs";
        
        public override string ModuleName => "kdebugger.playerprefs_editor";
        
        public TabAPI API { get; private set; }
        public DebugTabSettings Settings { get; set; } = new TabSettings();
        
        [Title("Views")]
        [SerializeField] private PlayerPrefsTabMainView _mainView;

        [Title("Popups")]
        [SerializeField] private PlayerPrefsInfoPopup _infoPopup;
        [SerializeField] private AddPlayerPrefsPopup _addPopup;
        
        [Title("Other")]
        [SerializeField] private RectTransform _notAvailableMessage;
        
        [Resolve] private IDebugPanel _debugPanel;
        
        #region Tab Callbacks
        
        protected override void OnSetup(TabController controller)
        {
            API = new TabAPI(this, (TabSettings) Settings);
        }

        protected override void OnSetupViews()
        {
            if (PPrefsAccessor.IsSupportedOnCurrentPlatform)
            {
                _mainView.Setup(this);

                Show_MainView();
            }
            else
            {
                if (API.TabSettings.DisableTabIfNotAvailable)
                {
                    _debugPanel.PanelVisibilityChanged += OnPanelVisibilityChangedOnce;
                    
                    return;
                }
                
                Show_NotAvailableMessage();
            }
            
            return;
            
            void OnPanelVisibilityChangedOnce(bool enable)
            {
                _debugPanel.Tabs.Remove(typeof(PlayerPrefsTab));
                
                _debugPanel.PanelVisibilityChanged -= OnPanelVisibilityChangedOnce;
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
            Destroy(_mainView.gameObject);
            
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
        
        [PublicAPI]
        public readonly struct TabAPI
        {
            internal readonly PlayerPrefsTab TabInstance;
            internal readonly TabSettings TabSettings;
            
            public bool Available => (bool) TabInstance && IsSupportedOnCurrentPlatform();
            
            public TabAPI(PlayerPrefsTab tab, TabSettings settings)
            {
                TabInstance = tab;
                TabSettings = settings;
            }
            
            [MethodImpl(256)]
            public bool IsSupportedOnCurrentPlatform()
            {
                return PPrefsAccessor.IsSupportedOnCurrentPlatform;
            }
        }
        
        [Serializable]
        public sealed class TabSettings : DebugTabSettings
        {
            [SerializeField] private bool _disableTabIfNotAvailable = true;
            [SerializeField] private bool _readOnly;
            
            [Space]
            [SerializeField] private bool _hideUnnecessaryPrefs = true;
            
            [ShowIf(ActionOnConditionFail.DontDraw, nameof(_hideUnnecessaryPrefs))]
            [SerializeField] private string[] _hiddenPlayerPrefs = new string[]
            {
                "[Uu]nity*",
                "Screenmanager*",
                "Addressables*",
                "ToolchainAutomaticallyInstallPackage",
                "__UNITY_PLAYERPREFS_VERSION__",
            };

            public bool DisableTabIfNotAvailable => _disableTabIfNotAvailable;
            public bool ReadOnly => _readOnly;
            
            public bool HideUnnecessaryPrefs => _hideUnnecessaryPrefs;
            public string[] HiddenPlayerPrefs => _hiddenPlayerPrefs;
        }
    }
}

public sealed partial class DebugTabsContainer
{
    private PlayerPrefsTab.TabAPI _playerPrefs;
    
    internal PlayerPrefsTab.TabAPI PlayerPrefs => !_playerPrefs.Available
        ? _playerPrefs = Tabs.Has<PlayerPrefsTab>()
            ? Tabs.Get<PlayerPrefsTab>().API
            : default
        : _playerPrefs;
}