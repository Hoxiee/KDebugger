using KDebugger.Services.Settings;
using KDebugger.Setup.Base;
using UnityEngine;

namespace KDebugger.Setup
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Canvas))]
    [AddComponentMenu("KDebugger/Setup/Setup Canvas")]
    public sealed class SetupCanvas : SetupBase<Canvas>
    {
        [SerializeField] private int _sortOrderIncrement;
        
        protected override void Setup(Canvas component, KSettings settings)
        {
            component.sortingOrder = settings.UI.Setup.Graphic.SortingOrder + _sortOrderIncrement;
            component.renderMode = settings.UI.Setup.Canvas.RenderMode;
            component.worldCamera = settings.UI.Setup.Canvas.Camera;
        }
    }
}