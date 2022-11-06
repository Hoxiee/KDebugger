using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KDebugger.Tabs.SystemData.Blocks
{
    public sealed class KInfoBlock : KBlockBase, ISelectHandler, IPointerClickHandler, ISubmitHandler
    {
        [Header("General")]
        [SerializeField] private TextMeshProUGUI _titleText;
        [SerializeField] private RectTransform _separator;
        [SerializeField] private TextMeshProUGUI _infoText;

        [Header("Components")]
        [SerializeField] private Toggle _toggle;
        [SerializeField] private Selectable _selectable;

        [Header("References")]
        [SerializeField] private KPinnedInfoBlock _pinnedInfoBlockPrefab;

        private float _refreshTime;
        private RectTransform _container;
        private KPinnedInfoBlock _pinnedInfoBlock;

        public IList<KInfoEntry> Info { get; private set; } = new List<KInfoEntry>();

        public float RefreshTime
        {
            get => _refreshTime;
            set
            {
                CancelInvoke(nameof(Refresh));
                
                if (value <= 0)
                {
                    _refreshTime = value == 0 ? 0 : -1;
                }
                else
                {
                    _refreshTime = value;
                    InvokeRepeating(nameof(Refresh), 0, _refreshTime);
                }
            }
        }

        private void Awake()
        {
            _toggle.isOn = false;
            
            _toggle.onValueChanged.AddListener(OnPin);
        }

        private void OnDestroy()
        {
            _toggle.onValueChanged.RemoveListener(OnPin);
            
            if (_pinnedInfoBlock) Destroy(_pinnedInfoBlock.gameObject);
        }

        private void OnEnable()
        {
            if (RefreshTime <= 0) return;
            
            CancelInvoke(nameof(Refresh));
            InvokeRepeating(nameof(Refresh), 0, RefreshTime);
        }

        private void OnDisable()
        {
            if (RefreshTime <= 0) return;
            
            CancelInvoke(nameof(Refresh));
        }

        private void Update()
        {
            if (RefreshTime == 0) Refresh();
        }

        public void OnSelect(BaseEventData eventData)
        {
            _selectable.targetGraphic = _toggle.targetGraphic;
        }

        public void OnSubmit(BaseEventData eventData)
        {
            Toggle();

            if (EventSystem.current == null) return;

            EventSystem.current.SetSelectedGameObject(null);
            _selectable.Select();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            var input = eventData.currentInputModule.input;

            if (input.mousePresent && input.GetMouseButtonUp(0) && input.touchCount == 0)
            {
                if (eventData.clickCount == 2)
                {
                    Toggle();
                }
            }
            else if (input.touchSupported && input.touchCount == 1)
            {
                Toggle();
            }
        }

        public void Setup(string title, IList<KInfoEntry> entries, int sortOrder = -1, float refreshTime = -1)
        {
            SortIndex = sortOrder;
            RefreshTime = refreshTime;

            _titleText.SetText(title);
            
            if (title.StartsWith("__"))
            {
                _titleText.gameObject.SetActive(false);
                _separator.gameObject.SetActive(false);
            }
            
            Info = entries;
            
            Refresh();
        }

        public void SetPinContainer(RectTransform container)
        {
            _container = container;
        }

        public void Pin()
        {
            if (!_container) return;
            if (_pinnedInfoBlock != null) return;

            _pinnedInfoBlock = Instantiate(_pinnedInfoBlockPrefab, _container, false);
            _pinnedInfoBlock.Setup(this, _titleText.text, _infoText.text);
        }

        public void Unpin()
        {
            if (!_container) return;
            if (_pinnedInfoBlock == null) return;

            Destroy(_pinnedInfoBlock.gameObject);

            _pinnedInfoBlock = null;
        }

        public void Refresh()
        {
            _infoText.SetText(GetValueString());

            if (_pinnedInfoBlock)
            {
                _pinnedInfoBlock.Refresh();
            }
        }

        public string GetValueString()
        {
            var sb = new StringBuilder();

            var maxTitleLength = Info
                .Where(info => !string.IsNullOrEmpty(info.Title))
                .Select(info => info.Title.Length)
                .Prepend(0).Max();
            maxTitleLength += 2;

            for (var i = 0; i < Info.Count; i++)
            {
                var info = Info[i];
                var value = info.Value;

                if (i > 0) sb.AppendLine();

                if (!string.IsNullOrEmpty(info.Title))
                {
                    sb.Append($"<color={KTabSystemConst.InfoTitleColor}>{info.Title}:</color>");

                    for (var j = info.Title.Length; j < maxTitleLength; j++)
                    {
                        sb.Append(' ');
                    }
                }

                sb.Append($"<color={KTabSystemConst.InfoValueColor}>");
                sb.Append(value is bool b ? b ? "<sprite=1>" : "<sprite=0>" : value);
                sb.Append("</color>");
            }

            return sb.ToString();
        }
        
        private void Toggle() => _toggle.isOn = !_toggle.isOn;

        private void OnPin(bool pinned)
        {
            if (pinned)
            {
                Pin();
            }
            else
            {
                Unpin();
            }
        }
    }
}