using KDebugger.Plugins.MarkupAttributes;
using KDebugger.Services.Settings;
using KDebugger.Setup.Base;
using KDebugger.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Setup
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(ScrollRect))]
    [AddComponentMenu("KDebugger/Setup/Setup ScrollRect")]
    public sealed class SetupScrollRect : SetupBase<ScrollRect>
    {
        [TitleGroup("Overrides")]
        [ToggleGroup("Standalone", space: 6)]
        [SerializeField] private bool _overrideStandalone = true;
        [SerializeField] private ScrollRect.MovementType _movementTypeStandalone = ScrollRect.MovementType.Clamped;
        [SerializeField] private bool _inertiaStandalone;
        
        [ToggleGroup("Mobile", space: 6)]
        [SerializeField] private bool _overrideMobile = true;
        [SerializeField] private ScrollRect.MovementType _movementTypeMobile = ScrollRect.MovementType.Elastic; 
        [SerializeField] private bool _inertiaMobile = true;
        
        protected override void Setup(ScrollRect component, KSettings settings)
        {
            component.scrollSensitivity = settings.UI.Setup.Other.ScrollSensitivity;
            
            if (KDebuggerUtility.IsMobilePlatform())
            {
                if (!_overrideMobile) return;
                
                component.movementType = _movementTypeMobile;
                component.inertia = _inertiaMobile;
            }
            else
            {
                if (!_overrideStandalone) return;
                
                component.movementType = _movementTypeStandalone;
                component.inertia = _inertiaStandalone;
            }
        }
    }
}