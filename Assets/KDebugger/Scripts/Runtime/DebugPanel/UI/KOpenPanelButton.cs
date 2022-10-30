using KDebugger.UI.Components.UI.Dragging;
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
        }

        private void Start()
        {
            _button.onClick.AddListener(() => KDebug.DebugPanel.Open());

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