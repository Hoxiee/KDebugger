using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace KDebugger.Plugins.TriInspector.UnityInternalBridge
{
    internal static class EditorGUIUtilityProxy
    {
        private static MethodInfo _getHelpIconMethod;
        
        [InitializeOnLoadMethod]
        private static void Setup()
        {
            _getHelpIconMethod = typeof(EditorGUIUtility).GetMethod("GetHelpIcon", 
                BindingFlags.NonPublic | BindingFlags.Static);
        }
        
        public static Texture2D GetHelpIcon(MessageType type)
        {
            return (Texture2D) _getHelpIconMethod.Invoke(null, new object[] { type, });
        }
    }
}