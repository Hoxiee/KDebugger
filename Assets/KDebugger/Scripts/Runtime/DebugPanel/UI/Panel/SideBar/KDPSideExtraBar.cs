using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.DebugPanel.UI.Panel.SideBar
{
    public sealed class KDPSideExtraBar : MonoBehaviour
    {
        [SerializeField] private Button _shutdownButton;
        [SerializeField] private Button _aboutButton;
        [SerializeField] private Button _settingsButton;

        private void Awake()
        {
            _shutdownButton.onClick.AddListener(Button_Shutdown);
            _aboutButton.onClick.AddListener(Button_ShowAbout);
            _settingsButton.onClick.AddListener(Button_ShowSettings);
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
            // KDebug.DebugPanel.TabController.Add
        }

        private void Button_ShowSettings()
        {
            
        }
    }
}