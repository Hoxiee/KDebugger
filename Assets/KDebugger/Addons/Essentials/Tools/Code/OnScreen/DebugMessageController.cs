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
        
        [Header("Prefabs")]
        [SerializeField] private DebugMessage _debugMessage;
        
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
            if (key != 0 && Messages.TryGetValue(key, out var message))
            {
                message.Set(key, timeToDisplay, debugMessage);
                
                return;
            }
            
            message = _debugMessage.gameObject.Reuse<DebugMessage>(transform);
            
            message.Set(key, timeToDisplay, debugMessage, displayColor);

            if (key == 0)
            {
                if (newerOnTop)
                {
                    message.transform.SetAsFirstSibling();
                }
                else
                {
                    message.transform.SetAsLastSibling();
                }
            }
            else
            {
                Messages.Add(key, message);

                SortMessages();
            }
        }
        
        private void SortMessages()
        {
            var sortedMessages = Messages.OrderBy(kvp => kvp.Key).ToArray();
            
            for (var i = 0; i < sortedMessages.Length; i++)
            {
                sortedMessages[i].Value.transform.SetSiblingIndex(i);
            }
        }
    }
}