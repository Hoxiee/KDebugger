using System;
using KDebugger.Plugins.TriInspector;
using KDebugger.Services.Tabs;
using KDebugger.Workflow;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Services.Panel.Internal
{
    [DisallowMultipleComponent]
    public sealed class ControlBar : DebugBehaviour
    {
        [SerializeField] private Button _shutdownButton;
        
        [ListDrawerSettings(AlwaysExpanded = true)]
        [SerializeField] private DebugTabWithButton[] _tabs = Array.Empty<DebugTabWithButton>();

        private TabController _tabController;
        
        protected override void Awaked()
        {
            _tabController = GetComponentInParent<IDebugPanel>().Tabs;
            
            _shutdownButton.onClick.AddListener(Button_Shutdown);

            foreach (var tab in _tabs)
            {
                _tabController.Add(tab.Tab, tab.Button);
            }
        }
        
        private void Button_Shutdown()
        {
#if UNITY_EDITOR
            EditorApplication.ExitPlaymode();
#else
            Application.Quit();
#endif
        }
        
        [DeclareHorizontalGroup("Group")]
        [Serializable]
        private class DebugTabWithButton
        {
            [Group("Group")] [HideLabel]
            [SerializeField] private DebugTab _tab;
            
            [Group("Group")] [HideLabel] [SceneObjectsOnly]
            [SerializeField] private TabButton _button;
            
            public DebugTab Tab => _tab;
            public TabButton Button => _button;
        }
    }
}