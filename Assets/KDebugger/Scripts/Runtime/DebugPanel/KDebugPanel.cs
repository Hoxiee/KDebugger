using System;
using KDebugger.DebugPanel.UI.Panel;
using KDebugger.Systems.TabSystem;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.DebugPanel
{
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(-32000)]
    public sealed class KDebugPanel : KMonoBehaviour
    {
        [Header("References")]
        [SerializeField] private KTabController _tabController;
        [SerializeField] private KInfoBar _infoBar;
        
        [Header("Components")]
        [SerializeField] private Canvas _canvas;
        [SerializeField] private RectTransform _container;
        [SerializeField] private RectTransform _blocker;
        [SerializeField] private Animation _animation;
        [SerializeField] private Button _closeButton;

        public KTabController TabController => _tabController;
        public KInfoBar InfoBar => _infoBar;
        public Canvas Canvas => _canvas;
        public RectTransform Container => _container;
        public bool IsVisible => _container.gameObject.activeSelf;
        
        public event Action DebugPanelOpen;
        public event Action DebugPanelClose;
        
        private bool? _cursorVisible;
        private CursorLockMode? _cursorLockMode;
        private CanvasGroup _containerCanvasGroup;
        
        private void Awake()
        {
            TabController.Setup(KDebug.Settings.EnabledTabs);
            
            _containerCanvasGroup = _container.GetComponent<CanvasGroup>();

            _closeButton.onClick.AddListener(Hide);
            
            _container.gameObject.SetActive(false);
            
            
        }
        
        public void Show() => SetVisibility(true);
        public void Hide() => SetVisibility(false);
        public void Toggle() => SetVisibility(!_container.gameObject.activeSelf);
        
        public void SetVisibility(bool active)
        {
            if (KDebug.Settings.UI.EnablePanelOpenCloseAnimation && 
                _animation.GetClip("Panel In") != null && 
                _animation.GetClip("Panel Out") != null)
            {
                _animation.Play(active ? "Panel In" : "Panel Out", PlayMode.StopAll);
            }
            else
            {
                _container.gameObject.SetActive(active);
                _containerCanvasGroup.alpha = 1f;
            }
            
            _blocker.gameObject.SetActive(active);
            
            if (active)
            {
                if (KDebug.Settings.UI.AutoShowCursor)
                {
                    _cursorVisible = Cursor.visible;
                    _cursorLockMode = Cursor.lockState;

                    Cursor.visible = true;
                    Cursor.lockState = CursorLockMode.None;
                }

                DebugPanelOpen?.Invoke();
            }
            else
            {
                if (KDebug.Settings.UI.AutoShowCursor)
                {
                    if (_cursorVisible.HasValue)
                    {
                        Cursor.visible = _cursorVisible.Value;
                        _cursorVisible = null;
                    }

                    if (_cursorLockMode.HasValue)
                    {
                        Cursor.lockState = _cursorLockMode.Value;
                        _cursorLockMode = null;
                    }
                }

                DebugPanelClose?.Invoke();
            }
        }
    }
}