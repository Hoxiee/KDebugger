using KDebugger.Core;
using KDebugger.Services.DebugCamera;
using KDebugger.Services.Settings;
using KDebugger.Setup.Base;
using UnityEngine;

namespace KDebugger.Setup
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Canvas))]
    [AddComponentMenu(MenuPaths.SETUP + "Setup Canvas")]
    public sealed class SetupCanvas : SetupBase<Canvas>
    {
        [SerializeField] private int _sortOrderIncrement;

        protected override void Setup(Canvas component, KSettings settings)
        {
            component.sortingOrder = settings.UI.Setup.Graphic.SortingOrder + _sortOrderIncrement;
            component.renderMode = settings.UI.Setup.Canvas.RenderMode;

            if (settings.UI.Setup.Canvas.RenderMode == RenderMode.ScreenSpaceCamera)
            {
#if UNITY_EDITOR
                if (!Application.isPlaying) return;
#endif
                
                component.worldCamera = KDebug.Services.Resolve<IDebugCamera>().Camera;
            }
        }
    }
}