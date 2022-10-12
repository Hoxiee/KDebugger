#if KDebugger
using KDebugger.DebugPanel.TabSystem;
using KDebugger.DebugPanel.TabSystem.Tab;
using UnityEditor;
using UnityEngine;

namespace KDebugger.Editor.DebugPanel.TabSystem
{
    [CustomEditor(typeof(KTab))]
    public sealed class KTabEditor : UnityEditor.Editor
    {
        private SerializedProperty _script;
        private SerializedProperty _id;
        private SerializedProperty _sortIndex;
        private SerializedProperty _title;
        private SerializedProperty _icon;

        private bool _updated;
        private KTab _tab;
        private KTabControl _tabControl;

        private void OnEnable()
        {
            _script = serializedObject.FindProperty("m_Script");
            _id = serializedObject.FindProperty("_id");
            _sortIndex = serializedObject.FindProperty("_sortIndex");
            _title = serializedObject.FindProperty("_title");
            _icon = serializedObject.FindProperty("_icon");

            _tab = (KTab) target;
        }

        public override void OnInspectorGUI()
        {
            if (!_tabControl)
            {
                _tabControl = _tab.GetComponent<KTabControl>();
            }
            
            serializedObject.Update();

            GUI.enabled = false;
            EditorGUILayout.PropertyField(_script);
            GUI.enabled = true;

            if (_tabControl && !string.IsNullOrEmpty(_tabControl.Id))
            {
                GUI.enabled = false;
                EditorGUILayout.PropertyField(_id);
                GUI.enabled = true;

                if (_tab.Id != _tabControl.Id)
                {
                    _id.stringValue = _tabControl.Id;
                }
            }
            else
            {
                EditorGUILayout.PropertyField(_id);
            }

            EditorGUILayout.Space();
            EditorGUILayout.PropertyField(_sortIndex);
            EditorGUILayout.Space();
            EditorGUILayout.PropertyField(_title);
            EditorGUILayout.PropertyField(_icon);

            serializedObject.ApplyModifiedProperties();
        }
    }
}
#endif