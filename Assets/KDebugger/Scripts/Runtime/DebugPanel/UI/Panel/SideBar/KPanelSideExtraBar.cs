using System;
using KDebugger.Systems.TabSystem.Tabs;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.DebugPanel.UI.Panel.SideBar
{
    public sealed class KPanelSideExtraBar : KMonoBehaviour
    {
        [SerializeField] private ExtraTabDefinition[] _tabs = Array.Empty<ExtraTabDefinition>();

        [Header("Another Buttons")]
        [SerializeField] private Button _shutdownButton;

        private void Start()
        {
            _shutdownButton.onClick.AddListener(Button_Shutdown);

            foreach (var tab in _tabs)
            {
                if (KDebug.DebugPanel.TabController.HasTab(tab.Tab.Id))
                {
                    var tabInstance = (KTabExtra) KDebug.DebugPanel.TabController.GetTab(tab.Tab.Id);
                    
                    tab.AttachedButton.onClick.RemoveAllListeners();
                    
                    tab.AttachedButton.onClick.AddListener(() => KDebug.DebugPanel.TabController.ShowTab(tabInstance));
                    
                    tabInstance.AttachButton(tab.AttachedButton);
                }
                else
                {
                    var tabInstance = Instantiate(tab.Tab, KDebug.DebugPanel.TabController.TabContainer);
                    
                    tab.AttachedButton.onClick.AddListener(() => KDebug.DebugPanel.TabController.ShowTab(tabInstance));
                
                    tabInstance.AttachButton(tab.AttachedButton);
                    
                    KDebug.DebugPanel.TabController.AddTab(tabInstance, false);
                }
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
        private class ExtraTabDefinition
        {
            [SerializeField] private KTabExtra _tab;
            [SerializeField] private Button _attachedButton;
            
            public KTabExtra Tab => _tab;
            public Button AttachedButton => _attachedButton;
        }
    }
}