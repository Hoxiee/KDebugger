using System.Linq;
using KDebugger.Plugins.TriInspector;
using KDebugger.Workflow;
using UnityEditor;
using UnityEngine;

namespace KDebugger.Editor.Editors.Base
{
    [CustomEditor(typeof(DebugBehaviour), true, isFallback = true)]
    public sealed class DebugBehaviourEditor : TriEditor
    {
        private IEditorTick _target;
        private double _lastUpdateTime;

        private const double UPDATE_INTERVAL = 0.1f;
        
        private void OnEnable()
        {
            if (target.GetType().GetInterfaces().Contains(typeof(IEditorTick)))
            {
                _target = (IEditorTick) target;
            }
            
            if (_target == null) return;
            
            _lastUpdateTime = EditorApplication.timeSinceStartup;
            
            EditorApplication.update += OnEditorUpdate;
        }

        protected override void OnDisable()
        {
            if (_target == null) return;
            
            EditorApplication.update -= OnEditorUpdate;
        }

        private void OnEditorUpdate()
        {
            if (EditorApplication.isPlaying) return;
            
            var currentTime = EditorApplication.timeSinceStartup;
            
            if (currentTime - _lastUpdateTime >= UPDATE_INTERVAL)
            {
                _lastUpdateTime = currentTime;
                
                _target.OnEditorTick();
            }
        }
    }
}
