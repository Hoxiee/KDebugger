using System;
using JetBrains.Annotations;
using KDebugger.Plugins.TriInspector;
using KDebugger.Services.Panel;
using KDebugger.Services.Tabs;
using KDebugger.Tabs;
using KDebugger.Tabs.SystemData.Blocks.Base;
using KDebugger.Tabs.SystemData.Main;
using UnityEngine;

// ReSharper disable once CheckNamespace
namespace KDebugger.Tabs
{
    [DeclareFoldoutGroup("Views", Expanded = true)]
    [DeclareFoldoutGroup("Other")]
    public sealed class SystemTab : DebugTab, IDebugTabSettings
    {
        public TabAPI API { get; private set; }
        public DebugTabSettings Settings { get; set; } = new TabSettings();
        
        [GroupNext("Views")]
        [SerializeField] private SystemTabMainView _mainView;
        
        [GroupNext("Other")]
        [SerializeField]private RectTransform _pinAreaPrefab;
        
        [UnGroupNext]
        
        #region Tab Callbacks
        
        protected override void OnPreSetup(TabController controller)
        {
            API = new TabAPI(this, (TabSettings) Settings);
        }
        
        protected override void OnSetup()
        {
            _mainView.Setup(this);
            
            PinArea = Instantiate(_pinAreaPrefab, KDebug.Services.Resolve<IDebugPanel>().InGameContainer.RectTransform);
        }
        
        protected override void OnDispose()
        {
            Destroy(PinArea.gameObject);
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
        
        internal RectTransform PinArea { get; private set; }
        
        internal T CreateDataBlock<T>(string title, bool hideTitle = false, int sortIndex = -1, float refreshTime = -1)
            where T : DebugDataBlock
        {
            return _mainView.CreateDataBlock<T>(title, hideTitle, sortIndex, refreshTime);
        }
        
        #endregion
        
        [PublicAPI]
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
            
            [PublicAPI]
            public void AddLabel(string text, int sortIndex = -1)
            {
                TabInstance._mainView.AddLabel(text, sortIndex);
            }

            [PublicAPI]
            public void RemoveBlock(string blockName)
            {
                TabInstance._mainView.RemoveBlock(blockName);
            }

            [PublicAPI]
            public void ShowBlock(string blockName)
            {
                TabInstance._mainView.ShowBlock(blockName);
            }

            [PublicAPI]
            public void HideBlock(string blockName)
            {
                TabInstance._mainView.HideBlock(blockName);
            }

            // [PublicAPI]
            // public void RefreshBlockManual(string blockName)
            // {
            //     TabInstance._mainView.
            // }
            //
            // [PublicAPI]
            // public void RefreshAllBlocksManual()
            // {
            //     TabInstance._mainView.
            // }
        }
        
        [Serializable]
        public sealed class TabSettings : DebugTabSettings
        {
            [SerializeField] private int _defaultSortIndex = 1000;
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
            
            public int DefaultSortIndex => _defaultSortIndex;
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
            
            public static class BasicGroups
            {
                public const string COUNTERS = "Counters";
                public const string RUNTIME = "Runtime";
                public const string PROFILING = "Profiling";
                public const string SYSTEM_AND_HARDWARE = "System and Hardware";
                public const string FEATURES = "Features";
            }
        }
    }
}

public sealed partial class DebugToolsContainer
{
    private SystemTab.TabAPI _systemData;
    
    public SystemTab.TabAPI SystemData => !_systemData.TabInstance
        ? _systemData = Tabs.Has<SystemTab>()
            ? Tabs.Get<SystemTab>().API
            : default
        : _systemData;
}