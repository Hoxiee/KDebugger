using System;
using Kato.KDebugger.Runtime.DebugPanel.TabSystem;
using Kato.KDebugger.Runtime.DebugPanel.UI;
using UnityEngine;

namespace Kato.KDebugger.Runtime.DebugPanel
{
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(-32000)]
    public sealed class KDebugPanel : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private KTabController _tabController;
        [SerializeField] private KDebugPanelInfoBar _infoBar;

        [Header("Components")]
        [SerializeField] private RectTransform _container;

        public KTabController TabController => _tabController;
        public KDebugPanelInfoBar InfoBar => _infoBar;
        
        public event Action DebugPanelOpen;
        public event Action DebugPanelClose;

        private void Start() => Close();

        public void Open() => Toggle(true);
        public void Close() => Toggle(false);
        public void Toggle() => Toggle(!_container.gameObject.activeSelf);
        
        public void Toggle(bool active)
        {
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