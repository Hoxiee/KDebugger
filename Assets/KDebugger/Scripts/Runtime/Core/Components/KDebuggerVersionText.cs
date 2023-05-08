using KDebugger.Services.Settings;
using KDebugger.Workflow;
using TMPro;
using UnityEngine;

namespace KDebugger.Core.Components
{
    [DisallowMultipleComponent]
    public sealed class KDebuggerVersionText : DebugBehaviour
    {
        [SerializeField] private TextMeshProUGUI _versionText;
        
        [Resolve] private KSettings _settings;
        
        protected override void Awaked()
        {
            if (_settings.UI.ShowVersion)
            {
                _versionText.SetText(VersionInfo.VERSION);
            }
        }
    }
}