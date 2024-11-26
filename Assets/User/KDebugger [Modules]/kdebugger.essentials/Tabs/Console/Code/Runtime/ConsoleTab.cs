using System;
using System.IO;
using JetBrains.Annotations;
using KDebugger.Core;
using KDebugger.Services.Panel;
using KDebugger.Services.Panel.Tabs;
using KDebugger.Tabs;
using KDebugger.Tabs.Console.Components;
using KDebugger.Tabs.Console.Views.Main;
using KDebugger.Tabs.Console.Views.Main.Log;
using KDebugger.Tabs.Console.Views.StackTrace;
using NiGames.Essentials;
using UnityEngine;

// ReSharper disable once CheckNamespace
namespace KDebugger.Tabs
{
    public sealed class ConsoleTab : DebugTab, IDebugTabSettings
    {
        public const string RESOURCES_ROOT = "KDebugger/Modules/kdebugger.essentials/Tabs/Console";
        
        public override string ModuleName => "kdebugger.essentials";
        
        public TabAPI API { get; private set; }
        public DebugTabSettings Settings { get; set; } = new TabSettings();
        
        [Title("Views")]
        [SerializeField] private ConsoleTabMainView _mainView;
        [SerializeField] private ConsoleTabStackTraceView _stackTraceView;

        [Title("Prefabs")]
        [SerializeField] private RectTransform _tabButtonIndicator;
        
        [Resolve] private IDebugPanel _debugPanel;

        private TabButtonIndicator _indicator;
        
        #region Tab Callbacks
        
        protected override void OnSetup(TabController controller)
        {
            API = new TabAPI(this, (TabSettings) Settings);
            
            Debug.developerConsoleVisible = API.TabSettings.EnableUnityConsoleInBuild;

            if (API.TabSettings.ShowLogIndicatorOnTabButton)
            {
                _indicator = AttachedButton.CreateContent(_tabButtonIndicator).GetComponent<TabButtonIndicator>();
            }
        }

        protected override void OnSetupViews()
        {
            _mainView.Setup(this);
            _stackTraceView.Setup(this);
            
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

        internal TabButtonIndicator Indicator => _indicator;
        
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
        
        [PublicAPI]
        public readonly struct TabAPI
        {
            internal readonly ConsoleTab TabInstance;
            internal readonly TabSettings TabSettings;
            
            public bool Available => (bool) TabInstance;
            
            internal TabAPI(ConsoleTab tab, TabSettings settings)
            {
                TabInstance = tab;
                TabSettings = settings;
            }
            
            // API methods here.
            
            
        }
        
        [Serializable]
        public sealed class TabSettings : DebugTabSettings 
        {
            [Tooltip("If active, clearing the console in KDebugger clears the console in Unity Editor")]
            [SerializeField] private bool _syncCleanupWithUnityConsole;
            
            [Tooltip("Enables or disables the built-in unity console in the build.")]
            [SerializeField] private bool _enableUnityConsoleInBuild;

            [Tooltip("Enabled or disables additional line for the stacktrace log.")]
            [SerializeField] private bool _enableTwoLogLines;
            
            [SerializeField, Range(10, 9999)] private int _consoleEntries = 1000;
            
            [Header("Visual")]
            [SerializeField] private bool _richTextEnabled = true;
            [SerializeField] private bool _collapseEntries = true;
            [SerializeField] private bool _showLogIndicatorOnTabButton = true;
            
            [Header("StackTrace")]
            [SerializeField, Range(100, 500)] private int _visibleMessageLength = 200;
            
            [Header("StackTrace - Icons")]
            [Tooltip("Leave empty if you want default icons.")]
            [SerializeField] private Sprite _infoIcon;
            
            [Tooltip("Leave empty if you want default icons.")]
            [SerializeField] private Sprite _warnIcon;
            
            [Tooltip("Leave empty if you want default icons.")]
            [SerializeField] private Sprite _errorIcon;
            
            public bool SyncCleanupWithUnityConsole => _syncCleanupWithUnityConsole;
            public bool EnableTwoLogLines => _enableTwoLogLines;
            public bool EnableUnityConsoleInBuild => _enableUnityConsoleInBuild;
            public bool ShowLogIndicatorOnTabButton => _showLogIndicatorOnTabButton;

            public int ConsoleEntries => _consoleEntries;
            
            public bool RichTextEnabled => _richTextEnabled;
            public bool CollapseEntries => _collapseEntries;
            
            public int VisibleMessageLength => _visibleMessageLength;

            public Sprite InfoIcon => _infoIcon ? _infoIcon : _infoIcon = 
                Resources.Load<Sprite>(Path.Combine(RESOURCES_ROOT, "console.infoicon"));
            
            public Sprite WarnIcon => _warnIcon ? _warnIcon : _warnIcon = 
                Resources.Load<Sprite>(Path.Combine(RESOURCES_ROOT, "console.warnicon"));
            
            public Sprite ErrorIcon => _errorIcon ? _errorIcon : _errorIcon = 
                Resources.Load<Sprite>(Path.Combine(RESOURCES_ROOT, "console.erroricon"));
        }
    }
}

// Adds a tab to a shared container for access via `KDebug.Tabs`
public sealed partial class DebugTabsContainer
{
    private ConsoleTab.TabAPI _console;
    
    public ConsoleTab.TabAPI Console => !_console.Available
        ? _console = Tabs.Has<ConsoleTab>()
            ? Tabs.Get<ConsoleTab>().API
            : default
        : _console;
}