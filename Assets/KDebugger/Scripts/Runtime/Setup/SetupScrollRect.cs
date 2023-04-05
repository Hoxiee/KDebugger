using KDebugger.Setup.Base;
using KDebugger.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Setup
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(ScrollRect))]
    public sealed class SetupScrollRect : SetupBase<ScrollRect>
    {
        [Header("Standalone")]
        [SerializeField] private bool _overrideStandalone = true;
        [SerializeField] private ScrollRect.MovementType _movementTypeStandalone = ScrollRect.MovementType.Clamped;
        [SerializeField] private bool _inertiaStandalone;
        
        [Header("Mobile")]
        [SerializeField] private bool _overrideMobile = true;
        [SerializeField] private ScrollRect.MovementType _movementTypeMobile = ScrollRect.MovementType.Elastic; 
        [SerializeField] private bool _inertiaMobile = true;
        
        protected override void Setup()
        {
            Component.scrollSensitivity = Settings.UI.Setup.Other.ScrollSensitivity;
            
            if (KDebuggerUtility.IsMobilePlatform())
            {
                if (!_overrideMobile) return;
                
                Component.movementType = _movementTypeMobile;
                Component.inertia = _inertiaMobile;
            }
            else
            {
                if (!_overrideStandalone) return;
                
                Component.movementType = _movementTypeStandalone;
                Component.inertia = _inertiaStandalone;
            }
        }
    }
}