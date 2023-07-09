// using UnityEngine;
// using UnityEngine.EventSystems;
// using UnityEngine.UI;
//
// namespace KDebugger.Core.Components
// {
//     [DisallowMultipleComponent]
//     [AddComponentMenu(MenuPaths.UI + "Improved ScrollRect")]
//     public sealed class ImprovedScrollRect : ScrollRect
//     {
//         [SerializeField] private bool _smoothScrolling = true;
//         [SerializeField] private float _smoothScrollTime = 0.08f;
//         
//         public bool SmoothScrolling
//         {
//             get => _smoothScrolling;
//             private set => _smoothScrolling = value;
//         }
//         
//         public float SmoothScrollTime
//         {
//             get => _smoothScrollTime;
//             private set => _smoothScrollTime = value;
//         }
//         
//         public override void OnScroll(PointerEventData data)
//         {
// #if UNITY_STANDALONE
//             StopMovement();
// #endif
//
//             base.OnScroll(data);
//         }
//     }
// }

using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections;
using UnityEngine;

namespace KDebugger.Core.Components
{
    [DisallowMultipleComponent]
    [AddComponentMenu(MenuPaths.UI + "Improved ScrollRect")]
    public sealed class ImprovedScrollRect : ScrollRect
    {
        [SerializeField] private bool _smoothScrolling = true;
        [SerializeField] private float _smoothScrollTime = 0.2f;

        public bool SmoothScrolling
        {
            get => _smoothScrolling;
            private set => _smoothScrolling = value;
        }

        public float SmoothScrollTime
        {
            get => _smoothScrollTime;
            private set => _smoothScrollTime = value;
        }

        public override void OnScroll(PointerEventData data)
        {
#if UNITY_STANDALONE
            if (_smoothScrolling)
            {
                StartCoroutine(SmoothScrollTo(data));
                return;
            }
#endif
            
            base.OnScroll(data);
        }

        private IEnumerator SmoothScrollTo(PointerEventData data)
        {
            var original = normalizedPosition;
            var elapsed = 0.0f;

            while (elapsed < _smoothScrollTime)
            {
                elapsed += Time.deltaTime;
                
                var t = elapsed / _smoothScrollTime;
                normalizedPosition = Vector2.Lerp(original, new Vector2(normalizedPosition.x, original.y - data.scrollDelta.y / content.rect.height), t);
                
                yield return null;
            }
        }
    }
}