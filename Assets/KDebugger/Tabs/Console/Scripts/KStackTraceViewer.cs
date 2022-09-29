using System.Text.RegularExpressions;
using Kato.KDebugger.Runtime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Kato.KDebugger.Tabs.Console
{
    [DisallowMultipleComponent]
    internal sealed class KStackTraceViewer : MonoBehaviour
    {
        [SerializeField, Range(0, 500)] private int _messageLengthLimitation = 200;
        
        [Header("General")]
        [SerializeField] private TextMeshProUGUI _messageText;
        [SerializeField] private TextMeshProUGUI _stackTraceText;

        [Header("Buttons")]
        [SerializeField] private Button _copyButton;
        [SerializeField] private Button _closeButton;

        [Header("Components")]
        [SerializeField] private ScrollRect _scrollRect;

        private KLogEntry _logEntry;
        
        private Regex _stackTraceRegex;
        private Regex StackTraceRegex => 
            _stackTraceRegex ?? (_stackTraceRegex = 
                new Regex(@"\(at ([/\\\w-[_]][:\w@#$~\/\\\-=\[\]{},. ]+:[0-9]+)\)", RegexOptions.Multiline));

        private void Start()
        {
            _copyButton.onClick.AddListener(CopyToClipboard);
            _closeButton.onClick.AddListener(() => KDebug.Tabs.GetConsole().CloseStackTraceViewer());
        }

        internal void Setup(KLogEntry logEntry)
        {
            _logEntry = logEntry;

            _messageText.SetText(logEntry.Message.Length > _messageLengthLimitation 
                ? $"{logEntry.Message.Substring(0, _messageLengthLimitation)} ..."
                : logEntry.Message);
            
            if (StackTraceRegex.IsMatch(logEntry.StackTrace))
            {
                var stackTraceFormatted = StackTraceRegex.Replace(logEntry.StackTrace, "(at <color=#4c7eff>$1</color>)");
                
                _stackTraceText.SetText(stackTraceFormatted);
            }
            else
            {
                _stackTraceText.SetText(logEntry.StackTrace);
            }
        }

        internal void Reset()
        {
            _messageText.SetText(string.Empty);
            _stackTraceText.SetText(string.Empty);
            
            _scrollRect.verticalNormalizedPosition = 0;
            _scrollRect.horizontalNormalizedPosition = 0;
            
            _copyButton.interactable = true;
        }

        private void CopyToClipboard()
        {
            var textToCopy = $"{_logEntry.LogType.ToString()}: {_logEntry.Message}\n\r{_logEntry.StackTrace}";

            GUIUtility.systemCopyBuffer = textToCopy;
            
            _copyButton.interactable = false;
        }
    }
}