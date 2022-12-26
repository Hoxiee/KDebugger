using System;
using ElRaccoone.Tweens;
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
            _blocker.gameObject.SetActive(active);

            if (KDebug.Settings.UI.EnableOpenAnimation)
            {
                if (active)
                {
                    _containerCanvasGroup.alpha = 0;
                    
                    _container.gameObject.SetActive(true);

                    _containerCanvasGroup.TweenCanvasGroupAlpha(1f, KDebug.Settings.UI.AnimationDuration / 2);
                }
                else
                {
                    _containerCanvasGroup.TweenCanvasGroupAlpha(0f, KDebug.Settings.UI.AnimationDuration / 2)
                        .SetOnComplete(() => _container.gameObject.SetActive(false));
                }
            }
            else
            {
                _container.gameObject.SetActive(active);
            }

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