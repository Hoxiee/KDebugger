using KDebugger.Services.Settings;
using KDebugger.Setup.Base;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Setup
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CanvasScaler))]
    [AddComponentMenu(MenuPaths.SETUP + "Setup CanvasScaler")]
    public sealed class SetupCanvasScaler : SetupBase<CanvasScaler>
    {
        protected override void Setup(CanvasScaler component, KSettings settings)
        {
            component.uiScaleMode = settings.UI.Setup.CanvasScaler.ScaleMode;
            component.referencePixelsPerUnit = settings.UI.Setup.CanvasScaler.ReferencePixelsPerUnit;
            
            // ConstantPixelSize
            component.scaleFactor = settings.UI.Setup.CanvasScaler.ScaleFactor;
            
            // ScaleWithScreenSize
            component.referenceResolution = settings.UI.Setup.CanvasScaler.ReferenceResolution;
            component.screenMatchMode = settings.UI.Setup.CanvasScaler.ScreenMatchMode;
            component.matchWidthOrHeight = settings.UI.Setup.CanvasScaler.MatchWidthOrHeight;
            
            // ConstantPhysicalSize
            component.defaultSpriteDPI = settings.UI.Setup.CanvasScaler.DefaultScreenDPI;
            component.fallbackScreenDPI = settings.UI.Setup.CanvasScaler.FallbackScreenDPI;
        }
    }
}