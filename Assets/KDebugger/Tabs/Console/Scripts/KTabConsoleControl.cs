using System;
using Kato.KDebugger.Runtime;
using Kato.KDebugger.Runtime.DebugPanel.TabSystem;
using UnityEngine;

namespace Kato.KDebugger.Tabs.Console
{
    public sealed class KTabConsoleControl : KTabControl
    {
        [field: SerializeField]
        public TabSettings Settings { get; private set; } = new TabSettings();

        [Header("Containers")]
        [SerializeField] private KConsole _console;
        [SerializeField] private KStackTraceViewer _stackTraceViewer;

        public const string TabId = "kdebugger.console";

        public override string Id => TabId;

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
        public class TabSettings
        {
            [field: SerializeField]
            public bool RichTextEnabled { get; private set; } = true;

            [field: SerializeField]
            public bool CollapseEntriesByDefault { get; private set; } = true;

            [field: SerializeField, Range(10, 9999)] 
            public int ConsoleEntries { get; private set; } = 1000;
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