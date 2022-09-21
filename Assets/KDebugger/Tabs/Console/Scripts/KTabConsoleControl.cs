using System;
using Kato.KDebugger.Runtime;
using Kato.KDebugger.Runtime.DebugPanel.TabSystem;
using UnityEngine;

namespace Kato.KDebugger.Tabs.Console
{
    public sealed class KTabConsoleControl : KTabControl
    {
        [SerializeField] private RectTransform _logContainer;

        private KLogItem _logItemPrefab;

        public const string TabId = "kdebugger.console";

        public override string Id => TabId;

        private void Awake()
        {
            Application.logMessageReceived += LogMessageReceived;
        }

        private void OnDestroy()
        {
            Application.logMessageReceived -= LogMessageReceived;
        }

        public void AddLogEntry(LogType type, string message, string stackTrace)
        {
            _logItemPrefab ??= Resources.Load<KLogItem>(KTabConsoleConst.LogItemPath);

            var logItem = Instantiate(_logItemPrefab, _logContainer, false);
            var logEntry = new KLogEntry(type, message, stackTrace);

            logItem.Setup(logEntry);
        }

        public void RemoveAllLogEntries()
        {
            foreach (var logItem in _logContainer.GetComponentsInChildren<KLogItem>())
            {
                Destroy(logItem);
            }
        }

        private void LogMessageReceived(string condition, string stacktrace, LogType type)
        {
            AddLogEntry(type, condition, stacktrace);
        }
    }

    public static partial class KDebugTabExtension
    {
        public static KTabConsoleControl Console(this KDebug debug)
        {
            return debug.GetTabControl<KTabConsoleControl>(KTabConsoleControl.TabId);
        }
    }
}