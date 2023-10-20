using System;
using KDebugger.Plugins.TriInspector.Editors;
using KDebugger.Workflow;
using UnityEditor;
using UnityEngine.UIElements;

namespace KDebugger.Editor.Editors.Base
{
    [CustomEditor(typeof(DebugScriptableObject), true, isFallback = true)]
    public sealed class DebugScriptableObjectEditor : UnityEditor.Editor
    {
        private TriEditorCore _core;

        private void OnEnable()
        {
            _core = new TriEditorCore(this);
        }

        private void OnDisable()
        {
            _core.Dispose();
        }

        public override VisualElement CreateInspectorGUI()
        {
            return _core.CreateVisualElement();
        }
    }
}
