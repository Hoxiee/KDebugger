using Kato.KDebugger.Runtime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VirtualList;

namespace Kato.KDebugger.Tabs.Console
{
    [DisallowMultipleComponent]
    public sealed class KLogItem : MonoBehaviour, IViewFor<KLogEntry>
    {
        [SerializeField] private Image _typeIcon;
        [SerializeField] private TextMeshProUGUI _messageText;
        [SerializeField] private TextMeshProUGUI _countText;
        [SerializeField] private ContentSizeFitter _sizeFitter;
        
        [Header("Icons")]
        [SerializeField] private Sprite _infoIcon;
        [SerializeField] private Sprite _warnIcon;
        [SerializeField] private Sprite _errorIcon;

        public KLogEntry LogEntry { get; private set; }
        
        public void Set(KLogEntry value)
        {
            LogEntry = value;
        
            switch (value.LogType)
            {
                case LogType.Assert:
                case LogType.Exception:
                case LogType.Error:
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

            _sizeFitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            _sizeFitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;

            _messageText.richText = KDebug.Instance.GetConsole().Settings.RichTextEnabled;
        }
    }
}