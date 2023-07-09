using KDebugger.Services.Settings;
using KDebugger.Setup.Base;
using TMPro;
using UnityEngine;

namespace KDebugger.Setup.Project
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(TextMeshProUGUI))]
    public sealed class ProjectVersionText : SetupBase<TextMeshProUGUI>
    {
        [SerializeField] private string _prefix = string.Empty;
        
        protected override void Setup(TextMeshProUGUI component, KSettings settings)
        {
            component.SetText($"{_prefix}{Application.version}");
        }
    }
}