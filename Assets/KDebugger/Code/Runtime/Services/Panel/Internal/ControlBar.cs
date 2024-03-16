using System;
using KDebugger.Core;
using KDebugger.Tabs.About;
using KDebugger.Tabs.Settings;
using KDebugger.Services.Settings;
using KDebugger.Services.Panel.Tabs;
using KDebugger.Workflow;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Services.Panel.Internal
{
    [DisallowMultipleComponent]
    public sealed class ControlBar : DebugBehaviour
    {
        [SerializeField] private Button _shutdownButton;
        
        [SerializeField] private DebugTabWithButton[] _tabs = Array.Empty<DebugTabWithButton>();
        
        [Resolve] private KSettings _settings;
        
        private TabController _tabController;

        internal DebugTabWithButton[] Tabs => _tabs;

        protected override void Awaked()
        {
            _tabController = GetComponentInParent<IDebugPanel>().Tabs;

            _shutdownButton.onClick.AddListener(Button_Shutdown);
        }

        public void CreateTabs()
        {
            foreach (var tab in _tabs)
            {
                switch (tab.Tab)
                {
                    case AboutTab aboutTab when !_settings.Features.EnableAboutTab:
                    case SettingsTab settingsTab when !_settings.Features.EnableSettingsTab:
                        tab.Button.gameObject.SetActive(false);
                        continue;
                }
                
                _tabController.Add(tab.Tab, tab.Button, forceEnsureServices: true);
            }
        }

        private void Button_Shutdown()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.ExitPlaymode();
#else
            Application.Quit();
#endif
        }
        
        [Serializable]
        internal class DebugTabWithButton
        {
            [SerializeField] private DebugTab _tab;
            [SerializeField] private TabButton _button;
            
            public DebugTab Tab => _tab;
            public TabButton Button => _button;
        }
    }
}