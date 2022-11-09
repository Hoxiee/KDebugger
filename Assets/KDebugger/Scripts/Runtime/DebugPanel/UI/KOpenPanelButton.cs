using KDebugger.UI.Components.UI.Dragging;
using KDebugger.Utility.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.DebugPanel.UI
{
    [DisallowMultipleComponent]
    public sealed class KOpenPanelButton : MonoBehaviour
    {
        [SerializeField] private RectTransform _container;
        [SerializeField] private Button _button;
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private KDraggable _draggable;

        private RectTransform _rectTransform;
        private RectTransform RectTransform => _rectTransform
            ? _rectTransform
            : _rectTransform = transform as RectTransform;

        public void Awake()
        {
            if (Application.isMobilePlatform)
            {
                _container.gameObject.SetActive(KSettings.Instance.UI.OpenButton.AutoEnableOnMobile || 
                                                KSettings.Instance.UI.OpenButton.Enable);
            }
            else
            {
                _container.gameObject.SetActive(KSettings.Instance.UI.OpenButton.Enable);
                
                if (!KSettings.Instance.UI.OpenButton.Enable) return;
            }

            _canvasGroup.alpha = KSettings.Instance.UI.OpenButton.Alpha;
            _draggable.Interactable = KSettings.Instance.UI.OpenButton.Draggable;
            _draggable.Restriction = KSettings.Instance.UI.OpenButton.Strict
                ? KDraggable.DraggableRestriction.Strict
                : KDraggable.DraggableRestriction.None;

            RectTransform.offsetMin = 
                new Vector2(KSettings.Instance.UI.OpenButton.Indent, KSettings.Instance.UI.OpenButton.Indent);
            RectTransform.offsetMax =
                new Vector2(-KSettings.Instance.UI.OpenButton.Indent, -KSettings.Instance.UI.OpenButton.Indent);

            var half = new Vector2(_container.sizeDelta.x, _container.sizeDelta.y) / 2;
            switch (KSettings.Instance.UI.OpenButton.Alignment)
            {
                case KSettings.UISettings.OpenButtonSettings.ButtonPosition.TopLeft:
                    _container.SetAnchor(AnchorPresets.TopLeft);
                    _container.anchoredPosition = new Vector2(half.x, -half.y);
                    break;
                case KSettings.UISettings.OpenButtonSettings.ButtonPosition.TopCenter:
                    _container.SetAnchor(AnchorPresets.TopCenter);
                    _container.anchoredPosition = new Vector2(0, -half.y);
                    break;
                case KSettings.UISettings.OpenButtonSettings.ButtonPosition.TopRight:
                    _container.SetAnchor(AnchorPresets.TopRight);
                    _container.anchoredPosition = new Vector2(-half.x, -half.y);
                    break;
                case KSettings.UISettings.OpenButtonSettings.ButtonPosition.MiddleLeft:
                    _container.SetAnchor(AnchorPresets.MiddleLeft);
                    _container.anchoredPosition = new Vector2(half.x, 0);
                    break;
                case KSettings.UISettings.OpenButtonSettings.ButtonPosition.MiddleCenter:
                    _container.SetAnchor(AnchorPresets.MiddleCenter);
                    _container.anchoredPosition = Vector2.zero;
                    break;
                case KSettings.UISettings.OpenButtonSettings.ButtonPosition.MiddleRight:
                    _container.SetAnchor(AnchorPresets.MiddleRight);
                    _container.anchoredPosition = new Vector2(-half.x, 0);
                    break;
                case KSettings.UISettings.OpenButtonSettings.ButtonPosition.BottomLeft:
                    _container.SetAnchor(AnchorPresets.BottomLeft);
                    _container.anchoredPosition = new Vector2(half.x, half.y); 
                    break;
                case KSettings.UISettings.OpenButtonSettings.ButtonPosition.BottomCenter:
                    _container.SetAnchor(AnchorPresets.BottomCenter);
                    _container.anchoredPosition = new Vector2(0, half.y);
                    break;
                case KSettings.UISettings.OpenButtonSettings.ButtonPosition.BottomRight:
                    _container.SetAnchor(AnchorPresets.BottomRight);
                    _container.anchoredPosition = new Vector2(-half.x, half.y);
                    break;
            }
        }

        private void Start()
        {
            _button.onClick.AddListener(() => KDebug.DebugPanel.Show());

            KDebug.DebugPanel.DebugPanelOpen += OnOpenDebugPanel;
            KDebug.DebugPanel.DebugPanelClose += OnCloseDebugPanel;
        }

        private void OnDestroy()
        {
            KDebug.DebugPanel.DebugPanelOpen -= OnOpenDebugPanel;
            KDebug.DebugPanel.DebugPanelClose -= OnCloseDebugPanel;
        }

        private void OnOpenDebugPanel() => _container.gameObject.SetActive(false);
        private void OnCloseDebugPanel() => _container.gameObject.SetActive(true);
    }
}