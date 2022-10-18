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

        public event Action<float> OnDragValueChanged;
        public event Action OnDragValueApply;

        private void Awake()
        {
            var eventTrigger = _slider.gameObject.AddComponent<EventTrigger>();

            var pointerUp = new EventTrigger.Entry
            {
                eventID = EventTriggerType.PointerUp
            };
            pointerUp.callback.AddListener(OnPointerUp);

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
            
            eventTrigger.triggers.Add(pointerUp);
            eventTrigger.triggers.Add(pointerDown);
            eventTrigger.triggers.Add(pointerDrag);
        }

        private void OnPointerDrag(BaseEventData arg0)
        {
            var data = (PointerEventData) arg0;
            
            OnDragValueChanged?.Invoke(data.position.x - data.pressPosition.x);
        }

        private void OnPointerDown(BaseEventData arg0)
        {
            OnDragValueApply?.Invoke();
        }

        private void OnPointerUp(BaseEventData arg0)
        {
            OnDragValueApply?.Invoke();
        }
    }
}