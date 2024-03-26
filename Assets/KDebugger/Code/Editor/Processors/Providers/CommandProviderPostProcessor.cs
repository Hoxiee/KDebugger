#if KDEBUGGER
using System.Linq;
using KDebugger.Core;
using UnityEditor;

namespace KDebugger.Editor.Processors
{
    internal sealed class CommandProviderPostProcessor: AssetPostprocessor
    {
        private const string PROVIDER_ASSET_NAME = "Command Provider.asset";
        
        private static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFromAssetPaths)
        {
            if (imported.Length == 0 && deleted.Length == 0) return;
            
            if (imported.Any(t => t.EndsWith(PROVIDER_ASSET_NAME)) || deleted.Any(t => t.EndsWith(PROVIDER_ASSET_NAME)))
            {
                KBootSettings.Commands.Editor_UpdateProviders();
            }
        }
    }
}
#endif