using KDebugger.UI.Components.UI.Dragging;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KDebugger.Packages.Essentials.Tabs.SystemData.Blocks
{
    public sealed class KPinnedInfoBlock : KBlockBase, IPointerDownHandler
    {
        [Header("General")]
        [SerializeField] private RectTransform _title;
        [SerializeField] private TextMeshProUGUI _titleText;
        [SerializeField] private TextMeshProUGUI _infoText;

        [Header("Components")]
        [SerializeField] private LayoutElement _layoutElement;
        [SerializeField] private Graphic _raycastTarget;
        [SerializeField] private KDraggable _draggable;
        [Space]
        [SerializeField] private Button _pinButton;
        [SerializeField] private Button _lockButton;
        [SerializeField] private Button _lockButtonOnInfo;
        
        [Header("Visual")]
        [SerializeField] private Image _background;
        [Space]
        [SerializeField] private Image _pinIcon;
        [SerializeField] private Sprite _pinnedSprite;
        [SerializeField] private Sprite _unpinnedSprite;
        [Space]
        [SerializeField] private Image _lockIcon;
        [SerializeField] private Sprite _lockedSprite;
        [SerializeField] private Sprite _unlockedSprite;
        
        private KInfoBlock _connectedBlock;
        private bool _isPinned;
        private bool _isLocked;

        private void Update()
        {
            if (!_connectedBlock) return;
            
            if (_connectedBlock.RefreshTime == 0)
            {
                Refresh();
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (!_layoutElement.ignoreLayout) return;

            Focus();
        }

        public void Setup(KInfoBlock connectedBlock, string title, string info)
        {
            _connectedBlock = connectedBlock;
            _infoText.SetText(info);

            _pinButton.onClick.AddListener(ToggleIgnoreLayout);
            _lockButton.onClick.AddListener(ToggleLock);

            ToggleIgnoreLayout(false);
            ToggleLock(true);

            if (title.StartsWith("__"))
            {
                _title.gameObject.SetActive(false);
                _lockButtonOnInfo.enabled = true;
            }
            else
            {
                _title.gameObject.SetActive(true);
                _titleText.SetText(title);
                _lockButtonOnInfo.enabled = false;
            }

            if (_connectedBlock.RefreshTime > 0)
            {
                InvokeRepeating(nameof(Refresh), 0, _connectedBlock.RefreshTime);
            }

            if (KDebug.Tabs.GetSystem().Settings.PinnedStrict)
            {
                _draggable.Restriction = KDraggable.DraggableRestriction.Strict;
            }
            
            Refresh();
        }

        public void Reset()
        {
            _connectedBlock = null;
            
            _pinButton.onClick.RemoveListener(ToggleIgnoreLayout);
            _lockButton.onClick.RemoveListener(ToggleLock);

            CancelInvoke(nameof(Refresh));
        }
        
        public void Refresh()
        {
            _infoText.SetText(_connectedBlock.GetValueString());
        }
        
        public void Focus()
        {
            transform.SetAsLastSibling();
        }
        
        public void ToggleIgnoreLayout() => ToggleIgnoreLayout(!_layoutElement.ignoreLayout);
        public void ToggleIgnoreLayout(bool ignore)
        {
            _isPinned = !ignore;

            _layoutElement.ignoreLayout = ignore;

            _pinIcon.sprite = ignore ? _unpinnedSprite : _pinnedSprite;

            _pinButton.interactable = !(_isPinned && _isLocked);
        }

        public void ToggleLock() => ToggleLock(!_isLocked);
        public void ToggleLock(bool isLock)
        {
            _isLocked = isLock;

            _draggable.Interactable = !isLock;

            _lockIcon.sprite = isLock ? _lockedSprite : _unlockedSprite;

            _raycastTarget.raycastTarget = !isLock;

            _background.CrossFadeAlpha(isLock
                ? KDebug.Tabs.GetSystem().Settings.PinnedLockedAlpha / 255
                : KDebug.Tabs.GetSystem().Settings.PinnedUnlockedAlpha / 255, 
                0.25f, true);

            _pinButton.interactable = !(_isPinned && _isLocked);
        }
    }
}