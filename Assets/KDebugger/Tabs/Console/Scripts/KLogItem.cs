using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Kato.KDebugger.Tabs.Console
{
    [DisallowMultipleComponent]
    public sealed class KLogItem : MonoBehaviour
    {
        [SerializeField] private Image _typeIcon;
        [SerializeField] private TextMeshProUGUI _messageText;
        [SerializeField] private TextMeshProUGUI _countText;
        
        [Header("Icons")]
        [SerializeField] private Sprite _infoIcon;
        [SerializeField] private Sprite _warnIcon;
        [SerializeField] private Sprite _errorIcon;

        public KLogEntry LogEntry { get; private set; }

        public void Setup(KLogEntry logEntry)
        {
            LogEntry = logEntry;

            switch (logEntry.LogType)
            {
                case LogType.Log:
                    _typeIcon.sprite = _infoIcon;
                    break;
                case LogType.Warning:
                    _typeIcon.sprite = _warnIcon;
                    break;
                default:
                    _typeIcon.sprite = _errorIcon;
                    break;
            }

            _messageText.SetText(logEntry.Message);
        }
    }
}