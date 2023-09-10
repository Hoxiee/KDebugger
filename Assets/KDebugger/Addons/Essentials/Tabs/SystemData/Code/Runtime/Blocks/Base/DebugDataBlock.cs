using KDebugger.Plugins.ShizoGames.UGUIExtended.Components;
using KDebugger.Plugins.TriInspector;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KDebugger.Tabs.SystemData.Blocks.Base
{
    [DeclareFoldoutGroup("Config")]
    [DeclareFoldoutGroup("Components")]
    [RequireComponent(typeof(Button))]
    [RequireComponent(typeof(DraggableRect))]
    [RequireComponent(typeof(LayoutElement))]
    [RequireComponent(typeof(Graphic))]
    public abstract class DebugDataBlock : DebugBlock, IPointerDownHandler
    {
        [GroupNext("Config")]
        [SerializeField] private bool _canBePin;

        [GroupNext("Components")]
        [SerializeField] private TextMeshProUGUI _titleText;

        [SerializeField] private RectTransform _separator;

        [Space]
        [SerializeField] private Toggle _pinToggle;

        [Header("Pin")]
        [SerializeField] private Toggle _changePinStatusToggle;
        [SerializeField] private Toggle _changeLockStatusToggle;
        [SerializeField] private AnchorSnap _anchorSnap;
        [SerializeField] private Image _background;
        [UnGroupNext] private bool _isBlockSetup;

        private bool _titleHidden;
        private bool _isLocked;
        private bool _isPinnedToLayout;
        private float _elapsedTime;

        private Button _generalButton;
        private DraggableRect _draggableRect;
        private LayoutElement _layoutElement;
        private Graphic _raycastTarget;

        public BlockState State { get; private set; }
        public DebugDataBlock Pin { get; private set; }

        protected float RefreshTime { get; set; }

        protected bool StateIsNormal { get; private set; }
        protected bool StateIsPin { get; private set; }

        public string Title => _titleText.text;
        protected bool TitleHidden => _titleHidden;

        protected override void Awaked()
        {
            ResolveDependencyIfNeeded();

            _pinToggle.isOn = false;
        }

        protected override void Enabled()
        {
            if (Pin && Pin.gameObject.activeSelf)
            {
                Pin.gameObject.SetActive(true);
            }
        }

        protected override void Disabled()
        {
            if (Pin && Pin.gameObject.activeSelf)
            {
                Pin.gameObject.SetActive(true);
            }
        }

        internal override void OnTick()
        {
            if (!_isBlockSetup) return;
            if (RefreshTime < 0) return;

            if (RefreshTime == 0)
            {
                Refresh();

                return;
            }

            _elapsedTime += Time.unscaledDeltaTime;

            if (_elapsedTime >= RefreshTime)
            {
                _elapsedTime -= RefreshTime;

                Refresh();
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (!StateIsPin) return;
            if (!_layoutElement.ignoreLayout) return;

            Focus();
        }

        internal void SetupBlock(BlockState state, string title, bool hideTitle = false, int sortIndex = -1,
            float refreshTime = -1)
        {
            ResolveDependencyIfNeeded();

            if (_isBlockSetup) return;

            _titleHidden = hideTitle;

            _titleText.SetText(title);

            _titleText.gameObject.SetActive(!_titleHidden);
            _separator.gameObject.SetActive(!_titleHidden);

            SetupState(state);

            RefreshTime = refreshTime;
            SortIndex = sortIndex;

            _isBlockSetup = true;
        }

        private void SetupState(BlockState state)
        {
            if (!_isBlockSetup && State == state) return;

            State = state;

            StateIsNormal = state == BlockState.Normal;
            StateIsPin = state == BlockState.Pin;

            {
                _titleText.gameObject.SetActive(!_titleHidden);
                _separator.gameObject.SetActive(!_titleHidden);

                _generalButton.enabled = (StateIsPin && _titleHidden) || (StateIsNormal && _canBePin);
                _pinToggle.gameObject.SetActive(StateIsNormal && _canBePin);

                _anchorSnap.enabled = StateIsPin;
                _draggableRect.enabled = StateIsPin;
                _changePinStatusToggle.gameObject.SetActive(StateIsPin);
                _changeLockStatusToggle.gameObject.SetActive(StateIsPin);
            }

            if (StateIsNormal)
            {
                _pinToggle.isOn = false;

                _generalButton.onClick.AddListener(ChangePinBlockStatus);

            }

            else if (StateIsPin)
            {
                ToggleIgnoreLayout(false);
                ToggleLock(true);

                if (KDebug.Tools.SystemData.TabSettings.PinnedStrict)
                {
                    _draggableRect.Restriction = DraggableRect.DraggableRestriction.Strict;
                }

                _changePinStatusToggle.onValueChanged.AddListener(ToggleIgnoreLayout);
                _changeLockStatusToggle.onValueChanged.AddListener(ToggleLock);

                if (_titleHidden)
                {
                    _generalButton.onClick.AddListener(ToggleLock);
                }

                ChangePinBlockStatus();
            }
        }

        private void ResolveDependencyIfNeeded()
        {
            _generalButton ??= GetComponent<Button>();
            _draggableRect ??= GetComponent<DraggableRect>();
            _layoutElement ??= GetComponent<LayoutElement>();
            _raycastTarget ??= GetComponent<Graphic>();
        }

        private void ChangePinBlockStatus()
        {
            ChangePinBlockStatus(!_pinToggle.isOn);
        }

        private void ChangePinBlockStatus(bool active)
        {
            if (!StateIsNormal) return;
            
            if (!Pin)
            {
                Pin = Instantiate(this, KDebug.Tools.SystemData.TabInstance.PinArea);
                
                Pin.SetupState(BlockState.Pin);
                
                Pin.OnPinSetup(this);
            }

            _pinToggle.SetIsOnWithoutNotify(active);
            
            Pin.gameObject.SetActive(active);
        }
        
        public void Focus()
        {
            transform.SetAsLastSibling();
        }
        
        public void ToggleIgnoreLayout() => ToggleIgnoreLayout(!_layoutElement.ignoreLayout);
        public void ToggleIgnoreLayout(bool ignore)
        {
            _isPinnedToLayout = !ignore;

            _layoutElement.ignoreLayout = ignore;

            _changePinStatusToggle.interactable = !(_isPinnedToLayout && _isLocked);
        }
        
        public void ToggleLock() => ToggleLock(!_isLocked);
        public void ToggleLock(bool isLock)
        {
            _isLocked = isLock;

            _draggableRect.Interactable = !isLock;
            _raycastTarget.raycastTarget = !isLock;

            if (KDebug.Tools.SystemData.TabSettings.PinnedChangeAlpha)
            {
                _background.CrossFadeAlpha(isLock
                        ? KDebug.Tools.SystemData.TabSettings.PinnedLockedAlpha / 255
                        : KDebug.Tools.SystemData.TabSettings.PinnedUnlockedAlpha / 255,
                    0.25f, true);
            }

            _changePinStatusToggle.interactable = !(_isPinnedToLayout && _isLocked);
        }
        
        protected abstract void Refresh();
        protected abstract void OnPinSetup(DebugDataBlock newBlock);
        
        public enum BlockState
        {
            None,
            Normal,
            Pin,
        }
    }
}