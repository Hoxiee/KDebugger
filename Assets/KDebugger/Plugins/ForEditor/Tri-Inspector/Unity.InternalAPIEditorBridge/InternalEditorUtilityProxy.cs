using System.Reflection;
using UnityEditor;
using UnityEditorInternal;

namespace KDebugger.Plugins.TriInspector.UnityInternalBridge
{
    internal static class InternalEditorUtilityProxy
    {
        private static MethodInfo _getIsInspectorExpanded;
        private static MethodInfo _setIsInspectorExpanded;
        
        [InitializeOnLoadMethod]
        private static void Setup()
        {
            _getIsInspectorExpanded = typeof(InternalEditorUtility).GetMethod("GetIsInspectorExpanded",
                BindingFlags.NonPublic | BindingFlags.Static);
            
            _setIsInspectorExpanded = typeof(InternalEditorUtility).GetMethod("SetIsInspectorExpanded",
                BindingFlags.NonPublic | BindingFlags.Static);
        }

        public static bool GetIsInspectorExpanded(UnityEngine.Object obj)
        {
            return (bool) _getIsInspectorExpanded.Invoke(null, new object[] { obj, });
        }

        public static void SetIsInspectorExpanded(UnityEngine.Object obj, bool isExpanded)
        {
            _setIsInspectorExpanded.Invoke(null, new object[] { obj, isExpanded, });
        }
    }
}