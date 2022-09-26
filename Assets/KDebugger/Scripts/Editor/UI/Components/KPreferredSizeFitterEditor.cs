using Kato.KDebugger.Runtime.UI.Components;
using UnityEditor;

namespace Kato.KDebugger.Editor.UI.Components
{
    [CustomEditor(typeof(KPreferredSizeFitter))]
    public sealed class KPreferredSizeFitterEditor : UnityEditor.Editor
    {
        private SerializedProperty _sourceProperty;
        private SerializedProperty _widthProperty;
        private SerializedProperty _heightProperty;

        private void OnEnable()
        {
            _sourceProperty = serializedObject.FindProperty("_source");
            _widthProperty = serializedObject.FindProperty("_width");
            _heightProperty = serializedObject.FindProperty("_height");
        }

        public override void OnInspectorGUI()
        {
            EditorGUILayout.Space();

            EditorGUILayout.PropertyField(_sourceProperty);
            EditorGUILayout.PropertyField(_widthProperty);
            EditorGUILayout.PropertyField(_heightProperty);
            
            serializedObject.ApplyModifiedProperties();
            serializedObject.Update();
        }
    }
}