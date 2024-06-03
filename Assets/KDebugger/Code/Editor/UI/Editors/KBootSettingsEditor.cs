#if UNITY_2021_2_OR_NEWER && !KDEBUGGER_DEV
using KDebugger.Core;
using UnityEditor;

namespace KDebugger.Editor.UI.Editors
{
    [CustomEditor(typeof(KBootSettings))]
    public sealed class KBootSettingsEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            EditorGUILayout.HelpBox("Do not delete or edit manually! This can lead to unexpected behavior!", MessageType.Warning);
        }
    }
}
#endif
