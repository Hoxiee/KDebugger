using TMPro;
using UnityEngine;

namespace KDebugger.DebugPanel.UI.Panel
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(TextMeshProUGUI))]
    public sealed class KPanelTitle : KMonoBehaviour
    {
        [SerializeField] private int _versionTextSize = 16;
        
        private TextMeshProUGUI _titleText;

        private void Awake()
        {
            _titleText = GetComponent<TextMeshProUGUI>();

            _titleText.SetText("<color=#f73203>K</color>DEBUGGER");
            
            if (KDebug.Settings.UI.ShowVersion)
            {
                _titleText.SetText($"{_titleText.text} <size={_versionTextSize.ToString()}><color=#7e7e7e>{VersionInfo.Version}</color></size>");
            }
        }
    }
}