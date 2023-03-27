using KDebugger.Plugins.VirtualList;
using KDebugger.Utility.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Packages.Essentials.Tabs.Console.View.Console.Log
{
    [DisallowMultipleComponent]
    public sealed class KLogItem : MonoBehaviour, IViewFor<KLogEntry>
    {
        [SerializeField] private Button _button;
        [SerializeField] private Image _typeIcon;
        [SerializeField] private TextMeshProUGUI _messageText;
        [SerializeField] private TextMeshProUGUI _countText;
        [SerializeField] private ContentSizeFitter _sizeFitter;
        
        [Header("Icons")]
        [SerializeField] private Sprite _infoIcon;
        [SerializeField] private Sprite _warnIcon;
        [SerializeField] private Sprite _errorIcon;

        public KLogEntry LogEntry { get; private set; }

        private void Start()
        {
            _messageText.richText = KDebug.Tabs.GetConsole().Settings.RichTextEnabled;
        }

        public void Set(KLogEntry value)
        {
            if (value == null) return;

            Reset();

            LogEntry = value;

            switch (value.LogType)
            {
                case LogType.Error:
                case LogType.Assert:
                case LogType.Exception:
                    _typeIcon.sprite = _errorIcon;
                    break;
                case LogType.Warning:
                    _typeIcon.sprite = _warnIcon;
                    break;
                case LogType.Log:
                    _typeIcon.sprite = _infoIcon;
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
            LogEntry = null;

            _typeIcon.sprite = _infoIcon;

            _messageText.SetText(string.Empty);
            _countText.SetText(string.Empty);

            _button.interactable = false;
            _button.onClick.RemoveListener(OpenStackTraceViewer);

            _sizeFitter.Refresh();
        }

        private void OpenStackTraceViewer() => KDebug.Tabs.GetConsole().OpenStackTraceViewer(LogEntry);
    }
}