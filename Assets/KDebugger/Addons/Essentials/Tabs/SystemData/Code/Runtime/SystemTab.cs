using System;
using KDebugger.Addons.Essentials.Tabs.SystemData.Views.Main;
using KDebugger.Plugins.TriInspector;
using KDebugger.Services.Tabs;
using UnityEngine;

namespace KDebugger.Addons.Essentials.Tabs.SystemData
{
    [DeclareFoldoutGroup("Views", Expanded = true)]
    public sealed class SystemTab : DebugTab, IDebugTabSettings
    {
        [GroupNext("Views")]
        [SerializeField] private SystemTabMainView _mainView;
        
        public DebugTabSettings Settings { get; set; } = new TabSettings();
        
        protected override void OnSetup(TabController controller)
        {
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