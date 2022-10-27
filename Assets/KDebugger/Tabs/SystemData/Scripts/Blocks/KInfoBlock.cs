using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KDebugger.Tabs.SystemData.Blocks
{
    public sealed class KInfoBlock : KBlockBase, ISelectHandler, IDeselectHandler, IPointerClickHandler
    {
        [SerializeField] private Toggle _toggle;
        [SerializeField] private Selectable _selectable;
        [Space]
        [SerializeField] private TextMeshProUGUI _titleText;
        [SerializeField] private TextMeshProUGUI _infoText;

        private float _refreshTime;
        private KInfoBlock _pinnedBlock;
        private RectTransform _container;
        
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
            
            _toggle.onValueChanged.AddListener(OnPinned);
        }

        private void OnDestroy()
        {
            _toggle.onValueChanged.RemoveListener(OnPinned);
        }

        private void Start()
        {
#if UNITY_STANDALONE || UNITY_ANDROID || UNITY_IOS
            _selectable.interactable = false;
#else
            _selectable.interactable = true;
#endif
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

        public void OnDeselect(BaseEventData eventData)
        {
            
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.clickCount == 2)
            {
                _toggle.isOn = !_toggle.isOn;
            }
        }

        public void Setup(string title, IList<KInfoEntry> entries, int sortOrder = -1, float refreshTime = -1)
        {
            SortIndex = sortOrder;
            RefreshTime = refreshTime;
            
            _titleText.SetText(title);
            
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
            
            
        }

        public void Unpin()
        {
            if (!_container) return;
            
            
        }

        private void OnPinned(bool pinned)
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

        public void Refresh()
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

            _infoText.SetText(sb);
        }
    }
}