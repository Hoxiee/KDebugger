using KDebugger.Services.Settings;
using KDebugger.Setup.Base;
using TMPro;
using UnityEngine;

namespace KDebugger.Setup.Project
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(TextMeshProUGUI))]
    public sealed class ProjectDescriptionText : SetupBase<TextMeshProUGUI>
    {
        protected override void Setup(TextMeshProUGUI component, KSettings settings)
        {
            component.SetText(settings.Other.ProjectDescription);
        }
    }
}