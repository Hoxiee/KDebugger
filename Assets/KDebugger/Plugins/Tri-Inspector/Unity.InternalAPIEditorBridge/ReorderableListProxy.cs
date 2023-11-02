using System;
using System.Reflection;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;
using Object = UnityEngine.Object;

namespace KDebugger.Plugins.TriInspector.UnityInternalBridge
{
    internal static class ReorderableListProxy
    {
#if !UNITY_2021_3_OR_NEWER
        private static readonly MethodInfo ClearCacheMethod;
#endif

        private static ReorderableList.Defaults _defaultBehaviours;

        // ReSharper disable once InconsistentNaming
        public static ReorderableList.Defaults defaultBehaviours
        {
            get
            {
                if (_defaultBehaviours == null)
                {
                    _defaultBehaviours = new ReorderableList.Defaults();
                }

                return _defaultBehaviours;
            }
        }

        static ReorderableListProxy()
        {
#if !UNITY_2021_3_OR_NEWER
            const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
            ClearCacheMethod = typeof(ReorderableList).GetMethod("InvalidateCacheRecursive", flags) ??
                               typeof(ReorderableList).GetMethod("ClearCacheRecursive", flags);
#endif
        }
        
        private static MethodInfo _doAddButtonMethod;
        
        [InitializeOnLoadMethod]
        private static void Setup()
        {
            _doAddButtonMethod = typeof(ReorderableList.Defaults).GetMethod("DoAddButton", 
                BindingFlags.NonPublic | BindingFlags.Instance);
        }

        public static void DoListHeader(ReorderableList list, Rect headerRect)
        {
            if (list.showDefaultBackground && Event.current.type == EventType.Repaint)
            {
                defaultBehaviours.DrawHeaderBackground(headerRect);
            }

            headerRect.xMin += 6f;
            headerRect.xMax -= 6f;
            headerRect.height -= 2f;
            headerRect.y += 1;

            list.drawHeaderCallback?.Invoke(headerRect);
        }

        public static void ClearCacheRecursive(ReorderableList list)
        {
#if UNITY_2021_3_OR_NEWER
            list.InvalidateCacheRecursive();
#else
            ClearCacheMethod?.Invoke(list, Array.Empty<object>());
#endif
        }

        public static void DoAddButton(ReorderableList list, Object value)
        {
            _doAddButtonMethod.Invoke(defaultBehaviours, new object[] { list, value, });
        }
    }
}