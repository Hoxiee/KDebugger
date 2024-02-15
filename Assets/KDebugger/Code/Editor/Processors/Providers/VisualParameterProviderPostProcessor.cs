using System.Linq;
using KDebugger.Core;
using UnityEditor;

namespace KDebugger.Editor.Processors
{
    internal sealed class VisualParameterProviderPostProcessor: AssetPostprocessor
    {
        private const string PROVIDER_ASSET_NAME = "Visual Parameter Provider.asset";

        private static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFromAssetPaths)
        {
            if (imported.Any(t => t.EndsWith(PROVIDER_ASSET_NAME)) || deleted.Any(t => t.EndsWith(PROVIDER_ASSET_NAME)))
            {
                KBootSettings.VisualParameters.Editor_UpdateProviders();
            }
        }
    }
}