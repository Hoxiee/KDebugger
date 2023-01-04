using TMPro;
using UnityEngine;

namespace KDebugger.DebugPanel.UI.Panel
{
    [ExecuteInEditMode]
    [DisallowMultipleComponent]
    public sealed class KVersionText : KMonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _versionText;
        
        private void Awake()
        {
#if UNITY_EDITOR
            if (!Application.isPlaying) return;
#endif
            
            Setup();
        }

#if UNITY_EDITOR
        private void Update()
        {
            if (Application.isPlaying) return;
            
            Setup();

            if (!KDebug.Settings.UI.ShowVersion && !string.IsNullOrEmpty(_versionText.text))
            {
                _versionText.SetText(string.Empty);
            }
        }
#endif

        private void Setup()
        {
            if (KDebug.Settings.UI.ShowVersion)
            {
                _versionText.SetText($"<color=#7e7e7e>{VersionInfo.Version}</color>");
            }
        }
    }
}