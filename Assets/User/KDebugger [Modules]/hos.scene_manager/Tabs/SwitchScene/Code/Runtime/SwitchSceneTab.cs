using System;
using JetBrains.Annotations;
using KDebugger.Core;
using KDebugger.Services.Panel.Tabs;
using KDebugger.Tabs;
using KDebugger.Tabs.SwitchScene.Views;
using NiGames.Essentials;
using UnityEngine;

// ReSharper disable once CheckNamespace
namespace KDebugger.Tabs
{
    public sealed class SwitchSceneTab : DebugTab, IDebugTabSettings
    {
        public const string RESOURCES_ROOT = "KDebugger/Modules/HosSceneManager/Tabs/SwitchScene";
        
        public override string ModuleName => "HosSceneManager";
                
        public TabAPI API { get; private set; }
        public DebugTabSettings Settings { get; set; } = new TabSettings();
        
        [Title("Views")]
        [SerializeField] private SwitchSceneTabMainView _mainView;
        
        #region Tab Callbacks
        
        // Callback for initial installation when not all components have been loaded yet.
        protected override void OnSetup(TabController controller)
        {
            API = new TabAPI(this, (TabSettings) Settings);
        }
        
        // Callback to initialize all views. Most components are already loaded by this time.
        protected override void OnSetupViews()
        {
            _mainView.Setup(this);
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
            _mainView.Refresh();
        }
        
        #endregion

        #region Private API

        // API for use within this class.
        
        

        #endregion
        
        #region Internal API
        
        // API used inside the module by other elements of this module,
        // it is recommended to mark all methods in this block with the access modifier internal.
        
        
        
        #endregion
        
        [PublicAPI]
        public readonly struct TabAPI
        {
            internal readonly SwitchSceneTab TabInstance;
            internal readonly TabSettings TabSettings;
            
            public bool Available => (bool) TabInstance;
            
            public TabAPI(SwitchSceneTab tab, TabSettings settings)
            {
                TabInstance = tab;
                TabSettings = settings;
            }
            
            // API methods here.
            
            
        }
        
        [Serializable]
        public sealed class TabSettings : DebugTabSettings 
        {
            // Settings here.
            
            
        }
    }
}

// Adds a tab to a shared container for access via `KDebug.Tabs`
public sealed partial class DebugTabsContainer
{
    private SwitchSceneTab.TabAPI _switchScene;
    
    public SwitchSceneTab.TabAPI SwitchScene => !_switchScene.Available
        ? _switchScene = Tabs.Has<SwitchSceneTab>()
            ? Tabs.Get<SwitchSceneTab>().API
            : default
        : _switchScene;
}