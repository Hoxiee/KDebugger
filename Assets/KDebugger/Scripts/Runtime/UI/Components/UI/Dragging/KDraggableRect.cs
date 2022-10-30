using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace KDebugger.UI.Components.UI.Dragging
{
    [DisallowMultipleComponent]
    [AddComponentMenu("KDebugger/UI/K Draggable Rect")]
    public sealed class KDraggableRect : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField] private RectTransform _target;
        [Space]
        public UnityEvent BeginDrag;
        public UnityEvent Drag;
        public UnityEvent EndDrag;

        private Vector2 _delta;

        public void OnBeginDrag(PointerEventData eventData)
        {
            _delta = eventData.delta;
            
            BeginDrag?.Invoke();
        }

        public void OnDrag(PointerEventData eventData)
        {
            var newPos = eventData.position - _delta;
            var rect = new Vector2(_target.rect.width * transform.root.lossyScale.x, _target.rect.height * transform.root.lossyScale.y);
            var offsetMin = Vector2.zero;
            var offsetMax = Vector2.zero;
            
            offsetMin.x = newPos.x - _target.pivot.x * rect.x;
            offsetMin.y = newPos.y - _target.pivot.y * rect.y;
            offsetMax.x = newPos.x + (1 - _target.pivot.x) * rect.x;
            offsetMax.y = newPos.y + (1 - _target.pivot.y) * rect.y;
            
            if (offsetMin.x < 0)
            {
                newPos.x = _target.pivot.x * rect.x;
            }
            else if (offsetMax.x > Screen.width)
            {
                newPos.x = Screen.width - (1 - _target.pivot.x) * rect.x;
            }
            
            if (offsetMin.y < 0)
            {
                newPos.y = _target.pivot.y * rect.y;
            }
            else if (offsetMax.y > Screen.height)
            {
                newPos.y = Screen.height - (1 - _target.pivot.y) * rect.y;
            }

            _target.position = newPos;
            
            Drag?.Invoke();
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            _delta = Vector2.zero;
            
            EndDrag?.Invoke();
        }
    }
}