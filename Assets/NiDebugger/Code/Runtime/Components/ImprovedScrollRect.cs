using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace NiDebugger.Core.Components
{
    [DisallowMultipleComponent]
    [AddComponentMenu(Constants.Menu.UI + "Improved ScrollRect")]
    public sealed class ImprovedScrollRect : ScrollRect
    {
        public bool SmoothScrolling { get; private set; } = true;
        public float SmoothScrollTime { get; private set; } = 0.08f;
        
        public override void OnScroll(PointerEventData data)
        {
#if UNITY_STANDALONE
            StopMovement();
#endif

            base.OnScroll(data);
        }
    }
}