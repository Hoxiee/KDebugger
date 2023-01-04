using TMPro;
using UnityEngine;

namespace KDebugger.DebugPanel.UI.Panel
{
    [DisallowMultipleComponent]
    public sealed class KVersionText : KMonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _versionText;

        private void Awake()
        {
            Setup();
        }

        private void Setup()
        {
            if (KDebug.Settings.UI.ShowVersion)
            {
                _versionText.SetText($"<color=#7e7e7e>{VersionInfo.Version}</color>");
            }
        }
    }
}