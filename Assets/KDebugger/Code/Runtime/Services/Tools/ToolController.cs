using System;
using System.Collections.Generic;
using KDebugger.Core.ServiceLocator;
using KDebugger.Workflow;
using UnityEngine;
using System.Linq;

namespace KDebugger.Services.Tools
{
    [DisallowMultipleComponent]
    public class ToolController : DebugBehaviour, IDebugService
    {
        [SerializeField] private RectTransform _toolContainer;

        public RectTransform ToolContainer => _toolContainer;
        
        private readonly List<DebugTool> _tools = new List<DebugTool>();

        public bool Has<T>() where T : DebugTool
        {
            return _tools.Any(t => t is T);
        }
        
        public bool Has(Type tool)
        {
            return _tools.Any(t => t.GetType() == tool);
        }
        
        public bool Has(DebugTool tool)
        {
            return _tools.Any(t => t == tool);
        }
        
        public bool TryGet<T>(out T tool) where T : DebugTool
        {
            tool = Get<T>();

            return tool != null;
        }

        public bool TryGet(Type toolType, out DebugTool tool)
        {
            tool = Get(toolType);

            return tool != null;
        }

        public T Get<T>() where T : DebugTool
        {
            return (T) _tools.FirstOrDefault(t => t is T);
        }
        
        public DebugTool Get(Type tool)
        {
            return _tools.FirstOrDefault(t => t.GetType() == tool);
        }

        public void Add(DebugTool tool)
        {
            if (tool == null) return;
            if (_tools.Contains(tool)) return;

            tool.Setup();
            
            _tools.Add(tool);
        }
        
        public void Remove(DebugTool tool)
        {
            if (!_tools.Contains(tool)) return;
            
            tool.Dispose();
            
            _tools.Remove(tool);
        }
    }
}