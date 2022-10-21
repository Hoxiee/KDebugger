using KDebugger.UI.Components;
using KDebugger.UI.Components.UI;
using KDebugger.Utility.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.DebugPanel.UI
{
    [DisallowMultipleComponent]
    public sealed class KPanelOpenFloatingButton : MonoBehaviour
    {
        [SerializeField] private RectTransform _container;
        [SerializeField] private Button _button;
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private KDraggableRect _drag;
        
        public void Awake()
        {
            if (Application.isMobilePlatform)
            {
                _container.gameObject.SetActive(true);
            }
            else
            {
                _container.gameObject.SetActive(KSettings.Instance.UI.OpenButton.Enable);
                
                if (!KSettings.Instance.UI.OpenButton.Enable) return;
            }

            _drag.enabled = KSettings.Instance.UI.OpenButton.Draggable;
            _canvasGroup.alpha = KSettings.Instance.UI.OpenButton.Alpha;

            var halfH = _container.rect.height / 2;
            var halfW = _container.rect.width / 2;

            switch (KSettings.Instance.UI.OpenButton.Alignment)
            {
                case KSettings.ButtonPosition.TopLeft:
                    _container.SetAnchor(AnchorPresets.TopLeft);
                    _container.anchoredPosition = 
                        new Vector2(halfW + KSettings.Instance.UI.OpenButton.Indent, -(halfH + KSettings.Instance.UI.OpenButton.Indent));
                    break;
                case KSettings.ButtonPosition.TopCenter:
                    _container.SetAnchor(AnchorPresets.TopCenter);
                    _container.anchoredPosition = 
                        new Vector2(halfW, -(halfH + KSettings.Instance.UI.OpenButton.Indent));
                    break;
                case KSettings.ButtonPosition.TopRight:
                    _container.SetAnchor(AnchorPresets.TopRight);
                    _container.anchoredPosition = 
                        new Vector2(-(halfW + KSettings.Instance.UI.OpenButton.Indent), -(halfH + KSettings.Instance.UI.OpenButton.Indent));
                    break;
                case KSettings.ButtonPosition.MiddleLeft:
                    _container.SetAnchor(AnchorPresets.MiddleLeft);
                    _container.anchoredPosition = 
                        new Vector2(halfW + KSettings.Instance.UI.OpenButton.Indent, halfH);
                    break;
                case KSettings.ButtonPosition.MiddleRight:
                    _container.SetAnchor(AnchorPresets.MiddleRight);
                    _container.anchoredPosition = 
                        new Vector2(-(halfW + KSettings.Instance.UI.OpenButton.Indent), halfH);
                    break;
                case KSettings.ButtonPosition.BottomLeft:
                    _container.SetAnchor(AnchorPresets.BottomLeft);
                    _container.anchoredPosition = 
                        new Vector2(halfW + KSettings.Instance.UI.OpenButton.Indent, halfH + KSettings.Instance.UI.OpenButton.Indent);
                    break;
                case KSettings.ButtonPosition.BottomCenter:
                    _container.SetAnchor(AnchorPresets.BottomCenter);
                    _container.anchoredPosition = 
                        new Vector2(halfW, halfH + KSettings.Instance.UI.OpenButton.Indent);
                    break;
                case KSettings.ButtonPosition.BottomRight:
                    _container.SetAnchor(AnchorPresets.BottomRight);
                    _container.anchoredPosition = 
                        new Vector2(-(halfW + KSettings.Instance.UI.OpenButton.Indent), halfH + KSettings.Instance.UI.OpenButton.Indent);
                    break;
                default:
                    _container.SetAnchor(AnchorPresets.MiddleCenter);
                    _container.anchoredPosition = 
                        new Vector2(halfW, halfH);
                    break;
            }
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