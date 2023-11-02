using System.Collections.Generic;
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
        
        public Dictionary<string, DebugMessage> Messages { get; } = new Dictionary<string, DebugMessage>(20);
        
        protected override void Awaked()
        {
            _debugMessage.gameObject.Populate(_startItemCount, transform, instance =>
            {
                instance.GetComponent<DebugMessage>().SetController(this);
                instance.name = "Message";
            });
        }
        
        public void AddOrUpdateDebugMessage(string key, float timeToDisplay, string debugMessage, Color displayColor = default)
        {
            var keyIsNull = string.IsNullOrEmpty(key);
            
            if (!keyIsNull && Messages.TryGetValue(key, out var message))
            {
                message.Set(key, timeToDisplay, debugMessage);
                
                return;
            }
            
            message = _debugMessage.gameObject.Reuse<DebugMessage>(transform);
            
            message.Set(key, timeToDisplay, debugMessage, displayColor);
            
            if (!keyIsNull)
            {
                Messages.Add(key, message);
            }
        }
    }
}