#if UNITY_2021_2_OR_NEWER && !KDEBUGGER_DEV
using UnityEditor;

namespace KDebugger.Editor.UI.Editors
{
    [CustomEditor(typeof(KDebugEditorData))]
    public sealed class KDebugEditorDataEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            EditorGUILayout.HelpBox("Do not delete or edit manually! This can lead to unexpected behavior!", MessageType.Warning);
        }
    }
}
#endif
