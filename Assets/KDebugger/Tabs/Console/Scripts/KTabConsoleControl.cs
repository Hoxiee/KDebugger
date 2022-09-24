using System;
using System.Linq;
using Kato.KDebugger.Runtime;
using Kato.KDebugger.Runtime.DebugPanel.TabSystem;
using Kato.KDebugger.Runtime.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VirtualList;

namespace Kato.KDebugger.Tabs.Console
{
    public sealed class KTabConsoleControl : KTabControl
    {
        [field: SerializeField]
        public TabSettings Settings { get; private set; } = new TabSettings();

        [Header("Components")]
        [SerializeField] private VirtualVerticalList _virtualLayout;

        [Header("Components - Toolbar")]
        [SerializeField] private Button _clearButton;
        [SerializeField] private Toggle _collapseToggle;
        [SerializeField] private TMP_InputField _searchInput;
        
        [Header("Components - Toolbar Log Filtration Toggles")]
        [SerializeField] private Toggle _logInfoToggle;
        [SerializeField] private TextMeshProUGUI _logInfoToggleText;
        [Space]
        [SerializeField] private Toggle _logWarnToggle;
        [SerializeField] private TextMeshProUGUI _logWarnToggleText;
        [Space]
        [SerializeField] private Toggle _logErrorToggle;
        [SerializeField] private TextMeshProUGUI _logErrorToggleText;

        private KLogEntry _prevEntry;
        private CircularBuffer<KLogEntry> _allLogEntries;
        private CircularBuffer<KLogEntry> _visibleLogEntries;

        public int InfoCount { get; private set; } = 0;
        public int WarnCount { get; private set; } = 0;
        public int ErrorCount { get; private set; } = 0;

        public const string TabId = "kdebugger.console";

        public override string Id => TabId;

        private void Awake()
        {
            _allLogEntries = new CircularBuffer<KLogEntry>(Settings.ConsoleEntries);
            _visibleLogEntries = new CircularBuffer<KLogEntry>(Settings.ConsoleEntries);

            _collapseToggle.isOn = Settings.CollapseEntriesByDefault;

            _clearButton.onClick.AddListener(Clear);
            _collapseToggle.onValueChanged.AddListener(FullRefresh);
            _searchInput.onValueChanged.AddListener(FullRefresh);

            _logInfoToggle.onValueChanged.AddListener(FullRefresh);
            _logWarnToggle.onValueChanged.AddListener(FullRefresh);
            _logErrorToggle.onValueChanged.AddListener(FullRefresh);

            Application.logMessageReceived += LogMessageReceived;
        }

        private void OnDestroy()
        {
            Application.logMessageReceived -= LogMessageReceived;
        }

        public void Clear()
        {
            ClearVisibleLogs();

            _allLogEntries.Clear();

            Refresh();
        }

        private void ClearVisibleLogs(bool clearLayout = true)
        {
            InfoCount = 0;
            WarnCount = 0;
            ErrorCount = 0;

            _visibleLogEntries.Clear();
            
            if (clearLayout) _virtualLayout.Clear();
        }

        private void AddLogEntry(LogType type, string message, string stackTrace)
        {
            var log = new KLogEntry(type, message, stackTrace);

            _allLogEntries.PushBack(log);

            AddLogEntryIfCategoryEnabled(log);

            _virtualLayout.SetSource(new SimpleSource<KLogEntry, KLogItem>(_visibleLogEntries.ToArray()));

            Refresh();
        }
        
        private void AddLogEntryIfCategoryEnabled(KLogEntry log)
        {
            switch (log.LogType)
            {
                case LogType.Log when _logInfoToggle.isOn:
                case LogType.Warning when _logWarnToggle.isOn:
                case LogType.Assert or LogType.Exception or LogType.Error when _logErrorToggle.isOn:
                {
                    AdjustCountOrAddNewLog(log);

                    break;
                }
            }
            
            AdjustLogsCounter(log.LogType, 1);
        }
        
        private void AdjustCountOrAddNewLog(KLogEntry log)
        {
            var prevLog = _visibleLogEntries.Size > 0 ? _visibleLogEntries.Back() : default;

            if (_collapseToggle.isOn && 
                prevLog != null &&
                log.LogType == prevLog.LogType && 
                log.Message == prevLog.Message && 
                log.StackTrace == prevLog.StackTrace)
            {
                prevLog.Increase();

                return;
            }

            _visibleLogEntries.PushBack(log);
        }

        private void AdjustLogsCounter(LogType type, int amount)
        {
            switch (type)
            {
                case LogType.Assert:
                case LogType.Exception:
                case LogType.Error:
                    ErrorCount += amount;
                    break;
                case LogType.Warning:
                    WarnCount += amount;
                    break;
                case LogType.Log:
                    InfoCount += amount;
                    break;
            }
        }

        private void FullRefresh()
        {
            ClearVisibleLogs();

            foreach (var log in string.IsNullOrEmpty(_searchInput.text) 
                ? _allLogEntries 
                : _allLogEntries.Where(t => t.Message.ToLower().Contains(_searchInput.text.ToLower())))
            {
                log.Reset();
                
                AddLogEntryIfCategoryEnabled(log);
            }

            _virtualLayout.SetSource(new SimpleSource<KLogEntry, KLogItem>(_visibleLogEntries.ToArray()));
        }

        private void FullRefresh(bool arg) => FullRefresh();
        private void FullRefresh(string arg) => FullRefresh();

        private void Refresh()
        {
            _logInfoToggleText.SetText(InfoCount.ToString());
            _logWarnToggleText.SetText(WarnCount.ToString());
            _logErrorToggleText.SetText(ErrorCount.ToString());
        }

        private void LogMessageReceived(string condition, string stacktrace, LogType type)
        {
            AddLogEntry(type, condition, stacktrace);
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
        public static KTabConsoleControl GetConsole(this KDebug debug)
        {
            return debug.GetTabControl<KTabConsoleControl>(KTabConsoleControl.TabId);
        }
    }
}