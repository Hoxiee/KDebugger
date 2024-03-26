using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Core.Components
{
    public class LongPressButton : Button
    {
        [SerializeField] private float _pressDuration = 0.9f;
        [SerializeField] private ButtonClickedEvent _onLongPress = new ButtonClickedEvent();
        
        private bool _pressed;
        private bool _handled;
        private float _pressedTime;
        
        public ButtonClickedEvent OnLongPress => _onLongPress;

        public override void OnPointerExit(UnityEngine.EventSystems.PointerEventData eventData)
        {
            base.OnPointerExit(eventData);
            
            _pressed = false;
        }

        public override void OnPointerDown(UnityEngine.EventSystems.PointerEventData eventData)
        {
            base.OnPointerDown(eventData);

            if (eventData.button != UnityEngine.EventSystems.PointerEventData.InputButton.Left) return;

            _pressed = true;
            _handled = false;
            _pressedTime = Time.realtimeSinceStartup;
        }

        public override void OnPointerUp(UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (!_handled)
            {
                base.OnPointerUp(eventData);
            }

            _pressed = false;
        }

        public override void OnPointerClick(UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (_handled) return;
            
            base.OnPointerClick(eventData);
        }

        private void Update()
        {
            if (!_pressed) return;
            if (!(Time.realtimeSinceStartup - _pressedTime >= _pressDuration)) return;
            
            _pressed = false;
            _handled = true;
                
            OnLongPress.Invoke();
        }
    }
}