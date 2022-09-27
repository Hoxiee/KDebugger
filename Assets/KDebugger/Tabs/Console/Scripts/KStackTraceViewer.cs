using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;

namespace Kato.KDebugger.Tabs.Console
{
    [DisallowMultipleComponent]
    public sealed class KStackTraceViewer : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _messageText;
        [SerializeField] private TextMeshProUGUI _stackTraceText;

        private KLogEntry _logEntry;
        private Regex _stackTraceRegex;

        public void Setup(KLogEntry logEntry)
        {
            _logEntry = logEntry;
            
            _stackTraceRegex ??= new Regex(@"\(at ([\w@#$~\\/\-=\[\]{},.]+:[0-9]+)\)", RegexOptions.Multiline);
            
            _messageText.SetText(logEntry.Message);
            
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

        public void Reset()
        {
            _messageText.SetText(string.Empty);
            _stackTraceText.SetText(string.Empty);
        }

        public void Button_Copy()
        {
            
        }
    }
}