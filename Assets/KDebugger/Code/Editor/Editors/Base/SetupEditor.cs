using KDebugger.Plugins.TriInspector.Editors;
using KDebugger.Setup.Base;
using UnityEditor;
using UnityEngine.UIElements;

namespace KDebugger.Editor.Editors.Base
{
    [CustomEditor(typeof(SetupBase<>), true)]
    public sealed class SetupEditor : UnityEditor.Editor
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