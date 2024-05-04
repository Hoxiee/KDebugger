using System.Collections.Generic;
using System.Linq;
using KDebugger.Core;
using KDebugger.Plugins.ShizoGames.ShizoExtensions.Base;
using KDebugger.Plugins.UnityTweens2;
using KDebugger.Plugins.UnityTweens2.Core;
using KDebugger.Plugins.VirtualList;
using KDebugger.Services.Panel;
using KDebugger.Services.Panel.Tabs;
using KDebugger.Services.Styling.Binding;
using KDebugger.Tabs.Console.Views.Main.Log;
using KDebugger.Tabs.Utilities;
using KDebugger.Utilities;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Tabs.Console.Views.Main
{
    internal sealed class ConsoleTabMainView : DebugTabView<ConsoleTab>
    {
        [SerializeField] private VirtualVerticalList _virtualLayout;
        [SerializeField] private ScrollRect _scrollRect;
        [SerializeField] private Button _adjustButton;
        
        [Header("Toolbar")]
        [SerializeField] private Button _clearButton;
        [SerializeField] private Toggle _collapseToggle;
        [SerializeField] private TMP_InputField _searchInput;

        [Header("Filtration")]
        [SerializeField] private Toggle _logInfoToggle;
        [SerializeField] private TextMeshProUGUI _logInfoToggleText;
        
        [Space]
        [SerializeField] private Toggle _logWarnToggle;
        [SerializeField] private TextMeshProUGUI _logWarnToggleText;
        
        [Space]
        [SerializeField] private Toggle _logErrorToggle;
        [SerializeField] private TextMeshProUGUI _logErrorToggleText;
        
        private readonly Dictionary<OpenPanelTrigger, Color> _cachedTriggersColor = new Dictionary<OpenPanelTrigger, Color>();
        private readonly object _threadLock = new object();
        
        private KCircularBuffer<LogEntry> _allLogEntries;
        private KCircularBuffer<LogEntry> _visibleLogEntries;
        
        private LogEntry _prevEntry;

        [Resolve] private IDebugPanel _debugPanel;
        
        internal int InfoCount { get; private set; } = 0;
        internal int WarnCount { get; private set; } = 0;
        internal int ErrorCount { get; private set; } = 0;

        protected override void Disabled()
        {
            this.TweenCancelAll();
        }

        protected override void OnSetup()
        {
            _allLogEntries = new KCircularBuffer<LogEntry>(Tab.API.TabSettings.ConsoleEntries);
            _visibleLogEntries = new KCircularBuffer<LogEntry>(Tab.API.TabSettings.ConsoleEntries);

            _collapseToggle.isOn = Tab.API.TabSettings.CollapseEntries;
            
            _clearButton.onClick.AddListener(Clear);
            _collapseToggle.onValueChanged.AddListener(Refresh);
            _searchInput.onValueChanged.AddListener(Refresh);

            _logInfoToggle.onValueChanged.AddListener(Refresh);
            _logWarnToggle.onValueChanged.AddListener(Refresh);
            _logErrorToggle.onValueChanged.AddListener(Refresh);

            Application.logMessageReceivedThreaded += AddLog;

            if (Tab.API.TabSettings.EnableTwoLogLines)
            {
                _virtualLayout.cellSize = 60;
            }

            foreach (var trigger in _debugPanel.ActiveOpenTriggers)
            {
                _cachedTriggersColor.Add(trigger, trigger.Icon.color);
            }
            
            _scrollRect.onValueChanged.AddListener(ShowAdjustButtonIfNeeded);
            
            _adjustButton.onClick.AddListener(() =>
            {
                this
                    .TweenValueFloat(0, 0.33f, v => _scrollRect.verticalNormalizedPosition = v)
                    .SetFrom(_scrollRect.verticalNormalizedPosition)
                    .SetUseUnscaledTime(true)
                    .SetEase(EaseType.CubicOut);
                
                _virtualLayout.Invalidate();
            });
        }

        protected override void Dispose()
        {
            Clear();
        }

        protected override void Destroyed()
        {
            base.Destroyed();
            
            Application.logMessageReceivedThreaded -= AddLog;
        }

        public override void Refresh()
        {
            ClearVisibleLogs();

            foreach (var log in string.IsNullOrEmpty(_searchInput.text)
                ? _allLogEntries
                : _allLogEntries.Where(t => t.Message.ToLower().Contains(_searchInput.text.ToLower())))
            {
                log.Reset();

                AddLogIfCategoryEnabled(log);
            }

            _virtualLayout.SetSource(new SimpleSource<LogEntry, LogItem>(_visibleLogEntries.ToArray()));
        }

        internal void AdjustScrollRect(float value = 0)
        {
            value = value <= 0 ? 0 : 1;
            
            _scrollRect.verticalNormalizedPosition = value;
            
            _virtualLayout.Invalidate();
        }

        private void AddLog(string condition, string stacktrace, LogType type)
        {
            if (this == null) return;
            
            lock (_threadLock)
            {
                var log = new LogEntry(type, condition, stacktrace);

                _allLogEntries.PushBack(log);

                AddLogIfCategoryEnabled(log);

                var source = new SimpleSource<LogEntry, LogItem>(_visibleLogEntries.ToArray());
                _virtualLayout.SetSource(source);

                RefreshLogCounters();

                if (Mathf.Abs(_virtualLayout.EndIndex - source.Count) <= 1)
                {
                    AdjustScrollRect();
                }

                if (!_debugPanel.IsVisible)
                {
                    var icon = ConsoleTabUtility.GetLogIcon(type);

                    foreach (var trigger in _debugPanel.ActiveOpenTriggers)
                    {
                        trigger.SetIcon(icon);
                        
                        trigger.Icon.TweenCancelAll();
                        
                        if (trigger.TryGetComponent(out ThemeBinder themeBinder))
                        {
                            themeBinder.enabled = false;
                            
                            trigger.Icon.color = Color.white;
                        }
                        
                        trigger.Icon.color = trigger.Icon.color.WithA(0.175f);
                        trigger.Icon.TweenGraphicAlpha(1, 0.33f)
                            .SetOnComplete(() =>
                            {
                                trigger.Icon.TweenGraphicColor(_cachedTriggersColor[trigger], 0.33f);

                                if (themeBinder != null)
                                {
                                    themeBinder.enabled = true;
                                    themeBinder.Refresh();
                                }
                            })
                            .SetOnCancel(() =>
                            {
                                trigger.Icon.color = _cachedTriggersColor[trigger];
                                
                                if (themeBinder != null)
                                {
                                    themeBinder.enabled = true;
                                    themeBinder.Refresh();
                                }
                            })
                            .SetLoopCount(5)
                            .SetPingPong();
                    }

                    _debugPanel.PanelVisibilityChanged += SetDefaultIconWhenPanelIsVisible;
                }
            }
        }

        private void AddLogIfCategoryEnabled(LogEntry log)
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

        private void AddNewOrAdjustCountLog(LogEntry log)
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
            var info = InfoCount.ToString();
            var warn = WarnCount.ToString();
            var error = ErrorCount.ToString();
            
            _logInfoToggleText.SetText(info);
            _logWarnToggleText.SetText(warn);
            _logErrorToggleText.SetText(error);

            if (Tab.Indicator)
            {
                Tab.Indicator.SetData(info, warn, error);
            }
        }

        private void Clear()
        {
            ClearVisibleLogs();
            
            _allLogEntries.Clear();
            
            AdjustScrollRect(1);
            
            Refresh();
            RefreshLogCounters();
            
            if (Tab.API.TabSettings.SyncCleanupWithUnityConsole)
            {
                Debug.ClearDeveloperConsole();
            }
        }

        private void ClearVisibleLogs()
        {
            InfoCount = 0;
            WarnCount = 0;
            ErrorCount = 0;

            _visibleLogEntries.Clear(); 
            _virtualLayout.Clear();
        }
        
        private void ShowAdjustButtonIfNeeded(Vector2 arg)
        {
            var show = _scrollRect.verticalNormalizedPosition > 0.01f;
            
            if (show)
            {
                _adjustButton.gameObject.SetActive(true);

                _adjustButton.TweenCanvasGroupAlpha(1, 0.11f);
            }
            else
            {
                _adjustButton.TweenCanvasGroupAlpha(0, 0.11f)
                    .SetUseUnscaledTime(true)
                    .SetOnComplete(() => _adjustButton.gameObject.SetActive(false));
            }
        }
        
        private void Refresh(bool arg)
        {
            Refresh();
        }

        private void Refresh(string arg)
        {
            Refresh();
        }
        
        private void SetDefaultIconWhenPanelIsVisible(bool visible)
        {
            foreach (var trigger in _debugPanel.ActiveOpenTriggers)
            {
                trigger.SetDefaultIcon();
            }
            
            _debugPanel.PanelVisibilityChanged -= SetDefaultIconWhenPanelIsVisible;
        }
    }
}