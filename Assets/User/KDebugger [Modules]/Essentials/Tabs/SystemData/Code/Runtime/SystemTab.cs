using System;
using JetBrains.Annotations;
using KDebugger.Plugins.TriInspector;
using KDebugger.Services.Panel;
using KDebugger.Services.Tabs;
using KDebugger.Tabs;
using KDebugger.Tabs.SystemData.Block;
using KDebugger.Tabs.SystemData.Block.Contents.Base;
using KDebugger.Tabs.SystemData.Main;
using UnityEngine;

// ReSharper disable once CheckNamespace
namespace KDebugger.Tabs
{
    [DeclareFoldoutGroup("Views", Expanded = true)]
    [DeclareFoldoutGroup("Prefabs")]
    public sealed class SystemTab : DebugTab, IDebugTabSettings
    {
        public TabAPI API { get; private set; }
        public DebugTabSettings Settings { get; set; } = new TabSettings();
        
        [GroupNext("Views")]
        [SerializeField] private SystemTabMainView _mainView;

        [GroupNext("Prefabs")]
        [SerializeField] private LabelBlock _labelBlockPrefab;
        [SerializeField] private DebugDataBlock _dataBlockPrefab;
        [SerializeField] private DebugDataBlockOnScreen _dataBlockOnScreenPrefab;
        
        [Space]
        [SerializeField] private RectTransform _pinAreaPrefab;
        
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

        internal LabelBlock LabelBlockPrefab => _labelBlockPrefab;
        internal DebugDataBlock DataBlockPrefab => _dataBlockPrefab;
        internal DebugDataBlockOnScreen DataBlockOnScreenPrefab => _dataBlockOnScreenPrefab;

        internal (DebugDataBlock, T) CreateDataBlock<T>(string title, bool hideTitle = false,
            bool canAttachOnScreen = true, int sortIndex = -1, float refreshTime = -1)
            where T : DataBlockContentBase
        {
            return _mainView.CreateDataBlock<T>(title, hideTitle, canAttachOnScreen, sortIndex, refreshTime);
        }

        #endregion
        
        [PublicAPI]
        public readonly struct TabAPI
        {
            internal readonly SystemTab TabInstance;
            internal readonly TabSettings TabSettings;
            
            public bool Available => (bool) TabInstance;
            
            public TabAPI(SystemTab tab, TabSettings settings)
            {
                TabInstance = tab;
                TabSettings = settings;
            }
            
            // API methods here.
            
            public void AddLabel(string text, int sortIndex = -1)
            {
                TabInstance._mainView.AddLabel(text, sortIndex);
            }
            
            public void RemoveBlock(string blockName)
            {
                TabInstance._mainView.RemoveBlock(blockName);
            }
            
            public void ShowBlock(string blockName)
            {
                TabInstance._mainView.ShowBlock(blockName);
            }
            
            public void HideBlock(string blockName)
            {
                TabInstance._mainView.HideBlock(blockName);
            }
            
            public void RefreshBlockManual(string blockName)
            {
                TabInstance._mainView.Refresh(blockName);
            }
            
            public void RefreshAllBlocks()
            {
               TabInstance._mainView.Refresh();
            }
        }
        
        [Serializable]
        public sealed class TabSettings : DebugTabSettings
        {
            [SerializeField] private int _defaultSortIndex = 1000;
            [SerializeField] private BuiltInInfoBlocks _infoBlocks = (BuiltInInfoBlocks) int.MaxValue;
            
            [Header("Pinned")]
            [LabelText("Strict")]
            [SerializeField] private bool _pinnedStrict = true;
            
            [Space]
            [LabelText("Change Alpha")]
            [SerializeField] private bool _pinnedChangeAlpha = true;
            
            [LabelText("Unlocked Alpha")]
            [ShowIf(nameof(_pinnedChangeAlpha))]
            [SerializeField, Range(0, 255)] private float _pinnedUnlockedAlpha = 255;
            
            [LabelText("Locked Alpha")]
            [ShowIf(nameof(_pinnedChangeAlpha))]
            [SerializeField, Range(0, 255)] private float _pinnedLockedAlpha = 100;
            
            public int DefaultSortIndex => _defaultSortIndex;
            public BuiltInInfoBlocks InfoBlocks => _infoBlocks;
            
            public bool PinnedStrict => _pinnedStrict;
            public bool PinnedChangeAlpha => _pinnedChangeAlpha;
            public float PinnedUnlockedAlpha => _pinnedUnlockedAlpha;
            public float PinnedLockedAlpha => _pinnedLockedAlpha;
            
            [Flags]
            public enum BuiltInInfoBlocks
            {
                None = 0,
                Runtime = 1,
                Profiling = 1 << 1,
                SystemAndHardware = 1 << 2,
                Features = 1 << 3,
            }
        }
    }
}

public sealed partial class DebugTabsContainer
{
    private SystemTab.TabAPI _system;
    
    public SystemTab.TabAPI System => !_system.Available
        ? _system = Tabs.Has<SystemTab>()
            ? Tabs.Get<SystemTab>().API
            : default
        : _system;
}