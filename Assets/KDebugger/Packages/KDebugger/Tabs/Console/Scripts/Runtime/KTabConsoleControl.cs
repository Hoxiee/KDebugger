using System;
using KDebugger;
using KDebugger.Packages.KDebugger.Tabs.Console;
using KDebugger.Packages.KDebugger.Tabs.Console.View.Console;
using KDebugger.Packages.KDebugger.Tabs.Console.View.Console.Log;
using KDebugger.Packages.KDebugger.Tabs.Console.View.StackTrace;
using KDebugger.Systems.TabSystem;
using UnityEngine;

namespace KDebugger.Packages.KDebugger.Tabs.Console
{
    public sealed class KTabConsoleControl : KTabControl
    {
        [SerializeField] private TabSettings _settings = new TabSettings();

        [Header("Views")]
        [SerializeField] private KConsole _console;
        [SerializeField] private KStackTraceViewer _stackTraceViewer;

        public TabSettings Settings => _settings;

        public override string Id => TAB_ID;

        public const string TAB_ID = KDebugConst.TAB_PREFIX + "console";

        protected override void OnTabInit()
        {
            Debug.developerConsoleVisible = Settings.EnableUnityConsoleInBuild;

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
            [SerializeField] private bool _enableUnityConsoleInBuild;
            [SerializeField] private bool _richTextEnabled = true;
            [SerializeField] private bool _collapseEntriesByDefault = true;
            [SerializeField, Range(10, 9999)] private int _consoleEntries = 1000;

            public bool SyncWithUnityConsole => _syncWithUnityConsole;
            public bool EnableUnityConsoleInBuild => _enableUnityConsoleInBuild;
            public bool RichTextEnabled => _richTextEnabled;
            public bool CollapseEntriesByDefault => _collapseEntriesByDefault;
            public int ConsoleEntries => _consoleEntries;
        }
    }
}

public static class KTabConsoleControlExtension
{
    public static KTabConsoleControl GetConsole(this KDebug.KDebugPanelTabs _)
    {
        return KDebug.DebugPanel.TabController.GetTabControl<KTabConsoleControl>(KTabConsoleControl.TAB_ID);
    }
}