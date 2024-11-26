using KDebugger.Core.Components;
using UnityEditor;
using UnityEditor.UI;

namespace KDebugger.Editor.UI.Editors
{
    [CustomEditor(typeof(MixedConditionButton), true)]
    internal sealed class MixedConditionButtonEditor : ButtonEditor
    {
        private SerializedProperty _mode;
        private SerializedProperty _clickCount;
        private SerializedProperty _pressDurationProperty;
        private SerializedProperty _onSuccess;
        
        protected override void OnEnable()
        {
            base.OnEnable();

            _mode = serializedObject.FindProperty("mode");
            _clickCount = serializedObject.FindProperty("clickCount");
            _pressDurationProperty = serializedObject.FindProperty("pressDuration");
            _onSuccess = serializedObject.FindProperty("onSuccess");
        }
        
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            
            EditorGUILayout.PropertyField(_mode);
            EditorGUILayout.Space();
            
            switch (_mode.enumValueIndex)
            {
                case 0:
                    EditorGUILayout.PropertyField(_clickCount);
                    break;
                case 1:
                    EditorGUILayout.PropertyField(_pressDurationProperty);
                    break;
                case 2:
                    EditorGUILayout.PropertyField(_clickCount);
                    EditorGUILayout.PropertyField(_pressDurationProperty);
                    break;
            }
            
            serializedObject.ApplyModifiedProperties();
            
            EditorGUILayout.Space();
            base.OnInspectorGUI();
            EditorGUILayout.Space();
            
            serializedObject.Update();
            
            EditorGUILayout.PropertyField(_onSuccess);

            serializedObject.ApplyModifiedProperties();
        }
    }
}