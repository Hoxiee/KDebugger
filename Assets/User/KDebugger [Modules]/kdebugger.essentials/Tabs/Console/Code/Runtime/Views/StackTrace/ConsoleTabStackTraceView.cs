using System.Text.RegularExpressions;
using KDebugger.Core;
using KDebugger.Services.Panel;
using KDebugger.Services.Styling;
using KDebugger.Services.Styling.Binding;
using KDebugger.Services.Panel.Tabs;
using KDebugger.Tabs.Console.Views.Main.Log;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Tabs.Console.Views.StackTrace
{
    internal sealed class ConsoleTabStackTraceView : DebugTabView<ConsoleTab>
    {
        [ThemeEntrySelector("KDebugger")]
        [SerializeField] private string _stackTraceEntryKey = "Colors / Text / Clickable";
        
        [Space]
        [SerializeField] private TextMeshProUGUI _messageText;
        [SerializeField] private TextMeshProUGUI _stackTraceText;

        [Space]
        [SerializeField] private Button _copyButton;
        [SerializeField] private Button _closeButton;

        [Space]
        [SerializeField] private ScrollRect _scrollRect;

        [Resolve] private IDebugPanel _debugPanel;
        
        private LogEntry _logEntry;
        private string _stackTraceEntryHex = "4C7EFF";
        
        private readonly Regex _stackTraceRegex = 
            new Regex(@"\(at ([\./\\\w-[_]][:\w@#$~\/\\\-=\[\]{},. ]+:[0-9]+)\)", RegexOptions.Multiline);
        
        protected override void Awaked()
        {
            if (KBootSettings.ThemeDatabase.CurrentTheme.TryGetBinder(_stackTraceEntryKey, out Graphic_ColorBinder binder))
            {
                _stackTraceEntryHex = ColorUtility.ToHtmlStringRGB(binder.Color);
            }
        }

        protected override void Enabled()
        {
            _debugPanel.AddEscapeLocker(gameObject, () => Tab.CloseStackTraceViewer());
        }

        protected override void Disabled()
        {
            _debugPanel.TryRemoveEscapeLocker(gameObject);
        }

        protected override void OnSetup()
        {
            if (_copyButton)
            {
                _copyButton.onClick.AddListener(CopyToClipboard);
            }
            
            if (_closeButton)
            {
                _closeButton.onClick.AddListener(() => Tab.CloseStackTraceViewer());
            }
        }

        protected override void Dispose()
        {
        }

        public override void Refresh()
        {
        }

        internal void SetEntry(LogEntry logEntry)
        {
            _logEntry = logEntry;

            _messageText.SetText(logEntry.Message.Length > Tab.API.TabSettings.VisibleMessageLength 
                ? $"{logEntry.Message.Substring(0, Tab.API.TabSettings.VisibleMessageLength)} ..."
                : logEntry.Message);
            
            if (_stackTraceRegex.IsMatch(logEntry.StackTrace))
            {
                var stackTraceFormatted = _stackTraceRegex
                    .Replace(logEntry.StackTrace, $"(at <color=#{_stackTraceEntryHex}>$1</color>)");
                
                _stackTraceText.SetText(stackTraceFormatted);
            }
            else
            {
                _stackTraceText.SetText(logEntry.StackTrace);
            }
            
            _scrollRect.verticalNormalizedPosition = 0;
            _scrollRect.horizontalNormalizedPosition = 0;
        }

        internal void Reset()
        {
            if (!_messageText || !_stackTraceText || !_scrollRect) return;
            
            _messageText.SetText(string.Empty);
            _stackTraceText.SetText(string.Empty);
            
            _scrollRect.verticalNormalizedPosition = 0;
            _scrollRect.horizontalNormalizedPosition = 0;

            if (_copyButton)
            {
                _copyButton.interactable = true;
            }
        }

        private void CopyToClipboard()
        {
            var textToCopy = $"{_logEntry.LogType.ToString()}: {_logEntry.Message}\n\r{_logEntry.StackTrace}";

            GUIUtility.systemCopyBuffer = textToCopy;

            if (_copyButton)
            {
                _copyButton.interactable = false;
            }
        }
    }
}