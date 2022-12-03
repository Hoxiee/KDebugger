using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KDebugger.UI.Components.UI
{
    [DisallowMultipleComponent]
    [AddComponentMenu("KDebugger/UI/K Value Drag Handler")]
    public sealed class KValueDragHandler : MonoBehaviour
    {
        [SerializeField] private Selectable _slider;

        public event Action OnDragValueApply;
        public event Action<float> OnDragValueChanged;

        private void Awake()
        {
            var eventTrigger = _slider.gameObject.AddComponent<EventTrigger>();
            
            var pointerDown = new EventTrigger.Entry
            {
                eventID = EventTriggerType.PointerDown
            };
            pointerDown.callback.AddListener(OnPointerDown);
            
            var pointerDrag = new EventTrigger.Entry
            {
                eventID = EventTriggerType.Drag
            };
            pointerDrag.callback.AddListener(OnPointerDrag);

            var pointerUp = new EventTrigger.Entry
            {
                eventID = EventTriggerType.PointerUp
            };
            pointerUp.callback.AddListener(OnPointerUp);
            
            eventTrigger.triggers.Add(pointerDown);
            eventTrigger.triggers.Add(pointerDrag);
            eventTrigger.triggers.Add(pointerUp);
        }

        private void OnPointerDown(BaseEventData arg0)
        {
            OnDragValueApply?.Invoke();
        }

        private void OnPointerDrag(BaseEventData arg0)
        {
            var data = (PointerEventData) arg0;
            
            OnDragValueChanged?.Invoke(data.position.x - data.pressPosition.x);
        }

        private void OnPointerUp(BaseEventData arg0)
        {
            OnDragValueApply?.Invoke();
        }
    }
}