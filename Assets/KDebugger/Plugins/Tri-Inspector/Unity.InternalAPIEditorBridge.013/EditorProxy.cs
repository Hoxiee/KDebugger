using UnityEditor;

namespace KDebugger.Plugins.TriInspector.UnityInternalBridge
{
    internal static class EditorProxy
    {
        public static void DoDrawDefaultInspector(SerializedObject obj)
        {
            Editor.DoDrawDefaultInspector(obj);
        }
    }
}