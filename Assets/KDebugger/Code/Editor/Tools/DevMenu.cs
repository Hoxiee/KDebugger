using System.Diagnostics.CodeAnalysis;
using KDebugger.Core;
using UnityEditor;

namespace KDebugger.Editor.Tools
{
    public static class DevMenu
    {
        [MenuItem("KDebugger/Dev/Update All Providers")]
        [SuppressMessage("ReSharper", "Unity.NoNullPropagation")]
        internal static void UpdateAllProviders()
        {
            KBootSettings.Editor_UpdateCustomServiceProviders();
            
            KBootSettings.Commands?.Editor_UpdateProviders();
            KBootSettings.VisualParameters?.Editor_UpdateProviders();
            KBootSettings.ThemeDatabase?.Editor_RefreshAllThemes();
        }
    }
}