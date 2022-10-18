using System;
using KDebugger.DebugPanel.TabSystem;
using KDebugger.DebugPanel.UI.Panel;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.DebugPanel
{
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(-32000)]
    public sealed class KDebugPanel : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private KTabController _tabController;
        [SerializeField] private KPanelInfoBar _infoBar;

        [Header("Components")]
        [SerializeField] private RectTransform _container;
        [SerializeField] private RectTransform _blocker;
        [SerializeField] private Button _closeButton;

        public KTabController TabController => _tabController;
        public KPanelInfoBar InfoBar => _infoBar;

        public event Action DebugPanelOpen;
        public event Action DebugPanelClose;

        private void Start()
        {
            Close();
        }

        private void Awake()
        {
            _closeButton.onClick.AddListener(Close);
        }

        public void Open() => SetVisibility(true);
        public void Close() => SetVisibility(false);
        public void Toggle() => SetVisibility(!_container.gameObject.activeSelf);
        
        public void SetVisibility(bool active)
        {
            _blocker.gameObject.SetActive(active);
            _container.gameObject.SetActive(active);

            if (active)
            {
                DebugPanelOpen?.Invoke();
            }
            else
            {
                DebugPanelClose?.Invoke();
            }
        }
    }
}