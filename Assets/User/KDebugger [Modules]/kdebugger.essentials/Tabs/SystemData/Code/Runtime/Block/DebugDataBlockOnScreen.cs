using JetBrains.Annotations;
using KDebugger.Plugins.ShizoGames.UGUIExtended.Components;
using KDebugger.Tabs.SystemData.Block.Contents.Base;
using KDebugger.Workflow;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KDebugger.Tabs.SystemData.Block
{
    [RequireComponent(typeof(LayoutElement))]
    public class DebugDataBlockOnScreen : DebugBehaviourUI, IPointerDownHandler
    {
        [Header("Components")]
        [SerializeField] private Button _generalButton;
        [SerializeField] private Button _pin;
        [SerializeField] private Toggle _lock;
        
        [Space]
        [SerializeField] private TextMeshProUGUI _title;
        [SerializeField] private DraggableRect _draggableRect;
        [SerializeField] private GraphicRaycaster _raycaster;
        [SerializeField] private NonDrawingGraphic _nonDrawingGraphic;
        [SerializeField] private Image _background;
        [SerializeField] private RectTransform _contentPlaceholder;

        private bool _isBlockSetup;
        private bool _isLocked;
        private LayoutElement _layoutElement;
        private DebugDataBlock _attachedBlock;
        private DataBlockContentBase _content;
        
        protected override void Awaked()
        {
            _layoutElement = GetComponent<LayoutElement>();
        }

        internal override void OnTick()
        {
            
        }

        public void Reset()
        {
            _pin.onClick.RemoveListener(ToggleIgnoreLayout);
            _lock.onValueChanged.RemoveListener(ToggleLock);
        }
        
        public void OnPointerDown(PointerEventData eventData)
        {
            if (!_layoutElement.ignoreLayout) return;

            Focus();
        }
        
        [PublicAPI]
        public void SetupBlock(DebugDataBlock block, DataBlockContentBase content)
        {
            _attachedBlock = block;

            _content = Instantiate(content, _contentPlaceholder.parent);
            
            {
                var siblingIndex = _contentPlaceholder.GetSiblingIndex();

                Destroy(_contentPlaceholder.gameObject);
                _contentPlaceholder = null;

                _content.name = "Content";
                _content.transform.SetSiblingIndex(siblingIndex);

                _content.OnAttachToScreen(content);
            }
            
            _title.SetText(_attachedBlock.TitleText);
            
            _pin.gameObject.SetActive(!_attachedBlock.TitleHidden);
            _lock.gameObject.SetActive(!_attachedBlock.TitleHidden);
            _title.gameObject.SetActive(!_attachedBlock.TitleHidden);
            
            _generalButton.enabled = _attachedBlock.TitleHidden;
            
            if (KDebug.Tabs.System.TabSettings.PinnedStrictWithinScreen)
            {
                _draggableRect.Restriction = DraggableRect.DraggableRestriction.Strict;
            }
            
            if (!_attachedBlock.TitleHidden)
            {
                ToggleIgnoreLayout(false);
                ToggleLock(false);
                
                // _background.color = _background.color.WithA(KDebug.Tools.SystemData.TabSettings.PinnedLockedAlpha / 255);
                
                _pin.onClick.AddListener(ToggleIgnoreLayout);
                _lock.onValueChanged.AddListener(ToggleLock);
            }
            else
            {
                ToggleLock(false);
                
                _generalButton.onClick.AddListener(ToggleLock);
            }
        }
        
        public void ToggleIgnoreLayout()
        {
            ToggleIgnoreLayout(!_layoutElement.ignoreLayout);
        }
        
        public void ToggleIgnoreLayout(bool ignore)
        {
            _layoutElement.ignoreLayout = ignore;
            
            _pin.interactable = _layoutElement.ignoreLayout;
            _lock.interactable = !(!_layoutElement.ignoreLayout && _isLocked);
        }
        
        public void ToggleLock()
        {
            ToggleLock(!_isLocked);
        }
        
        public void ToggleLock(bool isLock)
        {
            _isLocked = isLock;
            
            if (_lock.isOn != isLock)
            {
                _lock.SetIsOnWithoutNotify(isLock);
            }
            
            _draggableRect.Interactable = !isLock;
            _nonDrawingGraphic.enabled = !isLock;
            _raycaster.blockingObjects = isLock
                ? GraphicRaycaster.BlockingObjects.All 
                : GraphicRaycaster.BlockingObjects.None;
            
            if (KDebug.Tabs.System.TabSettings.PinnedChangeAlpha)
            {
                _background.CrossFadeAlpha(isLock
                        ? KDebug.Tabs.System.TabSettings.PinnedLockedAlpha / 255
                        : KDebug.Tabs.System.TabSettings.PinnedUnlockedAlpha / 255,
                    0.25f, true);
            }

            _pin.interactable = _layoutElement.ignoreLayout && !_isLocked;
        }
        
        public void Focus()
        {
            transform.SetAsLastSibling();
        }
    }
}