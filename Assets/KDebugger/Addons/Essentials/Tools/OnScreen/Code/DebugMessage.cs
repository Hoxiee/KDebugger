using System;
using KDebugger.Plugins.ShizoGames.ShizoExtensions.Base;
using KDebugger.Plugins.ToolBox.Pools;
using KDebugger.Plugins.UnityTweens2;
using KDebugger.Workflow;
using TMPro;
using UnityEngine;

namespace KDebugger.Tools.OnScreen
{
    public class DebugMessage : DebugBehaviour, IPoolable
    {
        [SerializeField] private TextMeshProUGUI _text;
        [SerializeField] private CanvasGroup _canvasGroup;
        
        public int Key { get; private set; }
        public bool NewerOnTop { get; private set; }
        public float TimeToDisplay { get; private set; }
        public Func<bool> Expression { get; private set; }

        private DebugMessageController _controller;

        internal override void OnTick()
        {
            if (Expression != null)
            {
                if (Expression.Invoke()) return;

                if (TimeToDisplay == 0)
                {
                    Release();
                    
                    return;
                }
            }
            
            if (TimeToDisplay != 0)
            {
                TimeToDisplay -= Time.unscaledDeltaTime;

                if (!(TimeToDisplay <= 0)) return;
                
                Release();

                TimeToDisplay = 0;
            }
        }
        
        public void SetController(DebugMessageController controller)
        {
            if (_controller) return;
            
            _controller = controller;
        }
        
        public void Set(int key, float timeToDisplay, string debugMessage, bool newerOnTop = false, Color displayColor = default, 
            uint textSize = 0)
        {
            Expression = null;
            
            TimeToDisplay = timeToDisplay;
            NewerOnTop = newerOnTop;
            
            Key = key;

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
                _text.color = displayColor.WithA(1);
            }
            
            if (textSize > 0)
            {
                _text.fontSize = textSize;
            }
            
            _text.SetText(debugMessage);
        }
        
        public void Set(int key, Func<bool> expression, string debugMessage, bool newerOnTop = false, Color displayColor = default, 
            uint textSize = 0)
        {
            TimeToDisplay = 0;

            Expression = expression;
            NewerOnTop = newerOnTop;

            Key = key;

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
                _text.color = displayColor.WithA(1);
            }
            
            if (textSize > 0)
            {
                _text.fontSize = textSize;
            }
            
            _text.SetText(debugMessage);
        }
        
        public void OnReuse()
        {
        }
        
        public void OnRelease()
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
            TimeToDisplay = 0;
            Expression = null;
        }

        private void Release()
        {
            // this.Tween(() => _canvasGroup.alpha, value => _canvasGroup.alpha = value, 0, 0.175f)
            //     .SetOnComplete(() => gameObject.Release(_controller.transform))
            //     .SetUseUnscaledTime(true)
            //     .Start();

            _canvasGroup
                .TweenCanvasGroupAlpha(0, 0.175f)
                .SetOnComplete(() => gameObject.Release(_controller.transform))
                .SetUseUnscaledTime(true);
        }

        public override string ToString()
        {
            return $"Debug Message {{ Key: {Key.ToString()}, NewerOnTop: {NewerOnTop.ToString()} }}";
        }
    }
}