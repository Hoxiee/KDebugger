using System;
using NiDebugger.Tweening;
using TMPro;
using UnityEngine;
using TimeKind = NiDebugger.Tweening.TimeKind;

namespace NiDebugger.OnScreenLog
{
#if !NI_DEBUGGER_DEV
    [AddComponentMenu("")]
#endif
    [DisallowMultipleComponent]
    internal sealed class OnScreenMessage : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _text;
        [SerializeField] private CanvasGroup _canvasGroup;
        
        public int Key { get; private set; }
        public bool NewerOnTop { get; private set; }
        
        private float _timeToDisplay;
        private float _pollingTime;
        private Func<bool> _expression;
        private Func<string> _messageGetter;

        private OnScreenLogController _controller;
        private float _elapsedPollingTime;

        private void Update()
        {
            if (_messageGetter != null)
            {
                _elapsedPollingTime += Time.unscaledDeltaTime;

                if (_elapsedPollingTime >= _pollingTime)
                {
                    _text.SetText(_messageGetter.Invoke());
                    
                    _elapsedPollingTime = 0;
                }
            }
            
            if (_expression != null)
            {
                if (_expression.Invoke()) return;

                if (_timeToDisplay == 0)
                {
                    Release();
                    
                    return;
                }
            }
            
            if (_timeToDisplay != 0)
            {
                _timeToDisplay -= Time.unscaledDeltaTime;

                if (!(_timeToDisplay <= 0)) return;
                
                Release();

                _timeToDisplay = 0;
            }
        }
        
        public void SetController(OnScreenLogController controller)
        {
            if (_controller) return;
            
            _controller = controller;
        }
        
        public void Set(int key, float timeToDisplay, string debugMessage, bool newerOnTop = false, Color displayColor = default, 
            uint textSize = 0)
        {
            SetRequiredValues(
                key:            key,
                timeToDisplay:  timeToDisplay,
                newerOnTop:     newerOnTop,
                displayColor:   displayColor,
                textSize:       textSize);
            
            _text.SetText(debugMessage);
        }
        
        public void Set(int key, Func<bool> expression, string debugMessage, bool newerOnTop = false, Color displayColor = default, 
            uint textSize = 0)
        {
            SetRequiredValues(
                key:            key,
                expression:     expression,
                newerOnTop:     newerOnTop,
                displayColor:   displayColor,
                textSize:       textSize);
            
            _text.SetText(debugMessage);
        }
        
        public void Set(int key, float timeToDisplay, float pollingTime, Func<string> debugMessageGetter, bool newerOnTop = false, 
            Color displayColor = default, uint textSize = 0)
        {
            SetRequiredValues(
                key:            key,
                timeToDisplay:  timeToDisplay,
                pollingTime:    pollingTime,
                messageGetter:  debugMessageGetter,
                newerOnTop:     newerOnTop,
                displayColor:   displayColor,
                textSize:       textSize);
            
            _text.SetText(debugMessageGetter.Invoke());
        }
        
        public void Set(int key, float pollingTime, Func<bool> expression, Func<string> debugMessageGetter, bool newerOnTop = false, 
            Color displayColor = default, uint textSize = 0)
        {
            SetRequiredValues(
                key:            key,
                pollingTime:    pollingTime,
                expression:     expression,
                messageGetter:  debugMessageGetter,
                newerOnTop:     newerOnTop,
                displayColor:   displayColor,
                textSize:       textSize);
            
            _text.SetText(debugMessageGetter.Invoke());
        }
        
        public void Reset()
        {
            name = "Message";
            
            _canvasGroup.alpha = 1;
            _text.color = Color.white;
            _text.SetText(string.Empty);

            if (Key != 0)
            {
                _controller.Messages.Remove(Key);

                Key = 0;
            }

            NewerOnTop = false;
            _timeToDisplay = 0;
            _expression = null;
        }

        public void Release()
        {
            Tween.CreateTween(1f, 0f, 0.175f)
                .WithTimeKind(TimeKind.UnscaledTime)
                .OnComplete(() => _controller.RemoveDebugMessage(Key))
                .Run(_canvasGroup, (v, target) => target.alpha = v);
        }
        
        private void SetRequiredValues(int key = 0, float timeToDisplay = 0, float pollingTime = 0, Func<bool> expression = null, 
            Func<string> messageGetter = null, bool newerOnTop = false, Color displayColor = default, uint textSize = 0)
        {
            Key = key;
            _timeToDisplay = timeToDisplay;
            _pollingTime = pollingTime;
            _expression = expression;
            _messageGetter = messageGetter;
            NewerOnTop = newerOnTop;
            
            if (key == 0)
            {
                name = newerOnTop ? "[Top] Message" : "[Bottom] Message";
            }
            else
            {
                name = key.ToString();
            }

            if (displayColor != Color.clear)
            {
                _text.color = new Color(displayColor.r, displayColor.g, displayColor.b, 1);
            }
            
            if (textSize > 0)
            {
                _text.fontSize = textSize;
            }
        }

        public override string ToString()
        {
            return $"Debug Message {{ Key: {Key.ToString()}, NewerOnTop: {NewerOnTop.ToString()} }}";
        }
    }
}