using UnityEditor;
using UnityEngine;

namespace KDebugger.Plugins.TriInspector.UnityInternalAPIEditorBridge012
{
    internal static class EditorGUIUtilityProxy
    {
        public static Texture2D GetHelpIcon(MessageType type)
        {
            return EditorGUIUtility.GetHelpIcon(type);
        }
    }
}