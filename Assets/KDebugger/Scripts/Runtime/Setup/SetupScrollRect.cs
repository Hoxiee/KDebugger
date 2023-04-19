using KDebugger.Plugins.TriInspector;
using KDebugger.Services.Settings;
using KDebugger.Setup.Base;
using KDebugger.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Setup
{
    [DeclareToggleGroup("Standalone", Title = "Standalone Override")]
    [DeclareToggleGroup("Mobile", Title = "Mobile Override")]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(ScrollRect))]
    [AddComponentMenu(MenuPaths.SETUP + "Setup ScrollRect")]
    public sealed class SetupScrollRect : SetupBase<ScrollRect>
    {
        [GroupNext("Standalone")]
        [SerializeField] private bool _overrideStandalone = true;
        [SerializeField] private ScrollRect.MovementType _movementTypeStandalone = ScrollRect.MovementType.Clamped;
        [SerializeField] private bool _inertiaStandalone;
        
        [GroupNext("Mobile")]
        [SerializeField] private bool _overrideMobile = true;
        [SerializeField] private ScrollRect.MovementType _movementTypeMobile = ScrollRect.MovementType.Elastic; 
        [SerializeField] private bool _inertiaMobile = true;
        
        protected override void Setup(ScrollRect component, KSettings settings)
        {
            component.scrollSensitivity = settings.UI.Setup.ScrollSensitivity;
            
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