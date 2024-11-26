using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Pool;

namespace NiDebugger.OnScreenLog
{
#if !NI_DEBUGGER_DEV
    [AddComponentMenu("")]
#endif
    [DisallowMultipleComponent]
    internal sealed class OnScreenLogController : MonoBehaviour
    {
        [SerializeField] private int _startItemOnPoolCount = 20;
        [SerializeField] private int _maxKeylessItemCount = 100;

        [Space]
        [SerializeField] private Transform _content;
        [SerializeField] private CanvasGroup _canvasGroup;
        
        [Header("Prefabs")]
        [SerializeField] private OnScreenMessage _onScreenMessage;
        
        public Dictionary<int, OnScreenMessage> Messages { get; } = new Dictionary<int, OnScreenMessage>(20);

        private Queue<OnScreenMessage> _keylessMessages;
        
        private ObjectPool<OnScreenMessage> _messagePool;

        private void Awake()
        {
            _keylessMessages = new Queue<OnScreenMessage>(_maxKeylessItemCount);

            _messagePool = new ObjectPool<OnScreenMessage>(
                createFunc: () =>
                {
                    var instance = Instantiate(_onScreenMessage, _content);

                    instance.SetController(this);
                    instance.Reset();

                    return instance;
                },
                actionOnRelease: message =>
                {
                    message.Reset();
                },
                defaultCapacity: _startItemOnPoolCount);
        }

        public void AddOrUpdateDebugMessage(int key, float timeToDisplay, string debugMessage,
            bool newerOnTop = false, Color displayColor = default, uint textSize = 0)
        {
            timeToDisplay = timeToDisplay >= 0 ? timeToDisplay : 0;

            if (key == 0)
            {
                var message = _messagePool.Get();
                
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
                    _messagePool.Release(_keylessMessages.Dequeue());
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
                    message = _messagePool.Get();
                    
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
                var message = _messagePool.Get();
                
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
                    _messagePool.Release(_keylessMessages.Dequeue());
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
                    message = _messagePool.Get();
                    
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
                var message = _messagePool.Get();
                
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
                    _messagePool.Release(_keylessMessages.Dequeue());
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
                    message = _messagePool.Get();
                    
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
                var message = _messagePool.Get();
                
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
                    _messagePool.Release(_keylessMessages.Dequeue());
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
                    message = _messagePool.Get();
                    
                    message.Set(key, pollingTime, expression, debugMessage, false, displayColor, textSize);
                    
                    Messages.Add(key, message);
                }
            }
            
            SortMessages();
        }

        public void RemoveDebugMessage(int key)
        {
            if (!Messages.TryGetValue(key, out var message)) return;

            _messagePool.Release(message);
        }

        public void RemoveDebugMessagesWithoutKey()
        {
            foreach (var message in _keylessMessages)
            {
                if (!message) continue;
                
               _messagePool.Release(message);
            }
        }

        public void ToggleVisibility()
        {
            ChangeVisibility(_canvasGroup.alpha == 0);
        }

        public void ChangeVisibility(bool enable)
        {
            _canvasGroup.alpha = enable ? 1 : 0;
        }
        
        private void SortMessages()
        {
            var messages = _content.GetComponentsInChildren<OnScreenMessage>();
            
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