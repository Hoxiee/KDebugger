using KDebugger.Workflow;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Services.Panel.Internal
{
    [DisallowMultipleComponent]
    public sealed class ControlBar : DebugBehaviour
    {
        [SerializeField] private Button _shutdownButton;
        [SerializeField] private Button _aboutButton;
        [SerializeField] private Button _settingsButton;

        protected override void Started()
        {
            _shutdownButton.onClick.AddListener(Button_Shutdown);
        }

        private void Button_Shutdown()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.ExitPlaymode();
#else
            Application.Quit();
#endif
        }
    }
}