using System.Text.RegularExpressions;
using KDebugger.Services.Tabs;
using KDebugger.Tabs.Console.Main.Log;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Tabs.Console.StackTrace
{
    internal sealed class ConsoleTabStackTraceView : DebugTabView
    {
        [SerializeField] private TextMeshProUGUI _messageText;
        [SerializeField] private TextMeshProUGUI _stackTraceText;

        [Space]
        [SerializeField] private Button _copyButton;
        [SerializeField] private Button _closeButton;

        [Space]
        [SerializeField] private ScrollRect _scrollRect;
        
        private LogEntry _logEntry;
        
        private readonly Regex _stackTraceRegex = 
            new Regex(@"\(at ([/\\\w-[_]][:\w@#$~\/\\\-=\[\]{},. ]+:[0-9]+)\)", RegexOptions.Multiline);
        
        public override void Setup()
        {
            if (_copyButton)
            {
                _copyButton.onClick.AddListener(CopyToClipboard);
            }
            
            if (_closeButton)
            {
                _closeButton.onClick.AddListener(() => KDebug.Tools.Console.TabInstance.CloseStackTraceViewer());
            }
        }

        public override void Refresh()
        {
        }

        public override void Dispose()
        {
        }

        internal void SetEntry(LogEntry logEntry)
        {
            _logEntry = logEntry;

            _messageText.SetText(logEntry.Message.Length > KDebug.Tools.Console.TabSettings.VisibleMessageLength 
                ? $"{logEntry.Message.Substring(0, KDebug.Tools.Console.TabSettings.VisibleMessageLength)} ..."
                : logEntry.Message);
            
            if (_stackTraceRegex.IsMatch(logEntry.StackTrace))
            {
                var stackTraceFormatted = _stackTraceRegex.Replace(logEntry.StackTrace, "(at <color=#4c7eff>$1</color>)");
                
                _stackTraceText.SetText(stackTraceFormatted);
            }
            else
            {
                _stackTraceText.SetText(logEntry.StackTrace);
            }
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