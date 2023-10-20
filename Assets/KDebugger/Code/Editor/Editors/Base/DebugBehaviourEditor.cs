using System.Linq;
using KDebugger.Plugins.TriInspector.Editors;
using KDebugger.Workflow;
using UnityEditor;
using UnityEngine.UIElements;

namespace KDebugger.Editor.Editors.Base
{
    [CustomEditor(typeof(DebugBehaviour), true, isFallback = true)]
    public sealed class DebugBehaviourEditor : UnityEditor.Editor
    {
        private TriEditorCore _core;
        private IEditorTick _target;
        private double _lastUpdateTime;

        private const double UPDATE_INTERVAL = 0.1f;
        
        private void OnEnable()
        {
            _core = new TriEditorCore(this);
            
            if (target.GetType().GetInterfaces().Contains(typeof(IEditorTick)))
            {
                _target = (IEditorTick) target;
            }
            
            if (_target == null) return;
            
            _lastUpdateTime = EditorApplication.timeSinceStartup;
            
            EditorApplication.update += OnEditorUpdate;
        }

        private void OnDisable()
        {
            _core.Dispose();
            
            if (_target == null) return;
            
            EditorApplication.update -= OnEditorUpdate;
        }
        
        public override VisualElement CreateInspectorGUI()
        {
            return _core.CreateVisualElement();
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
