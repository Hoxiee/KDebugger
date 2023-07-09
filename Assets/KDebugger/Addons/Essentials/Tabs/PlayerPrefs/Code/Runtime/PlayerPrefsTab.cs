using System;
using KDebugger.Plugins.TriInspector;
using KDebugger.Services.Tabs;
using KDebugger.Tabs;
using KDebugger.Tabs.PlayerPrefs.Main;
using UnityEngine;

// ReSharper disable once CheckNamespace
namespace KDebugger.Tabs
{
    [DeclareFoldoutGroup("Views", Expanded = true)]
    public sealed class PlayerPrefsTab : DebugTab, IDebugTabSettings
    {
        public TabAPI API { get; private set; }
        public DebugTabSettings Settings { get; set; } = new TabSettings();
        
        [GroupNext("Views")]
        [SerializeField] private PlayerPrefsTabMainView _mainView;
        [UnGroupNext]
    
        #region Tab Callbacks
        
        protected override void OnSetup(TabController controller)
        {
            API = new TabAPI(this, (TabSettings) Settings);
            
            
        }
        
        protected override void OnDispose()
        {
        }
        
        internal override void OnTabEnter()
        {
        }
        
        internal override void OnTabExit()
        {
        }
        
        internal override void OnTabReload()
        {
        }
        
        #endregion

        #region Internal API

        // API used inside the module by other elements of this module,
        // it is recommended to mark all methods in this block with the access modifier internal.
        
        

        #endregion
        
        #region Public API
        
        // API can have any scope. It is desirable to specify private, so that it is possible to access the API
        // only through a layer in the form of an internal TabAPI class.
        
        
        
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
                
            // API methods here.
        }
        
        [Serializable]
        public sealed class TabSettings : DebugTabSettings
        {
            [SerializeField] private bool _canEditPrefs = true;
            
            [Space]
            [SerializeField] private bool _hideUnnecessaryPrefs = true;
            
            [ShowIf(nameof(_hideUnnecessaryPrefs))]
            [SerializeField] private string[] _hiddenPlayerPrefs = Array.Empty<string>();

            public bool CanEditPrefs => _canEditPrefs;
            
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