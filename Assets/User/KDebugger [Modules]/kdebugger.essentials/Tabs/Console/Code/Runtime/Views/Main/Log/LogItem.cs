using System.Linq;
using KDebugger.Plugins.VirtualList;
using KDebugger.Workflow;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Tabs.Console.Views.Main.Log
{
    public sealed class LogItem : DebugBehaviourUI, IViewFor<LogEntry>
    {
        [SerializeField] private Button _button;
        [SerializeField] private Image _typeIcon;
        [SerializeField] private TextMeshProUGUI _messageText;
        [SerializeField] private TextMeshProUGUI _countText;

        [Header("`Two Lines`")]
        [SerializeField] private TextMeshProUGUI _stackTraceText;
        
        private LogEntry _logEntry;
        
        protected override void Started()
        {
            _messageText.richText = KDebug.Tabs.Console.TabSettings.RichTextEnabled;
        }
        
        public void Set(LogEntry value)
        {
            if (_logEntry != null)
            {
                Reset();
            }
            
            _logEntry = value;

            switch (value.LogType)
            {
                case LogType.Error:
                case LogType.Assert:
                case LogType.Exception:
                    _typeIcon.sprite = KDebug.Tabs.Console.TabSettings.ErrorIcon;
                    break;
                case LogType.Warning:
                    _typeIcon.sprite = KDebug.Tabs.Console.TabSettings.WarnIcon;
                    break;
                case LogType.Log:
                    _typeIcon.sprite = KDebug.Tabs.Console.TabSettings.InfoIcon;
                    break;
            }

            _messageText.SetText(value.Message);
            _countText.SetText(value.Count > 1 ? value.Count.ToString() : "");

            if (!string.IsNullOrEmpty(value.StackTrace))
            {
                _button.interactable = true;
                _button.onClick.AddListener(OpenStackTraceViewer);

                if (KDebug.Tabs.Console.TabSettings.EnableTwoLogLines)
                {
                    RectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 60);
                    
                    var text = value.StackTrace.Split("\n").FirstOrDefault();
                    
                    _stackTraceText.SetText(text);
                    
                    _stackTraceText.gameObject.SetActive(!string.IsNullOrEmpty(text));
                }
            }
            else
            {
                _stackTraceText.gameObject.SetActive(false);
            }
        }
        
        private void Reset()
        {
            _logEntry = null;

            _typeIcon.sprite = KDebug.Tabs.Console.TabSettings.InfoIcon;

            _messageText.SetText(string.Empty);
            _countText.SetText(string.Empty);

            _button.interactable = false;
            _button.onClick.RemoveListener(OpenStackTraceViewer);
        }

        private void OpenStackTraceViewer()
        {
            KDebug.Tabs.Console.TabInstance.OpenStackTraceViewer(_logEntry);
        }
    }
}