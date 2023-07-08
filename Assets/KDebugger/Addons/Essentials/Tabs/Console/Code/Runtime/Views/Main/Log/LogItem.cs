using KDebugger.Plugins.ShizoGames.ShizoExtensions;
using KDebugger.Plugins.VirtualList;
using KDebugger.Workflow;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Tabs.Console.Main.Log
{
    public sealed class LogItem : DebugBehaviour, IViewFor<LogEntry>
    {
        [SerializeField] private Button _button;
        [SerializeField] private Image _typeIcon;
        [SerializeField] private TextMeshProUGUI _messageText;
        [SerializeField] private TextMeshProUGUI _countText;
        [SerializeField] private ContentSizeFitter _sizeFitter;
        
        private LogEntry _logEntry;
        
        protected override void Started()
        {
            _messageText.richText = KDebug.Tools.Console.TabSettings.RichTextEnabled;
        }
        
        public void Set(LogEntry value)
        {
            Reset();

            _logEntry = value;

            switch (value.LogType)
            {
                case LogType.Error:
                case LogType.Assert:
                case LogType.Exception:
                    _typeIcon.sprite = KDebug.Tools.Console.TabSettings.ErrorIcon;
                    break;
                case LogType.Warning:
                    _typeIcon.sprite = KDebug.Tools.Console.TabSettings.WarnIcon;
                    break;
                case LogType.Log:
                    _typeIcon.sprite = KDebug.Tools.Console.TabSettings.InfoIcon;
                    break;
            }

            _messageText.SetText(value.Message);
            _countText.SetText(value.Count > 1 ? value.Count.ToString() : "");

            if (!string.IsNullOrEmpty(value.StackTrace))
            {
                _button.interactable = true;
                _button.onClick.AddListener(OpenStackTraceViewer);
            }

            _sizeFitter.Refresh();
        }
        
        private void Reset()
        {
            _logEntry = null;

            _typeIcon.sprite = KDebug.Tools.Console.TabSettings.InfoIcon;

            _messageText.SetText(string.Empty);
            _countText.SetText(string.Empty);

            _button.interactable = false;
            _button.onClick.RemoveListener(OpenStackTraceViewer);

            _sizeFitter.Refresh();
        }

        private void OpenStackTraceViewer()
        {
            KDebug.Tools.Console.TabInstance.OpenStackTraceViewer(_logEntry);
        }
    }
}