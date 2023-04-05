using KDebugger.Setup.Base;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Setup
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CanvasScaler))]
    public sealed class SetupCanvasScaler : SetupBase<CanvasScaler>
    {
        protected override void Setup()
        {
            Component.uiScaleMode = Settings.UI.Setup.CanvasScaler.ScaleMode;
            Component.referencePixelsPerUnit = Settings.UI.Setup.CanvasScaler.ReferencePixelsPerUnit;
            
            // ConstantPixelSize
            Component.scaleFactor = Settings.UI.Setup.CanvasScaler.ScaleFactor;
            
            // ScaleWithScreenSize
            Component.referenceResolution = Settings.UI.Setup.CanvasScaler.ReferenceResolution;
            Component.screenMatchMode = Settings.UI.Setup.CanvasScaler.ScreenMatchMode;
            Component.matchWidthOrHeight = Settings.UI.Setup.CanvasScaler.MatchWidthOrHeight;
            
            // ConstantPhysicalSize
            Component.defaultSpriteDPI = Settings.UI.Setup.CanvasScaler.DefaultScreenDPI;
            Component.fallbackScreenDPI = Settings.UI.Setup.CanvasScaler.FallbackScreenDPI;
        }
    }
}