using System;
using System.Collections.Generic;
using System.Linq;
using KDebugger.Plugins.ToolBox.Pools;
using UnityEngine;

namespace KDebugger.Core.OnScreenMessages
{
    public sealed class DebugMessagesController : MonoBehaviour
    {
        [SerializeField] private int _startItemOnPoolCount = 20;
        [SerializeField] private int _maxKeylessItemCount = 100;

        [Space]
        [SerializeField] private Transform _content;
        [SerializeField] private CanvasGroup _canvasGroup;
        
        [Header("Prefabs")]
        [SerializeField] private DebugMessage _debugMessage;
        
        public Dictionary<int, DebugMessage> Messages { get; } = new Dictionary<int, DebugMessage>(20);

        private Queue<DebugMessage> _keylessMessages;
        
        private void Awake()
        {
            _keylessMessages = new Queue<DebugMessage>(_maxKeylessItemCount);
            
            _debugMessage.gameObject.Populate(_startItemOnPoolCount, _content, instance =>
            {
                instance.GetComponent<DebugMessage>().SetController(this);
                instance.name = "Message";
            });
        }

        public void AddOrUpdateDebugMessage(int key, float timeToDisplay, string debugMessage,
            bool newerOnTop = false, Color displayColor = default, uint textSize = 0)
        {
            timeToDisplay = timeToDisplay >= 0 ? timeToDisplay : 0;

            if (key == 0)
            {
                var message = _debugMessage.gameObject.Reuse<DebugMessage>(_content);
                
                message.Set(key, timeToDisplay, debugMessage, newerOnTop, displayColor, textSize);
                
                if (newerOnTop)
                {
                    message.transform.SetAsFirstSibling();
                }
                else
                {
                    message.transform.SetAsLastSibling();
                }
                
                if (_keylessMessages.Count >= _maxKeylessItemCount)
                {
                    _keylessMessages.Dequeue().gameObject.Release(_content);
                    _keylessMessages.Enqueue(message);
                }
            }
            else
            {
                if (Messages.TryGetValue(key, out var message))
                {
                    message.Set(key, timeToDisplay, debugMessage, false, displayColor, textSize);
                }
                else
                {
                    message = _debugMessage.gameObject.Reuse<DebugMessage>(_content);
                    
                    message.Set(key, timeToDisplay, debugMessage, false, displayColor, textSize);
                    
                    Messages.Add(key, message);
                }
            }
            
            SortMessages();
        }

        public void AddOrUpdateDebugMessage(int key, string debugMessage, Func<bool> expression, bool newerOnTop = false,
            Color displayColor = default, uint textSize = 0)
        {
            if (expression == null) return;
            
            if (key == 0)
            {
                var message = _debugMessage.gameObject.Reuse<DebugMessage>(_content);
                
                message.Set(key, expression, debugMessage, newerOnTop, displayColor, textSize);

                if (newerOnTop)
                {
                    message.transform.SetAsFirstSibling();
                }
                else
                {
                    message.transform.SetAsLastSibling();
                }
                
                if (_keylessMessages.Count >= _maxKeylessItemCount)
                {
                    _keylessMessages.Dequeue().gameObject.Release(_content);
                    _keylessMessages.Enqueue(message);
                }
            }
            else
            {
                if (Messages.TryGetValue(key, out var message))
                {
                    message.Set(key, expression, debugMessage, false, displayColor, textSize);
                }
                else
                {
                    message = _debugMessage.gameObject.Reuse<DebugMessage>(_content);
                    
                    message.Set(key, expression, debugMessage, false, displayColor, textSize);
                    
                    Messages.Add(key, message);
                }
            }
            
            SortMessages();
        }
        
        public void AddOrUpdateDebugMessage(int key, float timeToDisplay, float pollingTime, Func<string> debugMessageGetter,
            bool newerOnTop = false, Color displayColor = default, uint textSize = 0)
        {
            timeToDisplay = timeToDisplay >= 0 ? timeToDisplay : 0;

            if (key == 0)
            {
                var message = _debugMessage.gameObject.Reuse<DebugMessage>(_content);
                
                message.Set(key, timeToDisplay, pollingTime, debugMessageGetter, newerOnTop, displayColor, textSize);
                
                if (newerOnTop)
                {
                    message.transform.SetAsFirstSibling();
                }
                else
                {
                    message.transform.SetAsLastSibling();
                }
                
                if (_keylessMessages.Count >= _maxKeylessItemCount)
                {
                    _keylessMessages.Dequeue().gameObject.Release(_content);
                    _keylessMessages.Enqueue(message);
                }
            }
            else
            {
                if (Messages.TryGetValue(key, out var message))
                {
                    message.Set(key, timeToDisplay, pollingTime, debugMessageGetter, false, displayColor, textSize);
                }
                else
                {
                    message = _debugMessage.gameObject.Reuse<DebugMessage>(_content);
                    
                    message.Set(key, timeToDisplay, pollingTime, debugMessageGetter, false, displayColor, textSize);
                    
                    Messages.Add(key, message);
                }
            }
            
            SortMessages();
        }

        public void AddOrUpdateDebugMessage(int key, float pollingTime, Func<string> debugMessage, Func<bool> expression, 
            bool newerOnTop = false, Color displayColor = default, uint textSize = 0)
        {
            if (expression == null) return;
            
            if (key == 0)
            {
                var message = _debugMessage.gameObject.Reuse<DebugMessage>(_content);
                
                message.Set(key, pollingTime, expression, debugMessage, newerOnTop, displayColor, textSize);

                if (newerOnTop)
                {
                    message.transform.SetAsFirstSibling();
                }
                else
                {
                    message.transform.SetAsLastSibling();
                }
                
                if (_keylessMessages.Count >= _maxKeylessItemCount)
                {
                    _keylessMessages.Dequeue().gameObject.Release(_content);
                    _keylessMessages.Enqueue(message);
                }
            }
            else
            {
                if (Messages.TryGetValue(key, out var message))
                {
                    message.Set(key, pollingTime, expression, debugMessage, false, displayColor, textSize);
                }
                else
                {
                    message = _debugMessage.gameObject.Reuse<DebugMessage>(_content);
                    
                    message.Set(key, pollingTime, expression, debugMessage, false, displayColor, textSize);
                    
                    Messages.Add(key, message);
                }
            }
            
            SortMessages();
        }

        public void RemoveDebugMessage(int key)
        {
            if (!Messages.TryGetValue(key, out var message)) return;
            
            message.gameObject.Release(_content);
        }

        public void RemoveDebugMessagesWithoutKey()
        {
            foreach (var message in _keylessMessages)
            {
                if (!message) continue;
                
                message.gameObject.Release(_content);
            }
        }

        public void ToggleVisibility()
        {
            // _canvasGroup.alpha = _canvasGroup.alpha == 0 ? 1 : 0;
            
            ChangeVisibility(_canvasGroup.alpha == 0);
        }

        public void ChangeVisibility(bool enable)
        {
            _canvasGroup.alpha = enable ? 1 : 0;
        }
        
        private void SortMessages()
        {
            var messages = _content.GetComponentsInChildren<DebugMessage>();
            
            var sortedMessages = messages
                .OrderByDescending(t => t.Key == 0 && t.NewerOnTop)
                .ThenBy(t => t.Key == 0)
                .ThenBy(t => t.Key)
                .ThenBy(t => t.NewerOnTop)
                .ToArray();
            
            for (var i = 0; i < messages.Length; i++)
            {
                sortedMessages[i].transform.SetSiblingIndex(i);
            }
        }
    }
}