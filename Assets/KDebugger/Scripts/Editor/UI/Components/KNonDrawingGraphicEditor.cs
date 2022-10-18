#if KDebugger
using KDebugger.UI.Components;
using KDebugger.UI.Components.UI;
using UnityEditor;
using UnityEditor.UI;
using UnityEngine;

namespace KDebugger.Editor.UI.Components
{
    [CanEditMultipleObjects]
    [CustomEditor(typeof(KNonDrawingGraphic), false)]
    public class KNonDrawingGraphicEditor : GraphicEditor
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
#endif