using KDebugger.Plugins.ShizoGames.ImprovedUI.Scripts.Runtime.Components;
using UnityEditor;
using UnityEditor.UI;
using UnityEngine;

namespace KDebugger.Plugins.ShizoGames.ImprovedUI.Scripts.Editor.Components
{
    [CanEditMultipleObjects]
    [CustomEditor(typeof(NonDrawingGraphic), false)]
    public class NonDrawingGraphicEditor : GraphicEditor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            
            GUI.enabled = false;
            EditorGUILayout.PropertyField(m_Script);
            GUI.enabled = true;
            
            RaycastControlsGUI();
            serializedObject.ApplyModifiedProperties();
        }
    }
}