using System;
using System.Collections.Generic;
using System.Linq;
using KDebugger.Plugins.ToolBox.Pools;
using KDebugger.Workflow;
using UnityEngine;

namespace KDebugger.Tools.OnScreen
{
    public sealed class DebugMessageController : DebugBehaviour
    {
        [SerializeField] private int _startItemCount = 20;

        [Header("Prefabs")] [SerializeField] private DebugMessage _debugMessage;

        public Dictionary<int, DebugMessage> Messages { get; } = new Dictionary<int, DebugMessage>(20);

        protected override void Awaked()
        {
            _debugMessage.gameObject.Populate(_startItemCount, transform, instance =>
            {
                instance.GetComponent<DebugMessage>().SetController(this);
                instance.name = "Message";
            });
        }

        public void AddOrUpdateDebugMessage(int key, float timeToDisplay, string debugMessage,
            bool newerOnTop = false, Color displayColor = default)
        {
            timeToDisplay = timeToDisplay >= 0 ? timeToDisplay : 0;

            if (key == 0)
            {
                var message = _debugMessage.gameObject.Reuse<DebugMessage>(transform);
                
                message.Set(key, timeToDisplay, debugMessage, newerOnTop, displayColor);
            }
            else
            {
                if (Messages.TryGetValue(key, out var message))
                {
                    message.Set(key, timeToDisplay, debugMessage, false, displayColor);
                }
                else
                {
                    message = _debugMessage.gameObject.Reuse<DebugMessage>(transform);
                    
                    message.Set(key, timeToDisplay, debugMessage, false, displayColor);
                    
                    Messages.Add(key, message);
                }
            }
            
            SortMessages();
        }

        public void AddOrUpdateDebugMessage(int key, string debugMessage, Func<bool> expression, bool newerOnTop = false,
            Color displayColor = default)
        {
            if (expression == null) return;
            
            if (key == 0)
            {
                var message = _debugMessage.gameObject.Reuse<DebugMessage>(transform);
                
                message.Set(key, expression, debugMessage, newerOnTop, displayColor);
            }
            else
            {
                if (Messages.TryGetValue(key, out var message))
                {
                    message.Set(key, expression, debugMessage, false, displayColor);
                }
                else
                {
                    message = _debugMessage.gameObject.Reuse<DebugMessage>(transform);
                    
                    message.Set(key, expression, debugMessage, false, displayColor);
                    
                    Messages.Add(key, message);
                }
            }
            
            SortMessages();
        }

        public void RemoveDebugMessage(int key)
        {
            if (!Messages.TryGetValue(key, out var message)) return;
            
            message.gameObject.Release(transform);
        }
        
        private void SortMessages()
        {
            var messages = transform.GetComponentsInChildren<DebugMessage>();
            
            var sortedMessages = messages
                .OrderByDescending(t => t.Key == 0 && t.NewerOnTop)
                .ThenBy(t => t.Key == 0)
                .ThenBy(t => t.Key)
                .ThenBy(t => t.NewerOnTop)
                .ToArray();
            
            for (var i = 0; i < sortedMessages.Length; i++)
            {
                sortedMessages[i].transform.SetSiblingIndex(i);
            }
        }
    }
}