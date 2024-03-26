#if KDEBUGGER
using System.Diagnostics.CodeAnalysis;
using KDebugger.Core;
using UnityEditor;
#endif

namespace KDebugger.Editor.Tools
{
#if !KDEBUGGER
    [JetBrains.Annotations.UsedImplicitly]
#endif
    public static class DevMenu
    {
#if KDEBUGGER
        [MenuItem("KDebugger/Dev/Update All Providers")]
        [SuppressMessage("ReSharper", "Unity.NoNullPropagation")]
        internal static void UpdateAllProviders()
        {
            KBootSettings.Editor_UpdateCustomServiceProviders();
            
            KBootSettings.Commands?.Editor_UpdateProviders();
            KBootSettings.VisualParameters?.Editor_UpdateProviders();
            KBootSettings.ThemeDatabase?.Editor_RefreshAllThemes();
        }
#endif
    }
}