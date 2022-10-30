using KDebugger.UI.Components.UI.Dragging;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KDebugger.Tabs.SystemData.Blocks
{
    public sealed class KPinnedInfoBlock : KBlockBase, IPointerDownHandler, IPointerClickHandler, IPointerUpHandler
    {
        [SerializeField] private Image _background;
        [SerializeField] private TextMeshProUGUI _titleText;
        [SerializeField] private TextMeshProUGUI _infoText;
        [SerializeField] private Image _lockIcon;
        [SerializeField] private KDraggable _draggable;

        private KInfoBlock _connectedBlock;
        private bool _isLocked = true;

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
#if UNITY_STANDALONE || UNITY_WEBGL
            switch (eventData.button)
            {
                case PointerEventData.InputButton.Left:
                    transform.SetAsLastSibling();
                    break;
                case PointerEventData.InputButton.Middle:
                    if (!_isLocked) transform.SetAsLastSibling();
                    break;
            }
#endif
        }

        public void OnPointerUp(PointerEventData eventData)
        {
#if UNITY_ANDROID || UNITY_IOS
            if (eventData.clickTime >= 1f)
            {
                ToggleLock();
            }
#endif
        }

        public void OnPointerClick(PointerEventData eventData)
        {
#if UNITY_STANDALONE || UNITY_WEBGL
            if (eventData.button == PointerEventData.InputButton.Middle)
            {
                ToggleLock();
            }
#endif
        }

        public void Setup(KInfoBlock connectedBlock, string title, string info)
        {
            _connectedBlock = connectedBlock;
            _titleText.SetText(title);
            _infoText.SetText(info);
            
            ToggleLock(true);

            if (_connectedBlock.RefreshTime > 0)
            {
                InvokeRepeating(nameof(Refresh), 0, _connectedBlock.RefreshTime);
            }
        }

        public void Reset()
        {
            _connectedBlock = null;
            
            CancelInvoke(nameof(Refresh));
        }

        public void Refresh()
        {
            _infoText.SetText(_connectedBlock.GetUpdatedText());
        }

        private void ToggleLock() => ToggleLock(!_isLocked);
        private void ToggleLock(bool isLock)
        {
            _isLocked = isLock;
            
            _draggable.Interactable = !isLock;
            _lockIcon.gameObject.SetActive(isLock);
            _background.CrossFadeAlpha(isLock
                ? KDebug.Tabs.GetSystem().Settings.PinnedLockedAlpha / 255
                : KDebug.Tabs.GetSystem().Settings.PinnedNormalAlpha / 255, 
                0.25f, true);
        }
    }
}