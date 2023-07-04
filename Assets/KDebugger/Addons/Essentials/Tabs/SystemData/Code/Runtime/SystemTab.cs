using System;
using KDebugger.Plugins.TriInspector;
using KDebugger.Services.Panel;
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
        
        [GroupNext("Views")]
        [SerializeField] private SystemTabMainView _mainView;
        
        public DebugTabSettings Settings { get; set; } = new TabSettings();
        
        protected override void OnSetup(TabController controller)
        {
            API = new TabAPI(this);
            
            _mainView.Setup();
        }
        
        protected override void OnDispose()
        {
            _mainView.Dispose();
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
        
        public readonly struct TabAPI
        {
            private readonly SystemTab _tab;
        
            public TabAPI(SystemTab tab)
            {
                _tab = tab;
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
    private SystemTab.TabAPI _system;
    
    public SystemTab.TabAPI System => _system.Equals(default)
        ? _system = KDebug.Services.Resolve<IDebugPanel>().Tabs.Get<SystemTab>().API
        : _system = new SystemTab.TabAPI();
}