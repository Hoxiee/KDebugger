using System.Linq;
using KDebugger.Packages.Essentials.Tabs.Console.View.Console.Log;
using KDebugger.Plugins.VirtualList;
using KDebugger.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Packages.Essentials.Tabs.Console.View.Console
{
    [DisallowMultipleComponent]
    internal sealed class KConsole : MonoBehaviour
    {
        [Header("Components")]
        [SerializeField] private VirtualVerticalList _virtualLayout;
        [SerializeField] private ScrollRect _scrollRect;

        [Header("Toolbar")]
        [SerializeField] private Button _clearButton;
        [SerializeField] private Toggle _collapseToggle;
        [SerializeField] private TMP_InputField _searchInput;

        [Header("Toolbar Filtration")]
        [SerializeField] private Toggle _logInfoToggle;
        [SerializeField] private TextMeshProUGUI _logInfoToggleText;
        [Space]
        [SerializeField] private Toggle _logWarnToggle;
        [SerializeField] private TextMeshProUGUI _logWarnToggleText;
        [Space]
        [SerializeField] private Toggle _logErrorToggle;
        [SerializeField] private TextMeshProUGUI _logErrorToggleText;
        
        private KTabConsoleControl _consoleTabControl;
        private CircularBuffer<KLogEntry> _allLogEntries;
        private CircularBuffer<KLogEntry> _visibleLogEntries;

        private KLogEntry _prevEntry;

        internal int InfoCount { get; private set; } = 0;
        internal int WarnCount { get; private set; } = 0;
        internal int ErrorCount { get; private set; } = 0;

        private void Awake()
        {
            _consoleTabControl = GetComponentInParent<KTabConsoleControl>();
            
            _allLogEntries = new CircularBuffer<KLogEntry>(_consoleTabControl.Settings.ConsoleEntries);
            _visibleLogEntries = new CircularBuffer<KLogEntry>(_consoleTabControl.Settings.ConsoleEntries);

            _collapseToggle.isOn = _consoleTabControl.Settings.CollapseEntriesByDefault;

            _clearButton.onClick.AddListener(Clear);
            _collapseToggle.onValueChanged.AddListener(Refresh);
            _searchInput.onValueChanged.AddListener(Refresh);

            _logInfoToggle.onValueChanged.AddListener(Refresh);
            _logWarnToggle.onValueChanged.AddListener(Refresh);
            _logErrorToggle.onValueChanged.AddListener(Refresh);

            Application.logMessageReceived += AddLog;
        }

        private void OnDestroy()
        {
            Application.logMessageReceived -= AddLog;
        }

        internal void Clear()
        {
            ClearVisibleLogs();

            _allLogEntries.Clear();

            AdjustScrollRect(1);
            
            Refresh();
            RefreshLogCounters();

            if (KDebug.Tabs.GetConsole().Settings.SyncWithUnityConsole)
            {
                Debug.ClearDeveloperConsole();
            }
        }

        internal void AdjustScrollRect(float value = 0)
        {
            value = value <= 0 ? 0 : 1;
            
            _scrollRect.verticalNormalizedPosition = value;
            
            _virtualLayout.Invalidate();
        }

        private void AddLog(string condition, string stacktrace, LogType type)
        {
            var log = new KLogEntry(type, condition, stacktrace);

            _allLogEntries.PushBack(log);

            AddLogIfCategoryEnabled(log);

            var source = new SimpleSource<KLogEntry, KLogItem>(_visibleLogEntries.ToArray());
            _virtualLayout.SetSource(source);

            RefreshLogCounters();
            
            if (_virtualLayout.EndIndex == source.Count)
            {
                AdjustScrollRect();
            }
        }

        private void AddLogIfCategoryEnabled(KLogEntry log)
        {
            switch (log.LogType)
            {
                case LogType.Log when _logInfoToggle.isOn:
                case LogType.Warning when _logWarnToggle.isOn:
                case LogType.Assert when _logErrorToggle.isOn:
                case LogType.Exception when _logErrorToggle.isOn:
                case LogType.Error when _logErrorToggle.isOn:
                {
                    AddNewOrAdjustCountLog(log);

                    break;
                }
            }

            AdjustLogCounter(log.LogType, 1);
        }

        private void AddNewOrAdjustCountLog(KLogEntry log)
        {
            var prevLog = _visibleLogEntries.Size > 0 ? _visibleLogEntries.Back() : null;

            if (_collapseToggle.isOn && prevLog != null &&
                log.LogType == prevLog.LogType &&
                log.Message == prevLog.Message &&
                log.StackTrace == prevLog.StackTrace)
            {
                prevLog.Increase();

                return;
            }

            _visibleLogEntries.PushBack(log);
        }

        private void AdjustLogCounter(LogType type, int amount)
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

        private void RefreshLogCounters()
        {
            _logInfoToggleText.SetText(InfoCount.ToString());
            _logWarnToggleText.SetText(WarnCount.ToString());
            _logErrorToggleText.SetText(ErrorCount.ToString());
        }

        private void Refresh()
        {
            ClearVisibleLogs();

            foreach (var log in string.IsNullOrEmpty(_searchInput.text)
                ? _allLogEntries
                : _allLogEntries.Where(t => t.Message.ToLower().Contains(_searchInput.text.ToLower())))
            {
                log.Reset();

                AddLogIfCategoryEnabled(log);
            }

            _virtualLayout.SetSource(new SimpleSource<KLogEntry, KLogItem>(_visibleLogEntries.ToArray()));
        }

        private void Refresh(bool arg) => Refresh();
        private void Refresh(string arg) => Refresh();

        private void ClearVisibleLogs()
        {
            InfoCount = 0;
            WarnCount = 0;
            ErrorCount = 0;

            _visibleLogEntries.Clear(); 
            _virtualLayout.Clear();
        }
    }
}