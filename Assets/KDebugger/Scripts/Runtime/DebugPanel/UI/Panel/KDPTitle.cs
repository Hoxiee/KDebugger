using TMPro;
using UnityEngine;

namespace KDebugger.DebugPanel.UI.Panel
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(TextMeshProUGUI))]
    public sealed class KDPTitle : MonoBehaviour
    {
        private TextMeshProUGUI _titleText;

        private void Awake()
        {
            _titleText = GetComponent<TextMeshProUGUI>();

            _titleText.SetText("<color=#f73203>K</color>DEBUGGER");
            if (KSettings.Instance.UI.ShowVersion)
            {
                _titleText.SetText($"{_titleText.text} <size=16><color=#7e7e7e>v{VersionInfo.Version}</color></size>");
            }
        }
    }
}