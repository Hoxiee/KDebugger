using System;
using KDebugger.Systems.TabSystem;
using KDebugger.Tabs.Console;
using KDebugger.Tabs.Console.View.Console;
using KDebugger.Tabs.Console.View.Console.Log;
using KDebugger.Tabs.Console.View.StackTrace;
using UnityEngine;

namespace KDebugger.Tabs.Console
{
    public sealed class KTabConsoleControl : KTabControl
    {
        [SerializeField] private TabSettings _settings = new TabSettings();

        [Header("Views")]
        [SerializeField] private KConsole _console;
        [SerializeField] private KStackTraceViewer _stackTraceViewer;

        public TabSettings Settings => _settings;

        public override string Id => TabId;

        public const string TabId = "kdebugger.console";

        protected override void OnTabInit()
        {
            Debug.developerConsoleVisible = _settings.ShowDefaultUnityConsoleInBuild;
            
            CloseStackTraceViewer();
        }

        protected override void OnTabEnter()
        {
            _console.AdjustScrollRect();
        }

        protected override void OnTabExit()
        {
            CloseStackTraceViewer();
        }

        internal void OpenStackTraceViewer(KLogEntry logEntry)
        {
            _console.gameObject.SetActive(false);
            _stackTraceViewer.gameObject.SetActive(true);
            
            _stackTraceViewer.Setup(logEntry);
        }

        internal void CloseStackTraceViewer()
        {
            _console.gameObject.SetActive(true);
            _stackTraceViewer.gameObject.SetActive(false);
            
            _stackTraceViewer.Reset();
        }

        [Serializable]
        public sealed class TabSettings : KTabSettings
        {
            [SerializeField] private bool _syncWithUnityConsole;
            [Space]
            [SerializeField] private bool _showDefaultUnityConsoleInBuild;
            [SerializeField] private bool _richTextEnabled = true;
            [SerializeField] private bool _collapseEntriesByDefault = true;
            [SerializeField, Range(10, 9999)] private int _consoleEntries = 1000;

            public bool SyncWithUnityConsole => _syncWithUnityConsole;
            public bool ShowDefaultUnityConsoleInBuild => _showDefaultUnityConsoleInBuild;
            public bool RichTextEnabled => _richTextEnabled;
            public bool CollapseEntriesByDefault => _collapseEntriesByDefault;
            public int ConsoleEntries => _consoleEntries;
        }
    }
}

public static partial class KDebugTabExtension
{
    public static KTabConsoleControl GetConsole(this KDebug.KDebugPanelTabs _)
    {
        return KDebug.DebugPanel.TabController.GetTabControl<KTabConsoleControl>(KTabConsoleControl.TabId);
    }
}