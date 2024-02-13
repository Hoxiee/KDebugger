using System;
using JetBrains.Annotations;
using KDebugger.Core;
using KDebugger.Services.Tabs;
using KDebugger.Tabs;
using KDebugger.Tabs.OneTest.Views;
using UnityEngine;

// ReSharper disable once CheckNamespace
namespace KDebugger.Tabs
{
    public sealed class OneTestTab : DebugTab, IDebugTabSettings
    {
        public TabAPI API { get; private set; }
        public DebugTabSettings Settings { get; set; } = new TabSettings();
        
        [Title("Views", DrawLine = true)]
        [SerializeField] private OneTestTabMainView _mainView;
        
        #region Tab Callbacks
        
        protected override void OnPreSetup(TabController controller)
        {
            API = new TabAPI(this, (TabSettings) Settings);
        }
        
        protected override void OnSetup()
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
            internal readonly OneTestTab TabInstance;
            internal readonly TabSettings TabSettings;
            
            public bool Available => (bool) TabInstance;
            
            public TabAPI(OneTestTab tab, TabSettings settings)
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

public sealed partial class DebugTabsContainer
{
    private OneTestTab.TabAPI _oneTest;
    
    public OneTestTab.TabAPI OneTest => !_oneTest.Available
        ? _oneTest = Tabs.Has<OneTestTab>()
            ? Tabs.Get<OneTestTab>().API
            : default
        : _oneTest;
}