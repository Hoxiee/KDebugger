using UnityEngine;
using UnityEngine.EventSystems;

namespace Kato.KDebugger.Runtime.UI.Components
{
    [DisallowMultipleComponent]
    public sealed class KFloatingUIElement : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        private Vector2 _delta;
        private RectTransform _rectTransform;
        
        private RectTransform RectTransform => _rectTransform ??= transform as RectTransform;

        public void OnBeginDrag(PointerEventData eventData)
        {
            _delta = eventData.delta;
        }

        public void OnDrag(PointerEventData eventData)
        {
            
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            _delta = Vector2.zero;
        }
    }
}