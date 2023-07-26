using System;
using KDebugger.Core.ServiceLocator;
using KDebugger.Plugins.TriInspector;
using KDebugger.Services.Panel;
using KDebugger.Services.Tabs;
using KDebugger.Tabs;
using KDebugger.Tabs.Console.Main;
using KDebugger.Tabs.Console.Main.Log;
using KDebugger.Tabs.Console.StackTrace;
using UnityEngine;

// ReSharper disable once CheckNamespace
namespace KDebugger.Tabs
{
    [DeclareFoldoutGroup("Views", Expanded = true)]
    public sealed class ConsoleTab : DebugTab, IDebugTabSettings
    {
        public TabAPI API { get; private set; }
        public DebugTabSettings Settings { get; set; } = new TabSettings();
        
        [GroupNext("Views")]
        [SerializeField] private ConsoleTabMainView _mainView;
        [SerializeField] private ConsoleTabStackTraceView _stackTraceView;
        [UnGroupNext]
        
        [Resolve(GetFrom.Parent)] private IDebugPanel _debugPanel;
        
        #region Tab Callbacks
        
        protected override void OnPreSetup(TabController controller)
        {
            API = new TabAPI(this, (TabSettings) Settings);
            
            _mainView.Setup(this);
            _stackTraceView.Setup(this);
        }
        
        protected override void OnSetup()
        {
            Debug.developerConsoleVisible = API.TabSettings.EnableUnityConsoleInBuild;
            
            CloseStackTraceViewer();
        }
        
        protected override void OnDispose()
        {
        }
        
        internal override void OnTabEnter()
        {
            _mainView.AdjustScrollRect();
        }
        
        internal override void OnTabExit()
        {
            CloseStackTraceViewer();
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
        
        internal void OpenStackTraceViewer(LogEntry entry)
        {
            _debugPanel.AddEscapeLocker(_stackTraceView.gameObject, () => true, CloseStackTraceViewer);
            
            _mainView.gameObject.SetActive(false);
            _stackTraceView.gameObject.SetActive(true);
            
            _stackTraceView.SetEntry(entry);
        }
        
        internal void CloseStackTraceViewer()
        {
            _mainView.gameObject.SetActive(true);
            _stackTraceView.gameObject.SetActive(false);
            
            _stackTraceView.Reset();
        }
        
        #endregion
        
        #region Public API
        
        // API can have any scope. It is desirable to specify private, so that it is possible to access the API
        // only through a layer in the form of an internal TabAPI class.

        
        
        #endregion
        
        public readonly struct TabAPI
        {
            internal readonly ConsoleTab TabInstance;
            internal readonly TabSettings TabSettings;
            
            public TabAPI(ConsoleTab tab, TabSettings settings)
            {
                TabInstance = tab;
                TabSettings = settings;
            }
            
            // API methods here.
            
            
        }
        
        [DeclareFoldoutGroup("Icons")]
        [Serializable]
        public sealed class TabSettings : DebugTabSettings 
        {
            [Header("Console")]
            [SerializeField] private bool _syncWithUnityConsole;
            [SerializeField] private bool _enableUnityConsoleInBuild;
            
            [Space]
            [SerializeField] private bool _richTextEnabled = true;
            [SerializeField] private bool _collapseEntriesByDefault = true;
            
            [Space]
            [SerializeField, Range(10, 9999)] private int _consoleEntries = 1000;
            
            [Header("StackTrace")]
            [SerializeField, Range(100, 500)] private int _visibleMessageLength = 200;
            
            [GroupNext("Icons")]
            [SerializeField] private Sprite _infoIcon;
            [SerializeField] private Sprite _warnIcon;
            [SerializeField] private Sprite _errorIcon;
            [UnGroupNext]
            
            public bool SyncWithUnityConsole => _syncWithUnityConsole;
            public bool EnableUnityConsoleInBuild => _enableUnityConsoleInBuild;
            
            public bool RichTextEnabled => _richTextEnabled;
            public bool CollapseEntriesByDefault => _collapseEntriesByDefault;
            
            public int ConsoleEntries => _consoleEntries;

            public int VisibleMessageLength => _visibleMessageLength;

            public Sprite InfoIcon => _infoIcon;
            public Sprite WarnIcon => _warnIcon;
            public Sprite ErrorIcon => _errorIcon;
        }
    }
}

public sealed partial class DebugToolsContainer
{
    private ConsoleTab.TabAPI _console;
    
    public ConsoleTab.TabAPI Console => !_console.TabInstance
        ? _console = DebugPanel.Tabs.Has<ConsoleTab>()
            ? DebugPanel.Tabs.Get<ConsoleTab>().API
            : default
        : _console;
}