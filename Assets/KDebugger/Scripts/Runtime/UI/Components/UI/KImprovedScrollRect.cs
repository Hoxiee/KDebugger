using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KDebugger.UI.Components.UI
{
    [DisallowMultipleComponent]
    [AddComponentMenu("KDebugger/UI/K Improved ScrollRect")]
    public sealed class KImprovedScrollRect : ScrollRect
    {
        // [SerializeField] private bool _smoothScrolling = true;
        // [SerializeField] private float _smoothScrollTime = 0.08f;
        
        // public bool SmoothScrolling
        // {
        //     get => _smoothScrolling;
        //     private set => _smoothScrolling = value;
        // }
        
        // public float SmoothScrollTime
        // {
        //     get => _smoothScrollTime;
        //     private set => _smoothScrollTime = value;
        // }

        public override void OnScroll(PointerEventData data)
        {
#if UNITY_STANDALONE
            StopMovement();
#endif

            base.OnScroll(data);
        }
    }
}