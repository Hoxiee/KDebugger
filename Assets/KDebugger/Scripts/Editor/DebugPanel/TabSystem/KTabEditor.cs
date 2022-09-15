using System.Reflection;
using Kato.KDebugger.Runtime.DebugPanel.TabSystem;
using UnityEditor;
using UnityEngine;

namespace Kato.KDebugger.Editor.DebugPanel.TabSystem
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
        private PropertyInfo _tabIdProperty;

        private void OnEnable()
        {
            _script = serializedObject.FindProperty("m_Script");
            _id = serializedObject.FindProperty("<Id>k__BackingField");
            _sortIndex = serializedObject.FindProperty("<SortIndex>k__BackingField");
            _title = serializedObject.FindProperty("<Title>k__BackingField");
            _icon = serializedObject.FindProperty("<Icon>k__BackingField");

            _tab = (KTab) target;
            _tabIdProperty = _tab.GetType().GetProperty("Id");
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
                    _tabIdProperty?.SetValue(_tab, _tabControl.Id);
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