#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using Object = UnityEngine.Object;

namespace KDebugger.Plugins.ShizoGames.Utilities
{
    /// <summary>
    /// A utility class for working with assets in Unity.
    /// </summary>
    public static class AssetDatabaseUtility
    {
        /// <summary>
        /// Loads all assets with type T using AssetDatabase.
        /// </summary>
        /// <typeparam name="T">Type of assets to be loaded.</typeparam>
        /// <returns>An array of loaded assets.</returns>
        public static T[] LoadAllAssetsWithType<T>(Type type) where T : Object
        {
            var list = new List<T>();
            
            var guids = AssetDatabase.FindAssets($"t:{type}");
            
            foreach (var guid in guids)
            {
                var theme = AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid));
                
                list.Add(theme);
            }
            
            return list.ToArray();
        }
    }
}
#endif
