using System;
using Kato.KDebugger.Runtime;
using Kato.KDebugger.Runtime.DebugPanel.TabSystem;
using UnityEngine;

namespace Kato.KDebugger.Tabs.Console
{
    public sealed class KTabConsoleControl : KTabControl
    {
        [SerializeField] private TabSettings _settings = new TabSettings();

        [Header("Containers")]
        [SerializeField] private KConsole _console;
        [SerializeField] private KStackTraceViewer _stackTraceViewer;

        public TabSettings Settings => _settings;

        public override string Id => TabId;

        public const string TabId = "kdebugger.console";

        private void Awake()
        {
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

        public void OpenStackTraceViewer(KLogEntry logEntry)
        {
            _console.gameObject.SetActive(false);
            _stackTraceViewer.gameObject.SetActive(true);
            
            _stackTraceViewer.Setup(logEntry);
        }

        public void CloseStackTraceViewer()
        {
            _console.gameObject.SetActive(true);
            _stackTraceViewer.gameObject.SetActive(false);
            
            _stackTraceViewer.Reset();
        }

        [Serializable]
        public sealed class TabSettings : KTabSettings
        {
            [SerializeField] private bool _richTextEnabled = true;
            [SerializeField] private bool _collapseEntriesByDefault = true;
            [SerializeField, Range(10, 9999)] private int _consoleEntries = 1000;
            
            public bool RichTextEnabled => _richTextEnabled;
            public bool CollapseEntriesByDefault => _collapseEntriesByDefault;
            public int ConsoleEntries => _consoleEntries;
        }
    }

    public static partial class KDebugTabExtension
    {
        public static KTabConsoleControl GetConsole(this KDebug.KDebugPanelTabs _)
        {
            return KDebug.GetTabControl<KTabConsoleControl>(KTabConsoleControl.TabId);
        }
    }
}