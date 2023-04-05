using KDebugger.Setup.Base;
using UnityEngine;

namespace KDebugger.Setup
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Canvas))]
    [AddComponentMenu("KDebugger/Setup/Setup Canvas")]
    public sealed class SetupCanvas : SetupBase<Canvas>
    {
        [SerializeField] private int _increment;
        
        protected override void Setup()
        {
            Component.sortingOrder = Settings.UI.Setup.SortingOrder + _increment;
            Component.sortingLayerID = Settings.UI.Setup.SortingLayer;
            Component.renderMode = Settings.UI.Setup.Canvas.RenderMode;
            Component.worldCamera = Settings.UI.Setup.Canvas.Camera;
        }
    }
}