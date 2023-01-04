using TMPro;
using UnityEngine;

namespace KDebugger.DebugPanel.UI.Panel
{
    [ExecuteInEditMode]
    [DisallowMultipleComponent]
    public sealed class KTitleWithVersionText : KMonoBehaviour
    {
        [SerializeField] private int _versionTextSize = 16;
        [SerializeField] private TextMeshProUGUI _titleText;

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
        }
#endif

        private void Setup()
        {
            _titleText.SetText("<color=#f73203>K</color>DEBUGGER");
            
            if (KDebug.Settings.UI.ShowVersion)
            {
                _titleText.SetText($"{_titleText.text} <size={_versionTextSize.ToString()}><color=#7e7e7e>{VersionInfo.Version}</color></size>");
            }
        }
    }
}