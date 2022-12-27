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
        [SerializeField] private KPanelInfoBar _infoBar;

        [Header("Components")]
        [SerializeField] private RectTransform _blocker;
        [SerializeField] private RectTransform _container;
        [SerializeField] private Animation _animation;
        [SerializeField] private CanvasGroup _containerCanvasGroup;
        [SerializeField] private Button _closeButton;

        public bool IsVisible => _container.gameObject.activeSelf;
        public KTabController TabController => _tabController;
        public KPanelInfoBar InfoBar => _infoBar;

        public event Action DebugPanelOpen;
        public event Action DebugPanelClose;

        private bool? _cursorVisible;
        private CursorLockMode? _cursorLockMode;

        private void Awake()
        {
            _closeButton.onClick.AddListener(Hide);

            TabController.Setup(KDebug.Settings.EnabledTabs);
            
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
                _animation.Stop();
                _animation.Play(active ? "Panel In" : "Panel Out");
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