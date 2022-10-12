using KDebugger.DebugPanel.TabSystem.Tab;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.DebugPanel.UI.Panel.SideBar
{
    public sealed class KPanelSideExtraBar : MonoBehaviour
    {
        [Header("Tabs")]
        [SerializeField] private KTabExtra _tabAbout;
        
        [Header("Tab Buttons")]
        [SerializeField] private Button _aboutButton;
        
        [Header("Another Buttons")]
        [SerializeField] private Button _shutdownButton;

        private static bool _tabsAlreadyAdded;
        
        private void Start()
        {
            _shutdownButton.onClick.AddListener(Button_Shutdown);

            if (_tabsAlreadyAdded) return;
            
            KDebug.DebugPanel.TabController.AddTab(_tabAbout, false);

            _tabsAlreadyAdded = true;
        }

        private void OnEnable()
        {
            _aboutButton.onClick.AddListener(Button_ShowAbout);
            
            _tabAbout.AttachButton(_aboutButton);
        }

        private void OnDisable()
        {
            _aboutButton.onClick.RemoveListener(Button_ShowAbout);
        }

        private void Button_Shutdown()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.ExitPlaymode();
#else
            Application.Quit();
#endif
        }

        private void Button_ShowAbout()
        {
            KDebug.DebugPanel.TabController.ShowTab(_tabAbout);
        }
    }
}