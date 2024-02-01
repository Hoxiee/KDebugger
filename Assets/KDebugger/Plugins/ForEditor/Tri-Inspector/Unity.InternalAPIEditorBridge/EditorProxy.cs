using System.Reflection;
using UnityEditor;

namespace KDebugger.Plugins.TriInspector.UnityInternalBridge
{
    internal static class EditorProxy
    {
        private static MethodInfo _doDrawDefaultInspectorMethod;
        
        [InitializeOnLoadMethod]
        private static void Setup()
        {
            _doDrawDefaultInspectorMethod = typeof(Editor).GetMethod("DoDrawDefaultInspector", 
                BindingFlags.NonPublic | BindingFlags.Static);
        }
        
        public static void DoDrawDefaultInspector(SerializedObject obj)
        {
            _doDrawDefaultInspectorMethod.Invoke(null, new object[] { obj, });
        }
    }
}