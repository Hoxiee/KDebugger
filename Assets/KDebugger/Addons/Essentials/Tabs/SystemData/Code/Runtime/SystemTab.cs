using System;
using KDebugger.Plugins.TriInspector;
using KDebugger.Services.Tabs;
using KDebugger.Tabs;
using KDebugger.Tabs.SystemData.Main;
using UnityEngine;

// ReSharper disable once CheckNamespace
namespace KDebugger.Tabs
{
    [DeclareFoldoutGroup("Views", Expanded = true)]
    public sealed class SystemTab : DebugTab, IDebugTabSettings
    {
        public TabAPI API { get; private set; }
        public DebugTabSettings Settings { get; set; } = new TabSettings();
        
        [GroupNext("Views")]
        [SerializeField] private SystemTabMainView _mainView;
        [UnGroupNext]
        
        #region Tab Callbacks
        
        protected override void OnPreSetup(TabController controller)
        {
            API = new TabAPI(this, (TabSettings) Settings);
            
            _mainView.Setup(this);
        }
        
        protected override void OnSetup()
        {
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
        
        #region Public API
        
        // API can have any scope. It is desirable to specify private, so that it is possible to access the API
        // only through a layer in the form of an internal TabAPI class.

        
        
        #endregion
        
        public readonly struct TabAPI
        {
            internal readonly SystemTab TabInstance;
            internal readonly TabSettings TabSettings;
            
            public TabAPI(SystemTab tab, TabSettings settings)
            {
                TabInstance = tab;
                TabSettings = settings;
            }
            
            // API methods here.
        }
        
        [Serializable]
        public sealed class TabSettings : DebugTabSettings
        {
            [SerializeField] private int _defaultSortOrder = 1000;
            [SerializeField] private DefaultInfoBlocks _infoBlocks = (DefaultInfoBlocks) int.MaxValue;
            
            [Header("Pinned")]
            [LabelText("Strict")]
            [SerializeField] private bool _pinnedStrict = true;
            
            [Space]
            [LabelText("Change Alpha")]
            [SerializeField] private bool _pinnedChangeAlpha;
            
            [LabelText("Unlocked Alpha")]
            [ShowIf(nameof(_pinnedChangeAlpha))]
            [SerializeField, Range(0, 255)] private float _pinnedUnlockedAlpha;
            
            [LabelText("Locked Alpha")]
            [ShowIf(nameof(_pinnedChangeAlpha))]
            [SerializeField, Range(0, 255)] private float _pinnedLockedAlpha;
            
            public int DefaultSortOrder => _defaultSortOrder;
            public DefaultInfoBlocks InfoBlocks => _infoBlocks;
            
            public bool PinnedStrict => _pinnedStrict;
            public bool PinnedChangeAlpha => _pinnedChangeAlpha;
            public float PinnedUnlockedAlpha => _pinnedUnlockedAlpha;
            public float PinnedLockedAlpha => _pinnedLockedAlpha;
            
            [Flags]
            public enum DefaultInfoBlocks
            {
                None = 0,
                Counters = 1,
                Runtime = 1 << 1,
                Profiling = 1 << 2,
                SystemAndHardware = 1 << 3,
                Features = 1 << 4,
            }
        }
    }
}

public sealed partial class DebugToolsContainer
{
    private SystemTab.TabAPI _systemData;
    
    public SystemTab.TabAPI SystemData => !_systemData.TabInstance
        ? _systemData = DebugPanel.Tabs.Has<SystemTab>()
            ? DebugPanel.Tabs.Get<SystemTab>().API
            : default
        : _systemData;
}