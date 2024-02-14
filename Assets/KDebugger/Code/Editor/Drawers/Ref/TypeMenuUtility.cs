#if UNITY_2019_3_OR_NEWER
using System;
using System.Collections.Generic;
using System.Linq;
using KDebugger.Core;

namespace KDebugger.Editor.Drawers
{
    internal static class TypeMenuUtility
    {
        public const string k_NullDisplayName = "<null>";

        public static AddTypeMenuAttribute GetAttribute(Type type)
        {
            return Attribute.GetCustomAttribute(type, typeof(AddTypeMenuAttribute)) as AddTypeMenuAttribute;
        }

        public static string[] GetSplittedTypePath(Type type)
        {
            var typeMenu = GetAttribute(type);
            if (typeMenu != null) return typeMenu.GetSplittedMenuName();

            var splitIndex = type.FullName.LastIndexOf('.');
            if (splitIndex >= 0)
                return new[] { type.FullName.Substring(0, splitIndex), type.FullName.Substring(splitIndex + 1) };
            return new[] { type.Name };
        }

        public static IEnumerable<Type> OrderByType(this IEnumerable<Type> source)
        {
            return source.OrderBy(type =>
            {
                if (type == null) return -999;
                return GetAttribute(type)?.Order ?? 0;
            }).ThenBy(type =>
            {
                if (type == null) return null;
                return GetAttribute(type)?.MenuName ?? type.Name;
            });
        }
    }
}
#endif