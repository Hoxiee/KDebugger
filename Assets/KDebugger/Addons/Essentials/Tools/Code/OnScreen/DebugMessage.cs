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
        
        public float TimeToDisplay { get; private set; }

        private DebugMessageController _controller;
        private int _key;

        internal override void OnTick()
        {
            if (TimeToDisplay == 0) return;

            TimeToDisplay -= Time.unscaledDeltaTime;
            
            if (TimeToDisplay <= 0)
            {
                _canvasGroup
                    .TweenCanvasGroupAlpha(0, 0.175f)
                    .SetOnComplete(() => gameObject.Release(_controller.transform))
                    .SetUseUnscaledTime(true);

                TimeToDisplay = 0;
            }
        }

        public void SetController(DebugMessageController controller)
        {
            if (_controller) return;
            
            _controller = controller;
        }
        
        public void Set(int key, float timeToDisplay, string debugMessage, Color displayColor = default)
        {
            TimeToDisplay = timeToDisplay;

            _key = key;

            if (key != 0)
            {
                name = key.ToString();
            }
            
            if (displayColor != Color.clear)
            {
                _text.color = displayColor.WithA(1);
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

            if (_key != 0)
            {
                _controller.Messages.Remove(_key);

                _key = 0;
            }
        }
    }
}